using BudgetTracker.Configurations;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace BudgetTracker.Tests.FunctionalTests.Budget
{
    public class PostBudgetTests : IntegrationTestBase
    {
        protected readonly HttpClient _client;
        public PostBudgetTests(WebApplicationFactory<Program> factory) : base(factory)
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
        public async Task Should_ReturnOk_WhenBudgetDateIsMarch()
        {
            //Arrange
            var validBudgetDate = DateTime.Parse("01.04.2025");
            string requestUri = $"/api/Budgets?" +
                $"budgetDate={validBudgetDate}";

            //Act
            var response = await _client.PostAsync(requestUri, null);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var returnedGuid = await response.GetReturnedGuidDtoAsync();
            returnedGuid.Should().NotBeNull();
            returnedGuid?.Id.Should().NotBeEmpty();
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenBudgetDateIsInvalid()
        {
            //Arrange
            var invalidBudgetDate = "azsddasasdsadasd";
            string requestUri = $"/api/Budgets?" +
                $"budgetDate={invalidBudgetDate}";

            //Act
            var response = await _client.PostAsync(requestUri, null);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Invalid query (date)");
        }

        [Fact]
        public async Task Should_ReturnConflict_WhenBudgetAlreadyExist()
        {
            //Arrange
            DateTime validBudgetDate = DbSeed.BudgetDate.JanStartDate.Date;
            string requestUri = $"/api/Budgets?" +
                $"budgetDate={validBudgetDate}";

            //Act
            var response = await _client.PostAsync(requestUri, null);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.Conflict);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Conflict");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status409Conflict);
            responseProblem?.Message.Should().Be("Resource alreaty exist");
        }
    }
}
