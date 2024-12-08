using BudgetTracker.Models.ErrorModels;
using Newtonsoft.Json;

namespace BudgetTracker.Tests.Utils
{
    internal static class HttpResponseMessageExtensions
    {
        internal static async Task<ResponseErrorModel?> GetProblemDetailsAsync(
            this HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("Should be error instead of success");
            }

            var responseBody = await new StreamReader(response.Content.ReadAsStream())
                .ReadToEndAsync();

            if (string.IsNullOrEmpty(responseBody))
            {
                return null;
            }

            return JsonConvert.DeserializeObject<ResponseErrorModel>(responseBody);
        }
    }
}
