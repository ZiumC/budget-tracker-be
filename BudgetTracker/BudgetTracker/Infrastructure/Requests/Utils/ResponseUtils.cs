using Newtonsoft.Json;

namespace BudgetTracker.Infrastructure.Requests.Utils
{
    public static class ResponseUtils
    {
        public async static void Create400Response(HttpContext context, string? message)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = StatusCodes.Status400BadRequest;

            var errorModel = new ErrorModelUtils()
                .Create400ErrorModel(
                    context.Request.Path,
                    message);

            string json = JsonConvert.SerializeObject(errorModel);
            await context.Response.WriteAsync(json);
            return;
        }

        public async static void Create403Response(HttpContext context, string? message)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = StatusCodes.Status403Forbidden;

            var errorModel = new ErrorModelUtils()
                .Create403ErrorModel(
                    context.Request.Path,
                    message);

            string json = JsonConvert.SerializeObject(errorModel);
            await context.Response.WriteAsync(json);
            return;
        }

        public async static void Create422Response(HttpContext context, string? message)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;

            var errorModel = new ErrorModelUtils()
                .Create422ErrorModel(
                    context.Request.Path,
                    message);

            string json = JsonConvert.SerializeObject(errorModel);
            await context.Response.WriteAsync(json);
            return;
        }
    }
}
