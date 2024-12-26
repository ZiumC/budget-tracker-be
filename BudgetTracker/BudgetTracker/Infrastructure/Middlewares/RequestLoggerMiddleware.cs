using BudgetTracker.Configurations.RequestConfig;
using BudgetTracker.Infrastructure.Requests.Utils;
using System.Text;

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
                "StatusCode={sc}>ResponseBody={b}>ModelErrors={me}>";
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var request = context.Request;
            string traceId = context.TraceIdentifier;
            string requestMethod = context.Request.Method;

            var endpoint = context.GetEndpoint();
            var serviceOperation = endpoint?.Metadata
                .Select(x => x.ToString())
                .Where(x => !string.IsNullOrEmpty(x) && x.Contains("Route"))
                .LastOrDefault()
                ?.Replace("Route: ", "");

            if (requestMethod.Equals("POST") ||
                requestMethod.Equals("PUT") ||
                requestMethod.Equals("PATCH"))
            {
                string requestBody = "";
                try
                {
                    request.EnableBuffering();
                    request.Body.Seek(0, SeekOrigin.Begin);
                    requestBody = await new StreamReader(request.Body, Encoding.UTF8)
                        .ReadToEndAsync();
                    request.Body.Seek(0, SeekOrigin.Begin);
                }
                catch
                {
                    throw;
                }
                LogRequest(
                    request, 
                    traceId,
                    serviceOperation,
                    requestBody);
            }
            else
            {
                LogRequest(
                    request, 
                    traceId, 
                    serviceOperation);
            }

            var response = context.Response;
            var originalResponseStream = response.Body;
            using var responseBodyStream = new MemoryStream();
            response.Body = responseBodyStream;

            try
            {
                await _next(context);
                LogResponse(
                    response, 
                    traceId,
                    GetModelErrors(context));
            }
            finally
            {
                await responseBodyStream.CopyToAsync(originalResponseStream);
                response.Body = originalResponseStream;
            }
        }

        private void LogRequest(
            HttpRequest request,
            string traceId,
            string? operation,
            string? requestBody = null)
        {
            _logger.LogInformation(
                _requestLogTemplate.Replace(">", _newLine),
                traceId,
                request.Method,
                operation,
                request.Path.HasValue ? request.Path.Value : null,
                request.QueryString.HasValue ? request.QueryString.Value : null,
                GetRequestHeader(request.Headers, HeaderNamesConfig.ClientIp),
                requestBody);
        }

        private async void LogResponse(
            HttpResponse response,
            string traceId,
            Dictionary<string, string> modelErrors)
        {
            response.Body.Seek(0, SeekOrigin.Begin);
            var responseBody = await new StreamReader(response.Body).ReadToEndAsync();
            response.Body.Seek(0, SeekOrigin.Begin);

            _logger.LogInformation(
                 _responseLogTemplate.Replace(">", _newLine),
                traceId,
                response.StatusCode,
                responseBody,
                modelErrors);
        }

        private Dictionary<string, string> GetModelErrors(HttpContext context)
        {
            var modelFeature = context.Features.Get<ModelStateFeature>();
            var modelErrors = new Dictionary<string, string>();

            if (modelFeature != null)
            {
                var errorFields = modelFeature.ModelState
                    .Where(ms => ms.Value.Errors.Any())
                    .Select(ms => new
                    {
                        Field = ms.Key,
                        Errors = ms.Value.Errors
                            .Select(e => e.ErrorMessage)
                    });

                foreach (var field in errorFields)
                {
                    string resultErrors = "";
                    var fieldErrors = field.Errors;

                    for (int index = 0; index < fieldErrors.Count(); index++)
                    {
                        resultErrors = resultErrors + fieldErrors.ElementAt(index);
                        if ((index + 1) < fieldErrors.Count())
                        {
                            resultErrors = resultErrors + " | ";
                        }
                    }
                    modelErrors.Add(field.Field, resultErrors);
                }
            }
            return modelErrors;
        }

        private string? GetRequestHeader(IHeaderDictionary headers, string headerName)
        {
            headers.TryGetValue(headerName, out var headerValue);
            return headerValue;
        }

    }
}
