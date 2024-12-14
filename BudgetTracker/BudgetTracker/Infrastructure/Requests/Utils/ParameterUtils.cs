namespace BudgetTracker.Infrastructure.Requests.Utils
{
    public static class ParameterUtils
    {
        public static string? GetRequestParamValue(HttpContext context, string paramName)
        {
            var requestQuery = context.Request.Query;

            var queryValue = requestQuery
                .Where(x => x.Key == paramName)
                .Select(x => x.Value)
                .FirstOrDefault();

            return queryValue;
        }
    }
}