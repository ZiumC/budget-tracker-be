using BudgetTracker.Infrastructure.Requests.Headers;
using Microsoft.AspNetCore.Mvc;

namespace BudgetTracker.Infrastructure.Middlewares
{
    public class RequestLoggerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggerMiddleware> _logger;
        private readonly string _newLine = Environment.NewLine;
        private readonly string _requestLogTemplate;
        private readonly string _responseLogTemplate;

        public RequestLoggerMiddleware(
            RequestDelegate next,
            ILogger<RequestLoggerMiddleware> logger)
        {
            _next = next;
            _logger = logger;

            _requestLogTemplate = "Logging Request:>TraceId={ti}>" +
                "Method={m}>ServiceOperatoin={so}>Request={r}>" +
                "Query={q}>ClientIp={ci}>RequestBody={b}>";

            _responseLogTemplate = "Logging Response:>TraceId={ti}>" +
                "StatusCode={sc}>ResponseBody={b}>";
        }

        public async Task InvokeAsync(HttpContext context)
        {
            string traceId = context.TraceIdentifier;
            LogRequest(context, traceId);

            var response = context.Response;
            var originalResponseStream = response.Body;
            using var responseBodyStream = new MemoryStream();
            response.Body = responseBodyStream;

            try
            {
                await _next(context);
                LogResponse(context.Response, traceId);
            }
            finally
            {
                await responseBodyStream.CopyToAsync(originalResponseStream);
                response.Body = originalResponseStream;
            }
        }

        private void LogRequest(HttpContext context, string traceId)
        {
            var request = context.Request;

            var endpoint = context.GetEndpoint();
            var routeEndpoint = endpoint?.Metadata
                .Select(x => x.ToString())
                .Where(x => !string.IsNullOrEmpty(x) && x.Contains("Route"));

            bool isPost = request.Method
                .Where(x => x.Equals("POST"))
                .FirstOrDefault()
                .Equals(true);

            _logger.LogInformation(
                _requestLogTemplate.Replace(">", _newLine),
                traceId,
                request.Method,
                routeEndpoint,
                request.Path.HasValue ? request.Path.Value : null,
                request.QueryString.HasValue ? request.QueryString.Value : null,
                GetRequestHeader(request.Headers, Headers.ClientIp),
                isPost ? request.Body : null);
        }

        private async void LogResponse(HttpResponse response, string traceId)
        {
            response.Body.Seek(0, SeekOrigin.Begin);
            var responseBody = await new StreamReader(response.Body).ReadToEndAsync();
            response.Body.Seek(0, SeekOrigin.Begin);

            _logger.LogInformation(
                 _responseLogTemplate.Replace(">", _newLine),
                traceId,
                response.StatusCode,
                responseBody);
        }


        private string? GetRequestHeader(IHeaderDictionary headers, string headerName)
        {
            headers.TryGetValue(headerName, out var headerValue);
            return headerValue;
        }

    }
}
