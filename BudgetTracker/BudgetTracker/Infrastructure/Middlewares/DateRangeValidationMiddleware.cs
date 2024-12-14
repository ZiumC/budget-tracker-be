using BudgetTracker.Infrastructure.Requests.Routes;
using BudgetTracker.Infrastructure.Requests.Utils;
using Newtonsoft.Json;

namespace BudgetTracker.Infrastructure.Middlewares
{
    public class DateRangeValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _config;
        private readonly string _fromDate = ApiRoutes.FromDateParamName;
        private readonly string _toDate = ApiRoutes.ToDateParamName;

        public DateRangeValidationMiddleware(
            RequestDelegate next,
            IConfiguration config)
        {
            _next = next;
            _config = config;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                DateTime? fromDate = GetDateValue(context, _fromDate);
                DateTime? toDate = GetDateValue(context, _toDate);

                if ((fromDate.HasValue && toDate.HasValue) &&
                toDate.Value > fromDate.Value)
                {
                    ReturnBadRequest(context);
                    return;
                }
            }
            catch (Exception ex)
            {
                ReturnBadRequest(context);
                return;
            }

            await _next(context);
        }

        private async void ReturnBadRequest(HttpContext context) 
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = StatusCodes.Status400BadRequest;

            var errorModel = new ErrorModelCreator()
                .Create400ErrorModel(
                    context.Request.Path,
                    _config["Application:ErrorMessages:Query"]);
            string json = JsonConvert.SerializeObject(errorModel);
            await context.Response.WriteAsync(json);
        }

        private DateTime? GetDateValue(HttpContext context, string paramName)
        {
            var requestQuery = context.Request.Query;

            var queryValue = requestQuery
                .Where(x => x.Key == paramName)
                .Select(x => x.Value)
                .FirstOrDefault();

            if (!string.IsNullOrEmpty(queryValue))
            {
                if (DateTime.TryParse(queryValue, out DateTime result))
                {
                    return result;
                }
                throw new Exception("Date parsing problem");
            }
            return null;
        }
    }
}
