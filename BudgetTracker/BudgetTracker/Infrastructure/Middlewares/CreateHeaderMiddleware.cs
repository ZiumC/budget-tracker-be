using BudgetTracker.Infrastructure.Requests.Headers;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace BudgetTracker.Infrastructure.Middlewares
{
    public class CreateHeaderMiddleware
    {
        private readonly RequestDelegate _next;

        public CreateHeaderMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            await _next(context);

            var response = context.Response;
            int responseStatusCode = response.StatusCode;

            if (responseStatusCode == StatusCodes.Status400BadRequest ||
                responseStatusCode == StatusCodes.Status422UnprocessableEntity)
            {
                response.Headers.Append(HeaderNames.TraceId, context.TraceIdentifier);
            }
        }
    }
}
