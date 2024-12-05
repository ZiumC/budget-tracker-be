using BudgetTracker.Infrastructure.Requests.Headers;
using BudgetTracker.Infrastructure.Requests.Routes;

namespace BudgetTracker.Infrastructure.Middlewares
{
    public class RequestLoggerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggerMiddleware> _logger;

        public RequestLoggerMiddleware(
            RequestDelegate next, 
            ILogger<RequestLoggerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context) 
        {
            string newLine = Environment.NewLine;
            var request = context.Request;

            string baseString = "Logging {op}:>TraceId={t}>Method={m}>Operaiton={o}>" +
                "Query={q}>StatusCode={s}>Body={rb}>Ip={i}";
            request.Headers.TryGetValue(Headers.ForwardedIp, out var ipHeader);

            _logger.LogInformation(baseString.Replace(">", newLine),
                "request",
                context.TraceIdentifier,
                request.Method,
                request.Path.Value,
                request.Query.ToList(),
                "200",
                request.Body.ToString(),
                ipHeader);

            await _next(context);
        
        }

    }
}
