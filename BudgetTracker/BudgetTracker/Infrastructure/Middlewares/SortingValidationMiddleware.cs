using BudgetTracker.Configurations.RequestConfig;
using BudgetTracker.Infrastructure.Requests.Utils;

namespace BudgetTracker.Infrastructure.Middlewares
{
    public class SortingValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _config;
        private readonly string[] _orderByValues = ["asc", "desc"];

        public SortingValidationMiddleware(
            RequestDelegate next,
            IConfiguration config)
        {
            _next = next;
            _config = config;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            string? orderByQueryValue = ParameterUtils
                .GetRequestQueryValue(context, ParamNamesConfig.OrderByParamName);

            if (!string.IsNullOrEmpty(orderByQueryValue))
            {
                orderByQueryValue = orderByQueryValue.ToLower();
                if (!_orderByValues.Contains(orderByQueryValue))
                {
                    string message = $"{_config["Application:ErrorMessages:Query"]} (orderBy)";
                    ResponseUtils.Create400Response(context, message);
                    return;
                }
            }

            await _next(context);
        }
    }
}
