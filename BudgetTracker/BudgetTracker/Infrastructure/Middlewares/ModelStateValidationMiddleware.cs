using BudgetTracker.Infrastructure.Requests.Utils;

namespace BudgetTracker.Infrastructure.Middlewares
{
    public class ModelStateValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _config;

        public ModelStateValidationMiddleware(
            RequestDelegate next
            , IConfiguration config)
        {
            _next = next;
            _config = config;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            await _next(context);

            ModelStateFeature? modelStateFeature = context.Features.Get<ModelStateFeature>();

            if (modelStateFeature != null)
            {

                if (!modelStateFeature.ModelState.IsValid)
                {
                    string? message = _config["Application:ErrorMessages:Model"];
                    ResponseUtils.Create422Response(context, message);
                    return;
                }
            }
        }
    }
}
