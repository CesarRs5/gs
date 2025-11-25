namespace Gamestore.Middlewares;

public class RequestLoggingMiddleware(RequestDelegate next)
{
    private readonly RequestDelegate _next = next;
    private static readonly SemaphoreSlim _semaphore = new(1, 1);

    public async Task InvokeAsync(HttpContext context)
    {
        var request = context.Request;
        var startTime = DateTime.UtcNow;

        var ip = context.Connection.RemoteIpAddress?.ToString();
        var url = $"{request.Scheme}://{request.Host}{request.Path}{request.QueryString}";
        var requestBody = string.Empty;

        // Leer el body solo si es JSON
        if (request.ContentLength > 0 && request.ContentType?.Contains("application/json") == true)
        {
            request.EnableBuffering();
            using var reader = new StreamReader(request.Body, leaveOpen: true);
            requestBody = await reader.ReadToEndAsync();
            request.Body.Position = 0;
        }

        // Capturar el response
        var originalResponseBody = context.Response.Body;
        await using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        await _next(context); // Aquí ya pasó GlobalExceptionHandler si hubo error

        var elapsedTime = DateTime.UtcNow - startTime;

        responseBody.Seek(0, SeekOrigin.Begin);
        string responseBodyContent;

        using (var reader = new StreamReader(responseBody, leaveOpen: true))
        {
            responseBodyContent = await reader.ReadToEndAsync();
        }

        responseBody.Seek(0, SeekOrigin.Begin);

        // Crear log
        var logLine =
            $"{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} - IP: {ip} - URL: {url} - " +
            $"Request: {requestBody} - Response Code: {context.Response.StatusCode} - " +
            $"Response: {responseBodyContent} - TimeTaken: {elapsedTime.TotalMilliseconds} ms";

        // Ruta del archivo
        var logFile = $"Logs/{DateTime.UtcNow:yyyy-MM-dd}-request-logs.txt";
        Directory.CreateDirectory("Logs");

        // Escribir de forma segura sin bloquear archivo
        await _semaphore.WaitAsync();
        try
        {
            await File.AppendAllTextAsync(logFile, logLine + Environment.NewLine);
        }
        finally
        {
            _semaphore.Release();
        }

        // Regresar body al response
        await responseBody.CopyToAsync(originalResponseBody);
    }
}
