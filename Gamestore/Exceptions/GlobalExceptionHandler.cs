using System.Text;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Exceptions;

internal sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        WriteExceptionToFile(exception, httpContext);

        httpContext.Response.StatusCode = exception switch
        {
            BadRequestException => StatusCodes.Status400BadRequest,
            UnsupportedMediaTypeException => StatusCodes.Status415UnsupportedMediaType,
            ConflictException => StatusCodes.Status409Conflict,
            NotFoundException => StatusCodes.Status404NotFound,
            DbUpdateException => StatusCodes.Status400BadRequest,
            ApplicationException => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError,
        };

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Type = exception.GetType().Name,
                Title = "An error courred",
                Detail = exception.Message,
            },
        });
    }

    private static void WriteExceptionToFile(Exception exception, HttpContext httpContext)
    {
        var logFilePath = $"Logs/{DateTime.UtcNow:yyyy-MM-dd}-exception-logs.txt";

        var exceptionDetails = GenerateDetailedExceptionLog(exception, httpContext);

        File.AppendAllText(logFilePath, exceptionDetails + Environment.NewLine);
    }

    private static string GenerateDetailedExceptionLog(Exception exception, HttpContext httpContext)
    {
        var sb = new StringBuilder();

        sb.AppendLine("=== Exception Details ===");
        sb.AppendLine($"Path: {httpContext.Request.Path}");
        sb.AppendLine($"Exception Type: {exception.GetType().FullName}");
        sb.AppendLine($"Message: {exception.Message}");
        sb.AppendLine($"Stack Trace: {exception.StackTrace}");

        var innerException = exception.InnerException;
        while (innerException != null)
        {
            sb.AppendLine("--- Inner Exception ---");
            sb.AppendLine($"Exception Type: {innerException.GetType().FullName}");
            sb.AppendLine($"Message: {innerException.Message}");
            sb.AppendLine($"Stack Trace: {innerException.StackTrace}");
            innerException = innerException.InnerException;
        }

        sb.AppendLine("=======================");
        return sb.ToString();
    }
}
