using BudgetTracker.Configurations.RequestConfig;
using BudgetTracker.Infrastructure.Requests.Utils;

namespace BudgetTracker.Infrastructure.Middlewares
{
    public class PaginateValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _config;
        private readonly string _page = ParamNamesConfig.PageParamName;
        private readonly string _pageSize = ParamNamesConfig.PageSizeParamName;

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
                .GetRequestQueryValue(context, _page);
            string? pageSizeQueryValue = ParameterUtils
                .GetRequestQueryValue(context, _pageSize);

            string message = $"{_config["Application:ErrorMessages:Query"]} (pagination)";

            try
            {
                int? page = ParameterUtils
                    .ParseInteger(pageQueryValue);
                int? pageSize = ParameterUtils
                    .ParseInteger(pageSizeQueryValue);

                if (page <= 0 || pageSize <= 0)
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
