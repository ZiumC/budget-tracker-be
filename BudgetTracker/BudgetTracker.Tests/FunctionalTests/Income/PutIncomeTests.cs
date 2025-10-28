using BudgetTracker.Configurations;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace BudgetTracker.Tests.FunctionalTests.Income
{
    public class PutIncomeTests : IntegrationTestBase
    {
        private readonly HttpClient _client;
        public PutIncomeTests(WebApplicationFactory<Program> factory) : base(factory)
        {
            _client = factory.CreateClient();

            string loginUri = "/api/Auth/login";
            var loginRequest = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User1.Login,
                Password = DbSeed.User.User1.Password
            };

            var loginResponse = _client.PostAsJsonAsync(loginUri, loginRequest).Result;
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Bearer",
                loginResponse.GetTokenAsync().Result!.AccessToken);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenPayloadAndGuidAreValid()
        {
            //Arrange
            Guid surplusIncomeGuid = DbSeed.Income.Surplus;
            string requestUri = $"/api/Incomes/{surplusIncomeGuid}";
            var paymentDto = new PutIncomeDto
            {
                Name = "aaaaaaaaaa",
                Wage = 133.00m,
                IsSurplus = false,
                IdIncomeCategory = DbSeed.IncomeCategory.Savings,
                AssignmentComment = "ABC"
            };

            //Act
            var response = await _client.PutAsJsonAsync(requestUri, paymentDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenIncomeCategoryNotFound()
        {
            //Arrange
            Guid surplusIncomeGuid = DbSeed.Income.Surplus;
            string requestUri = $"/api/Incomes/{surplusIncomeGuid}";
            var paymentDto = new PutIncomeDto
            {
                Name = "aaaaaaaaaa",
                Wage = 133.00m,
                IsSurplus = false,
                IdIncomeCategory = DbSeed.PaymentCategory.Savings,
                AssignmentComment = "ABC"
            };

            //Act
            var response = await _client.PutAsJsonAsync(requestUri, paymentDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            responseProblem?.Message.Should().BeNullOrEmpty();
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenIncomeGuidNotExist()
        {
            //Arrange
            string randomGuid = Guid.NewGuid().ToString();
            string requestUri = $"/api/Incomes/{randomGuid}";
            var incomeDto = new PutIncomeDto
            {
                Name = "aaaaaaaaaa",
                Wage = 133.00m,
                IsSurplus = false
            };

            //Act
            var response = await _client.PutAsJsonAsync(requestUri, incomeDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            responseProblem?.Message.Should().BeNullOrEmpty();
        }

        [Fact]
        public async Task Should_ReturnUnprocessableEntity_WhenPayloadIsInvalid()
        {
            //Arrange
            Guid surplusIncomeGuid = DbSeed.Income.Surplus;
            string requestUri = $"/api/Payments/{surplusIncomeGuid}";
            var incomeDto = new PutIncomeDto
            {
                Name = "",
                Wage = -133.00m,
                IsSurplus = false
            };

            //Act
            var response = await _client.PutAsJsonAsync(requestUri, incomeDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unprocessable Entity");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status422UnprocessableEntity);
            responseProblem?.Message.Should().Be("Model contains errors");
        }
    }
}
