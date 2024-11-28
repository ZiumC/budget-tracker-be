using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace BudgetTracker.Infrastructure.Handlers
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            string traceId = httpContext.TraceIdentifier;
            string timestamp = DateTime.UtcNow.ToString();
            var httpStatusCode = HttpStatusCode.InternalServerError;

            _logger.LogError(exception,
                "TraceId={TraceId}, StatusCode={status}, Timestamp={timestamp}, Exception message={Message}",
                traceId,
                (int)httpStatusCode,
                timestamp,
                exception.Message);

            var problemDetails = new ProblemDetails
            {
                Status = (int)httpStatusCode,
                Title = httpStatusCode.ToString(),
            };

            httpContext.Response.Headers.Append(HeaderNames.TraceId, traceId);

            httpContext.Response.StatusCode = (int)httpStatusCode;
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}
