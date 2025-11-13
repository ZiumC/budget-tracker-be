using BudgetTracker.Models.Dtos;
using BudgetTracker.Models.Dtos.Auth;
using BudgetTracker.Models.Dtos.Statistics;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Models.ErrorModels;
using Newtonsoft.Json;

namespace BudgetTracker.Tests.Utils.Extensions
{
    internal static class HttpResponseMessageExtensions
    {
        internal static async Task<OtpAuthDto?> GetOtpAuthAsync(
            this HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("Should be success instead of error");
            }

            var responseBody = await new StreamReader(response.Content.ReadAsStream())
                .ReadToEndAsync();

            if (string.IsNullOrEmpty(responseBody))
            {
                return null;
            }

            return JsonConvert.DeserializeObject<OtpAuthDto>(responseBody);
        }

        internal static async Task<JwtDto?> GetTokenAsync(
            this HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("Should be success instead of error");
            }

            var responseBody = await new StreamReader(response.Content.ReadAsStream())
                .ReadToEndAsync();

            if (string.IsNullOrEmpty(responseBody))
            {
                return null;
            }

            return JsonConvert.DeserializeObject<JwtDto>(responseBody);
        }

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

        internal static string? GetHeaderValue(
            this HttpResponseMessage response, string headerName)
        {
            if (response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("Should be error instead of success");
            }

            if (response.Headers.TryGetValues(headerName, out var values))
            {
                return values.FirstOrDefault();
            }

            return null;
        }

        internal static async Task<GetReguralPaymentDto?> GetPaymentDtoAsync(
            this HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("Should be success instead of error");
            }

            var responseBody = await new StreamReader(response.Content.ReadAsStream())
                .ReadToEndAsync();

            if (string.IsNullOrEmpty(responseBody))
            {
                return null;
            }

            return JsonConvert.DeserializeObject<GetReguralPaymentDto>(responseBody);
        }

        internal static async Task<GetReguralPaymentDto[]?> GetPaymentsDtoAsync(
            this HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("Should be success instead of error");
            }

            var responseBody = await new StreamReader(response.Content.ReadAsStream())
                .ReadToEndAsync();

            if (string.IsNullOrEmpty(responseBody))
            {
                return null;
            }

            return JsonConvert.DeserializeObject<GetReguralPaymentDto[]>(responseBody);
        }

        internal static async Task<GetPlannedPaymentDto[]?> GetPlannedPaymentsDtoAsync(
            this HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("Should be success instead of error");
            }

            var responseBody = await new StreamReader(response.Content.ReadAsStream())
                .ReadToEndAsync();

            if (string.IsNullOrEmpty(responseBody))
            {
                return null;
            }

            return JsonConvert.DeserializeObject<GetPlannedPaymentDto[]>(responseBody);
        }

        internal static async Task<Dictionary<string, Dictionary<string, decimal>>?> GetStatisticsDtoAsync(
            this HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("Should be success instead of error");
            }

            var responseBody = await new StreamReader(response.Content.ReadAsStream())
                .ReadToEndAsync();

            if (string.IsNullOrEmpty(responseBody))
            {
                return null;
            }

            return JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, decimal>>>(responseBody);
        }

        internal static async Task<GetStatisticsSumDto?> GetBudgetStatisticsDtoAsync(
            this HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("Should be success instead of error");
            }

            var responseBody = await new StreamReader(response.Content.ReadAsStream())
                .ReadToEndAsync();

            if (string.IsNullOrEmpty(responseBody))
            {
                return null;
            }

            return JsonConvert.DeserializeObject<GetStatisticsSumDto>(responseBody);
        }

        internal static async Task<IEnumerable<GetBudgetStatisticsSumDto>?> GetBudgetsStatisticsDtoAsync(
            this HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("Should be success instead of error");
            }

            var responseBody = await new StreamReader(response.Content.ReadAsStream())
                .ReadToEndAsync();

            if (string.IsNullOrEmpty(responseBody))
            {
                return null;
            }

            return JsonConvert.DeserializeObject<IEnumerable<GetBudgetStatisticsSumDto>>(responseBody);
        }

        internal static async Task<GetIncomeDto[]?> GetIncomesDtoAsync(
            this HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("Should be success instead of error");
            }

            var responseBody = await new StreamReader(response.Content.ReadAsStream())
                .ReadToEndAsync();

            if (string.IsNullOrEmpty(responseBody))
            {
                return null;
            }

            return JsonConvert.DeserializeObject<GetIncomeDto[]>(responseBody);
        }

        internal static async Task<GetBudgetDto?> GetBudgetDtoAsync(
           this HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("Should be success instead of error");
            }

            var responseBody = await new StreamReader(response.Content.ReadAsStream())
                .ReadToEndAsync();

            if (string.IsNullOrEmpty(responseBody))
            {
                return null;
            }

            return JsonConvert.DeserializeObject<GetBudgetDto>(responseBody);
        }

        internal static async Task<GetBudgetDto[]?> GetBudgetsDtoAsync(
          this HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("Should be success instead of error");
            }

            var responseBody = await new StreamReader(response.Content.ReadAsStream())
                .ReadToEndAsync();

            if (string.IsNullOrEmpty(responseBody))
            {
                return null;
            }

            return JsonConvert.DeserializeObject<GetBudgetDto[]>(responseBody);
        }

        internal static async Task<ReturnGuidDto?> GetReturnedGuidDtoAsync(
          this HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("Should be success instead of error");
            }

            var responseBody = await new StreamReader(response.Content.ReadAsStream())
                .ReadToEndAsync();

            if (string.IsNullOrEmpty(responseBody))
            {
                return null;
            }

            return JsonConvert.DeserializeObject<ReturnGuidDto>(responseBody);
        }

        internal static async Task<ReturnPageDto?> GetPageDtoAsync(
           this HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("Should be success instead of error");
            }

            var responseBody = await new StreamReader(response.Content.ReadAsStream())
                .ReadToEndAsync();

            if (string.IsNullOrEmpty(responseBody))
            {
                return null;
            }

            return JsonConvert.DeserializeObject<ReturnPageDto>(responseBody);
        }

        internal static async Task<GetPaymentCategoryDto[]?> GetPaymentCategoriesDtoAsync(
            this HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("Should be success instead of error");
            }

            var responseBody = await new StreamReader(response.Content.ReadAsStream())
                .ReadToEndAsync();

            if (string.IsNullOrEmpty(responseBody))
            {
                return null;
            }

            return JsonConvert.DeserializeObject<GetPaymentCategoryDto[]>(responseBody);
        }

        internal static async Task<GetPaymentAssignmentDto?> GetPaymentAssignment(
            this HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("Should be success instead of error");
            }

            var responseBody = await new StreamReader(response.Content.ReadAsStream())
                .ReadToEndAsync();

            if (string.IsNullOrEmpty(responseBody))
            {
                return null;
            }

            return JsonConvert.DeserializeObject<GetPaymentAssignmentDto?>(responseBody);
        }

        internal static async Task<GetIncomeCategoryDto[]?> GetIncomeCategoriesDtoAsync(
            this HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("Should be success instead of error");
            }

            var responseBody = await new StreamReader(response.Content.ReadAsStream())
                .ReadToEndAsync();

            if (string.IsNullOrEmpty(responseBody))
            {
                return null;
            }

            return JsonConvert.DeserializeObject<GetIncomeCategoryDto[]>(responseBody);
        }

        internal static async Task<GetCategoryStatisticsSumDto?> GetBudgetCategoryStatsDtoAsync(
                this HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("Should be success instead of error");
            }

            var responseBody = await new StreamReader(response.Content.ReadAsStream())
                .ReadToEndAsync();

            if (string.IsNullOrEmpty(responseBody))
            {
                return null;
            }

            return JsonConvert.DeserializeObject<GetCategoryStatisticsSumDto>(responseBody);
        }

        internal static async Task<GetUserDto?> GetUserProfile(
                this HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("Should be success instead of error");
            }

            var responseBody = await new StreamReader(response.Content.ReadAsStream())
                .ReadToEndAsync();

            if (string.IsNullOrEmpty(responseBody))
            {
                return null;
            }

            return JsonConvert.DeserializeObject<GetUserDto>(responseBody);
        }
    }
}
