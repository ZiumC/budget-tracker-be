using BudgetTracker.Infrastructure.Requests.Routes;
using BudgetTracker.Infrastructure.Requests.Utils;
using Newtonsoft.Json;

namespace BudgetTracker.Infrastructure.Middlewares
{
    public class PaginateValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _config;
        private readonly string _page = ApiRoutes.PageParamName;
        private readonly string _pageSize = ApiRoutes.PageSizeParamName;

        public PaginateValidationMiddleware(
            RequestDelegate next,
            IConfiguration config)
        {
            _next = next;
            _config = config;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            int? page = GetValue(context, _page);
            int? pageSize = GetValue(context, _pageSize);

            if ((page != null && pageSize != null) && (page <= 0 || pageSize <= 0))
            {
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;

                var errorModel = new ErrorModelCreator()
                    .Create422ErrorModel(
                        context.Request.Path,
                        _config["Application:ErrorMessages:Query"]);
                string json = JsonConvert.SerializeObject(errorModel);
                await context.Response.WriteAsync(json);
                return;
            }

            await _next(context);
        }

        private int? GetValue(HttpContext context, string paramName)
        {
            var requestQuery = context.Request.Query;

            var queryValue = requestQuery
                .Where(x => x.Key == paramName)
                .Select(x => x.Value)
                .FirstOrDefault();

            if (!string.IsNullOrEmpty(queryValue) && Int32.TryParse(queryValue, out int result))
            {
                return result;
            }

            return null;
        }
    }
}
