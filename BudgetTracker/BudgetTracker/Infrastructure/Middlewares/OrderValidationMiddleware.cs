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

            var allowedPaymentQuery = _config
                .GetSection("Application:Request:AllowedPaymentQuery:Order")
                .Get<string[]>();

            var allowedPlannedPaymentQuery = _config
                .GetSection("Application:Request:AllowedPlannedPaymentQuery:Order")
                .Get<string[]>();

            var allowedIncomeQuery = _config
                .GetSection("Application:Request:AllowedIncomeQuery:Order")
                .Get<string[]>();

            var allowedBudgetQuery = _config
                .GetSection("Application:Request:AllowedBudgetQuery:Order")
                .Get<string[]>();

            var allowedPaymentCategoryQuery = _config
                .GetSection("Application:Request:AllowedPaymentCategoryQuery:Order")
                .Get<string[]>();

            var excludedOptionsQuery = _config
                .GetSection("Application:Request:Order:ExcludedQuery:Order")
                .Get<string[]>();

            var orderOptions = _config
                .GetSection("Application:Request:Order:Options")
                .Get<string[]>();

            if (allowedPaymentQuery == null ||
                allowedPlannedPaymentQuery == null ||
                allowedIncomeQuery == null ||
                allowedBudgetQuery == null ||
                allowedPaymentCategoryQuery == null ||
                orderOptions == null ||
                excludedOptionsQuery == null)
            {
                throw new Exception("Appsettings.json is missconfigured");
            }

            var allowedRequestQuery = allowedPaymentQuery
                .Union(allowedIncomeQuery)
                .Union(allowedBudgetQuery)
                .Union(allowedPlannedPaymentQuery)
                .Union(allowedPaymentCategoryQuery);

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
                    excludedOptionsQuery.Contains(orderByQueryValue))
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
                if (!orderOptions.Contains(orderQueryValue, StringComparer.OrdinalIgnoreCase))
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
