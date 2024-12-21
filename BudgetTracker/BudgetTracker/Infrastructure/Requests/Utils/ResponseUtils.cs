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
    }
}
