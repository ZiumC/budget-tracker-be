using System;

namespace BudgetTracker.Infrastructure.Requests.Utils
{
    public static class ParameterUtils
    {
        public static string? GetRequestQueryValue(HttpContext context, string queryName)
        {
            var requestQuery = context.Request.Query;

            var queryValue = requestQuery
                .Where(x => x.Key == queryName)
                .Select(x => x.Value)
                .FirstOrDefault();

            return queryValue;
        }

        public static string? GetRequesParamValue(HttpContext context, string paramName)
        {
            context.Request.RouteValues.TryGetValue(paramName, out var result);
            return result?.ToString();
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

        public static Guid? ParseGuid(string? queryValue)
        {
            if (!string.IsNullOrEmpty(queryValue))
            {
                if (Guid.TryParse(queryValue, out Guid result))
                {
                    return result;
                }

                throw new Exception("Guid parsing problem");
            }
            return null;
        }
    }
}