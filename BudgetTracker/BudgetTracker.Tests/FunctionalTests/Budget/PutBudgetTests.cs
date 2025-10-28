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

namespace BudgetTracker.Tests.FunctionalTests.Budget
{
    public class PutBudgetTests : IntegrationTestBase
    {
        protected readonly HttpClient _client;
        public PutBudgetTests(WebApplicationFactory<Program> factory) : base(factory)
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
        public async Task Should_ReturnNotFound_WhenBudgetGuidNotExist()
        {
            //Arrange
            string randomGuid = Guid.NewGuid().ToString();
            string requestUri = $"/api/Budgets/{randomGuid}";
            var budgetDto = new PutBudgetDto
            {
                Name = "AAAA",
                DateStart = DateTime.Parse("01.02.2024"),
                DateEnd = DateTime.Parse("28.02.2024")
            };

            //Act
            var response = await _client.PutAsJsonAsync(requestUri, budgetDto);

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
        public async Task Should_ReturnUnprocessableEntity_WhenDatesAreInvalid()
        {
            //Arrange
            Guid febBudgetGuid = DbSeed.Budget.Feb;
            string requestUri = $"/api/Budgets/{febBudgetGuid}";
            var budgetDto = new PutBudgetDto
            {
                Name = "AAAA",
                DateStart = DateTime.Parse("01.02.2024"),
                DateEnd = DateTime.Parse("01.02.2024")
            };

            //Act
            var response = await _client.PutAsJsonAsync(requestUri, budgetDto);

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
        public async Task Should_ReturnNoContent_WhenBudgetDataIsValid()
        {
            //Arrange
            Guid febBudgetGuid = DbSeed.Budget.Feb;
            string requestUri = $"/api/Budgets/{febBudgetGuid}";
            var budgetDto = new PutBudgetDto
            {
                Name = "AAAA",
                DateStart = DbSeed.BudgetDate.FebStartDate,
                DateEnd = DbSeed.BudgetDate.FebEndDate
            };

            //Act
            var response = await _client.PutAsJsonAsync(requestUri, budgetDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

    }
}
