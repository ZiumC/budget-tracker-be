using BudgetTracker.Configurations.RequestConfig;
using BudgetTracker.Infrastructure.Requests.Utils;

namespace BudgetTracker.Infrastructure.Middlewares
{
    public class OrderValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _config;
        private readonly string _orderBy = ParamNamesConfig.OrderByParamName;
        private readonly string _order = ParamNamesConfig.OrderParamName;

        public OrderValidationMiddleware(
            RequestDelegate next,
            IConfiguration config)
        {
            _next = next;
            _config = config;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            string? orderByQueryValue = ParameterUtils
                .GetRequestQueryValue(context, _orderBy);
            string? orderQueryValue = ParameterUtils
                .GetRequestQueryValue(context, _order);

            var allowedRequestQuery = _config
                .GetSection("Application:Request:AllowedQuery").Get<string[]>();
            var requestOrder = _config
                .GetSection("Application:Request:Order").Get<string[]>();
            var excludedQueryInOrder = _config
                .GetSection("Application:Request:ExcludedQueryInOrder").Get<string[]>();

            if (allowedRequestQuery == null ||
                requestOrder == null ||
                excludedQueryInOrder == null)
            {
                throw new Exception("Appsettings.json is missconfigured");
            }

            if (!string.IsNullOrEmpty(orderByQueryValue))
            {
                string message;
                if (!allowedRequestQuery.Contains(orderByQueryValue, StringComparer.OrdinalIgnoreCase))
                {
                    message = $"{_config["Application:ErrorMessages:Query"]} (order by)";
                    ResponseUtils.Create400Response(context, message);
                    return;
                }

                if (!string.IsNullOrEmpty(orderQueryValue) &&
                    excludedQueryInOrder.Contains(orderByQueryValue))
                {
                    message = $"{_config["Application:ErrorMessages:Query"]} " +
                        $"(order '{orderQueryValue}' not allowed in query '{orderByQueryValue}')";
                    ResponseUtils.Create400Response(context, message);
                    return;
                }
            }

            if (!string.IsNullOrEmpty(orderQueryValue))
            {
                string message;
                if (!requestOrder.Contains(orderQueryValue, StringComparer.OrdinalIgnoreCase))
                {
                    message = $"{_config["Application:ErrorMessages:Query"]} (order)";
                    ResponseUtils.Create400Response(context, message);
                    return;
                }

                if (string.IsNullOrEmpty(orderByQueryValue))
                {
                    message = $"{_config["Application:ErrorMessages:Query"]} (missing order by)";
                    ResponseUtils.Create400Response(context, message);
                    return;
                }
            }

            await _next(context);
        }
    }
}
