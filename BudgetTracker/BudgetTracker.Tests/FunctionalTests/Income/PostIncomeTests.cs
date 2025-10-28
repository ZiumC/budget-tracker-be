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
    public class PostIncomeTests : IntegrationTestBase
    {
        private readonly HttpClient _client;
        public PostIncomeTests(WebApplicationFactory<Program> factory) : base(factory)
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
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string requestUri = $"/api/Budgets/{janBudgetGuid}/income";
            var incomeDto = new PostIncomeDto
            {
                Name = "testIncome",
                Wage = 20m,
                IsSurplus = false,
                IdIncomeCategory = DbSeed.IncomeCategory.Savings,
                AssignmentComment = ""
            };

            //Act
            var response = await _client.PostAsJsonAsync(requestUri, incomeDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var returnedGuid = await response.GetReturnedGuidDtoAsync();
            returnedGuid.Should().NotBeNull();
            returnedGuid?.Id.Should().NotBeEmpty();
        }

        [Fact]
        public async Task Should_ReturnUnprocessableEntity_WhenPayloadIsInvalid()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string requestUri = $"/api/Budgets/{janBudgetGuid}/income";
            var incomeDto = new PostIncomeDto
            {
                Name = "",
                Wage = -2,
                IsSurplus = false
            };

            //Act
            var response = await _client.PostAsJsonAsync(requestUri, incomeDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unprocessable Entity");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status422UnprocessableEntity);
            responseProblem?.Message.Should().Be("Model contains errors");
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenBudgetNotExist()
        {
            //Arrange
            string randomGuid = Guid.NewGuid().ToString();
            string requestUri = $"/api/Budgets/{randomGuid}/income";
            var incomeDto = new PostIncomeDto
            {
                Name = "testtest",
                Wage = 2m,
                IsSurplus = false
            };

            //Act
            var response = await _client.PostAsJsonAsync(requestUri, incomeDto);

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
        public async Task Should_ReturnOk_WhenIncomeCategoryNotExist()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string requestUri = $"/api/Budgets/{janBudgetGuid}/income";
            var incomeDto = new PostIncomeDto
            {
                Name = "testIncome",
                Wage = 20m,
                IsSurplus = false,
                IdIncomeCategory = Guid.NewGuid(),
                AssignmentComment = ""
            };

            //Act
            var response = await _client.PostAsJsonAsync(requestUri, incomeDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            responseProblem?.Message.Should().BeNullOrEmpty();
        }
    }
}
