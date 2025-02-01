using BudgetTracker.Configurations.RequestConfig;
using BudgetTracker.Infrastructure.Requests.Utils;

namespace BudgetTracker.Infrastructure.Middlewares
{
    public class OrderTypesValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _config;
        private readonly string _orderType = ParamNamesConfig.OrderTypeParamName;

        public OrderTypesValidationMiddleware(
            RequestDelegate next,
            IConfiguration config)
        {
            _next = next;
            _config = config;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            string? orderTypeQueryValue = ParameterUtils
                .GetRequestQueryValue(context, _orderType);
            var allowedRequestQuery = _config
                .GetSection("Application:Request:AllowedQuery").Get<string[]>();

            if (allowedRequestQuery == null)
            {
                throw new Exception("Appsettings.json is missconfigured");
            }

            if (!string.IsNullOrEmpty(orderTypeQueryValue))
            {
                string message = $"{_config["Application:ErrorMessages:Query"]} (order type)";
                if (!allowedRequestQuery.Contains(orderTypeQueryValue))
                {
                    ResponseUtils.Create400Response(context, message);
                    return;
                }
            }

            await _next(context);
        }
    }
}
