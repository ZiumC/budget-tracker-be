using BudgetTracker.Configurations.RequestConfig;
using BudgetTracker.Infrastructure.Requests.Utils;
using Newtonsoft.Json;

namespace BudgetTracker.Infrastructure.Middlewares
{
    public class GuidValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _config;
        private readonly string _guid = ParamNamesConfig.GuidParamName;

        public GuidValidationMiddleware(RequestDelegate next, IConfiguration config)
        {
            _next = next;
            _config = config;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            string? guidParamValue = ParameterUtils
                .GetRequesParamValue(context, _guid);

            string? message = _config["Application:ErrorMessages:Guid"];

            try
            {
                ParameterUtils.ParseGuid(guidParamValue);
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
