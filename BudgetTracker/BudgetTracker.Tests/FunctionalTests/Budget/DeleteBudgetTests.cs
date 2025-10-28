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
    public class DeleteBudgetTests : IntegrationTestBase
    {
        public DeleteBudgetTests(WebApplicationFactory<Program> factory) : base(factory) { }


        [Fact]
        public async Task Should_ReturnBadRequest_WhenBudgetGuidIsInvalid()
        {
            //Arrange
            string invalidGuid = "AAAAAAA";
            string requestUri = $"/api/Budgets/{invalidGuid}";
            string loginUri = "/api/Auth/login";
            var loginRequest = new LoginDto
            {
                EmailOrLogin = "Test1",
                Password = "test"
            };

            //Act
            var loginResponse = await Client.PostAsJsonAsync(loginUri, loginRequest);
            var token = await loginResponse.GetTokenAsync();
            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Bearer",
                token!.AccessToken);

            var response = await Client.DeleteAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Invalid guid");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenBudgetGuidNotExist()
        {
            //Arrange
            string randomGuid = Guid.NewGuid().ToString();
            string requestUri = $"/api/Budgets/{randomGuid}";

            //Act
            var response = await Client.DeleteAsync(requestUri);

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
