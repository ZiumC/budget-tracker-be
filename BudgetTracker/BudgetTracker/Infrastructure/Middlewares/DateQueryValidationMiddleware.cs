using BudgetTracker.Configurations.RequestConfig;
using BudgetTracker.Infrastructure.Requests.Utils;

namespace BudgetTracker.Infrastructure.Middlewares
{
    public class DateQueryValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _config;
        private readonly string _fromDate = ParamNamesConfig.FromDateParamName;
        private readonly string _toDate = ParamNamesConfig.ToDateParamName;
        private readonly string _budgetDate = ParamNamesConfig.BudgetDateParamName;

        public DateQueryValidationMiddleware(
            RequestDelegate next,
            IConfiguration config)
        {
            _next = next;
            _config = config;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            string? fromDateQueryValue = ParameterUtils
                .GetRequestQueryValue(context, _fromDate);

            string? toDateQueryValue = ParameterUtils
                .GetRequestQueryValue(context, _toDate);

            string? budgetDateQueryValue = ParameterUtils
                .GetRequestQueryValue(context, _budgetDate);

            string message = $"{_config["Application:ErrorMessages:Query"]} (date)";

            try
            {
                DateTime? fromDate = ParameterUtils
                    .ParseDate(fromDateQueryValue);

                DateTime? toDate = ParameterUtils
                    .ParseDate(toDateQueryValue);

                DateTime? budgetDate = ParameterUtils
                    .ParseDate(budgetDateQueryValue);

                if ((fromDate.HasValue && toDate.HasValue) &&
                toDate.Value <= fromDate.Value)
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
