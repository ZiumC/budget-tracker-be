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
            string? pageQueryValue = ParameterUtils
                .GetRequestParamValue(context, _page);
            string? pageSizeQueryValue = ParameterUtils
                .GetRequestParamValue(context, _pageSize);

            string message = $"{_config["Application:ErrorMessages:Query"]} (pagination)";

            try
            {
                int? page = ResponseUtils
                    .ParseInteger(pageQueryValue);
                int? pageSize = ResponseUtils
                    .ParseInteger(pageSizeQueryValue);

                if ((page != null && pageSize != null) && (page <= 0 || pageSize <= 0))
                {
                    ResponseUtils.Create400Response(context, message);
                    return;
                }
            }
            catch
            {
                ResponseUtils.Create400Response(context, message);
                return;
            }

            await _next(context);
        }
    }
}
