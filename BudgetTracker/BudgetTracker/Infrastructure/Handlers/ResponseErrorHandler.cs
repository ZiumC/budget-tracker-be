using BudgetTracker.Models.ErrorModels;
using System.Net;

namespace BudgetTracker.Infrastructure.Handlers
{
    public class ResponseErrorHandler<T>
    {
        private readonly ILogger<T> _logger;

        public ResponseErrorHandler(ILogger<T> logger)
        {
            _logger = logger;
        }

        public ResponseErrorModel HandleError(HttpContext context, HttpStatusCode httpStatusCode, string? message = "")
        {
            string traceId = context.TraceIdentifier;
            string requestMethod = context.Request.Method;
            var requestPath = context.Request.Path;
            var requestQuery = context.Request.QueryString;

            LogError(
                traceId,
                requestMethod,
                requestPath.Value,
                requestQuery.Value,
                (int)httpStatusCode);
            CreateResponseHeaders(context, traceId);

            return new ResponseErrorModel
            {
                Title = httpStatusCode.ToString(),
                StatusCode = (int)httpStatusCode,
                Path = requestPath.HasValue ? requestPath.Value : "",
                Message = message == null ? "" : message
            };
        }

        private void CreateResponseHeaders(HttpContext context, string traceId)
        {
            context.Response.Headers.Append(HeaderNames.TraceId, traceId);
        }

        private void LogError(
            string traceId,
            string requestMethod,
            string? path,
            string? query,
            int statusCode)
        {
            _logger.LogWarning("TraceId={id}, RequestMethod={method}, Path={path}, QueryString={query}, StatusCode={status}",
                traceId,
                requestMethod,
                path,
                query,
                statusCode);
        }
    }
}
