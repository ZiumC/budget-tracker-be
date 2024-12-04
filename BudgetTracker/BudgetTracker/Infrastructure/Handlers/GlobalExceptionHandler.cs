using BudgetTracker.Infrastructure.Requests.Headers;
using BudgetTracker.Infrastructure.Requests.Utils;
using Microsoft.AspNetCore.Diagnostics;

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
            var httpStatusCode = StatusCodes.Status500InternalServerError;

            _logger.LogError(exception,
                "TraceId={TraceId}, StatusCode={status}, Timestamp={timestamp}, Exception message={Message}",
                traceId,
                httpStatusCode,
                timestamp,
                exception.Message);

            var errorModel = new ErrorModelCreator().Create500ErrorModel(httpContext.Request.Path);

            httpContext.Response.Headers.Append(Headers.TraceId, traceId);
            httpContext.Response.ContentType = "application/json";
            httpContext.Response.StatusCode = httpStatusCode;

            await httpContext.Response.WriteAsJsonAsync(errorModel, cancellationToken);

            return true;
        }
    }
}
