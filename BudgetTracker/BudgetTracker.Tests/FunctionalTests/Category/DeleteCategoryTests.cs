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

namespace BudgetTracker.Tests.FunctionalTests.Category
{
    public class DeleteCategoryTests : IntegrationTestBase
    {
        protected readonly HttpClient _client;
        public DeleteCategoryTests(WebApplicationFactory<Program> factory) : base(factory)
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
        public async Task Should_ReturnNoContent_WhenCategoryExist()
        {
            //Arrange
            Guid categoryGuid = DbSeed.PaymentCategory.Savings;
            string requestUri = $"/api/Categories/payment/{categoryGuid}";

            //Act
            var response = await _client.DeleteAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenCategoryNotExist()
        {
            //Arrange
            Guid randomGuid = Guid.NewGuid();
            string requestUri = $"/api/Categories/payment/{randomGuid}";

            //Act
            var response = await _client.DeleteAsync(requestUri);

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
        public async Task Should_ReturnBadRequest_WhenGuidIsInvalid()
        {
            //Arrange
            string invalidGuid = "dupoaduopapaa";
            string requestUri = $"/api/Categories/payment/{invalidGuid}";

            //Act
            var response = await _client.DeleteAsync(requestUri);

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
        public async Task Should_ReturnNoContent_WhenIncomeCategoryExist()
        {
            //Arrange
            Guid categoryGuid = DbSeed.IncomeCategory.Savings;
            string requestUri = $"/api/Categories/income/{categoryGuid}";

            //Act
            var response = await _client.DeleteAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenIncomeCategoryGuidIsInvalid()
        {
            //Arrange
            string invalidGuid = "dupoaduopapaa";
            string requestUri = $"/api/Categories/income/{invalidGuid}";

            //Act
            var response = await _client.DeleteAsync(requestUri);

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
        public async Task Should_ReturnNotFound_WhenIncomeCategoryNotExist()
        {
            //Arrange
            Guid randomGuid = Guid.NewGuid();
            string requestUri = $"/api/Categories/income/{randomGuid}";

            //Act
            var response = await _client.DeleteAsync(requestUri);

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
