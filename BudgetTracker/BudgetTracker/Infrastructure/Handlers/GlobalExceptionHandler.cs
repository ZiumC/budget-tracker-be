using BudgetTracker.Configurations.RequestConfig;
using BudgetTracker.Infrastructure.Requests.Utils;
using Microsoft.AspNetCore.Diagnostics;

namespace BudgetTracker.Infrastructure.Handlers
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        private readonly string _exceptionLogTemplate;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
            _exceptionLogTemplate = "Logging Exception: TraceId={ti}>StatusCode={sc}>" +
                "Timestamp={t}>ExceptionMessage={em}>Exception={ex}";
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            string traceId = httpContext.TraceIdentifier;
            string timestamp = DateTime.UtcNow.ToString();
            var httpStatusCode = StatusCodes.Status500InternalServerError;

            _logger.LogError(
                _exceptionLogTemplate.Replace(">", Environment.NewLine),
                traceId,
                httpStatusCode,
                timestamp,
                exception.Message,
                exception);

            var errorModel = new ErrorModelUtils().Create500ErrorModel(httpContext.Request.Path);

            httpContext.Response.Headers.Append(HeaderNamesConfig.TraceId, traceId);
            httpContext.Response.ContentType = "application/json";
            httpContext.Response.StatusCode = httpStatusCode;

            await httpContext.Response.WriteAsJsonAsync(errorModel, cancellationToken);

            return true;
        }
    }
}
