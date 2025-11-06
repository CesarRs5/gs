namespace Gamestore.Middlewares;

public class RequestLoggingMiddleware(RequestDelegate next)
{
    private readonly RequestDelegate _next = next;
    private static readonly object _lock = new();

    public async Task InvokeAsync(HttpContext context)
    {
        var request = context.Request;
        var startTime = DateTime.UtcNow;

        var ip = context.Connection.RemoteIpAddress?.ToString();
        var url = $"{request.Scheme}://{request.Host}{request.Path}{request.QueryString}";
        var requestBody = string.Empty;

        if (request.ContentLength > 0 && request.ContentType.Contains("application/json"))
        {
            request.EnableBuffering();
            using var reader = new StreamReader(request.Body, leaveOpen: true);
            requestBody = await reader.ReadToEndAsync();
            request.Body.Position = 0;
        }

        var originalResponseBody = context.Response.Body;
        var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        await _next(context);

        var elapsedTime = DateTime.UtcNow - startTime;

        var responseCode = context.Response.StatusCode;
        string responseBodyContent;

        responseBody.Seek(0, SeekOrigin.Begin);
        using (var reader = new StreamReader(responseBody, leaveOpen: true))
        {
            responseBodyContent = await reader.ReadToEndAsync();
        }

        responseBody.Seek(0, SeekOrigin.Begin);
        lock (_lock)
        {
            var logEntry = $"{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} - IP: {ip} - URL: {url} - Request: {requestBody} - Response Code: {responseCode} - Response: {responseBodyContent} - TimeTaken: {elapsedTime.TotalMilliseconds} ms";
            File.AppendAllTextAsync($"Logs/{DateTime.UtcNow:yyyy-MM-dd}-request-logs.txt", logEntry + Environment.NewLine);
        }

        await responseBody.CopyToAsync(originalResponseBody);

        await responseBody.DisposeAsync();
    }
}