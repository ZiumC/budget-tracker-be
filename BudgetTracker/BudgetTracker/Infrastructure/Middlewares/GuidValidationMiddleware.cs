using BudgetTracker.Infrastructure.Requests.Routes;
using BudgetTracker.Infrastructure.Requests.Utils;
using Newtonsoft.Json;

namespace BudgetTracker.Infrastructure.Middlewares
{
    public class GuidValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _config;
        private readonly string _guid = ApiRoutes.GuidParamName;

        public GuidValidationMiddleware(RequestDelegate next, IConfiguration config)
        {
            _next = next;
            _config = config;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.RouteValues.TryGetValue(_guid, out var routeValue))
            {
                string? guid = routeValue?.ToString();

                if (string.IsNullOrEmpty(guid) || !Guid.TryParse(guid, out _))
                {
                    context.Response.ContentType = "application/json";
                    context.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
                    var errorModel = new ErrorModelCreator().Create422ErrorModel(
                        context.Request.Path,
                        _config["Application:ErrorMessages:Guid"]
                        );
                    await context.Response.WriteAsync(JsonConvert.SerializeObject(errorModel));
                    return;
                }
            }

            await _next(context);
        }
    }
}
