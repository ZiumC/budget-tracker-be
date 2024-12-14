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

        public static int? ParseInteger(string? queryValue)
        {
            if (!string.IsNullOrEmpty(queryValue))
            {
                if (Int32.TryParse(queryValue, out int result))
                {
                    return result;
                }

                throw new Exception("Integer parsing problem");
            }
            return null;
        }

        public static DateTime? ParseDate(string? queryValue)
        {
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