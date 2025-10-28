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

namespace BudgetTracker.Tests.FunctionalTests.Category
{
    public class PostCategoryTests : IntegrationTestBase
    {
        protected readonly HttpClient _client;
        public PostCategoryTests(WebApplicationFactory<Program> factory) : base(factory)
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
        public async Task Should_ReturnUnprocessableEntity_WhenThereAreThreeTrueFlag()
        {
            //Arrange
            string requestUri = $"/api/Categories/payment";
            var paymentCategoryDto = new PostPaymentCategoryDto
            {
                Name = "string",
                Description = "string",
                IsWants = true,
                IsNeeds = true,
                IsSavings = true
            };

            //Act
            var response = await _client.PostAsJsonAsync(requestUri, paymentCategoryDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unprocessable Entity");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status422UnprocessableEntity);
            responseProblem?.Message.Should().Be("Model contains errors (exactly one true can be)");
        }

        [Fact]
        public async Task Should_ReturnUnprocessableEntity_WhenThereAreTwoTrueFlag()
        {
            //Arrange
            string requestUri = $"/api/Categories/payment";
            var paymentCategoryDto = new PostPaymentCategoryDto
            {
                Name = "string",
                Description = "string",
                IsWants = true,
                IsNeeds = false,
                IsSavings = true
            };

            //Act
            var response = await _client.PostAsJsonAsync(requestUri, paymentCategoryDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unprocessable Entity");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status422UnprocessableEntity);
            responseProblem?.Message.Should().Be("Model contains errors (exactly one true can be)");
        }

        [Fact]
        public async Task Should_ReturnUnprocessableEntity_WhenThereAreNoTrueFlag()
        {
            //Arrange
            string requestUri = $"/api/Categories/payment";
            var paymentCategoryDto = new PostPaymentCategoryDto
            {
                Name = "string",
                Description = "string",
                IsWants = false,
                IsNeeds = false,
                IsSavings = false
            };

            //Act
            var response = await _client.PostAsJsonAsync(requestUri, paymentCategoryDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unprocessable Entity");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status422UnprocessableEntity);
            responseProblem?.Message.Should().Be("Model contains errors (exactly one true can be)");
        }

        [Fact]
        public async Task Should_ReturnUnprocessableEntity_WhenPaymentCategoryPayloadIsInvalid()
        {
            //Arrange
            string requestUri = $"/api/Categories/payment";
            string paymentCategoryDto = "{\"name\":\"string\",\"description\":\"string\",\"isNeeds\":true}";

            //Act
            var response = await _client.PostAsJsonAsync(requestUri, paymentCategoryDto);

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
        public async Task Should_ReturnOk_WhenPaymentCategoryPayloadIsValid()
        {
            //Arrange
            string requestUri = $"/api/Categories/payment";
            var paymentCategoryDto = new PostPaymentCategoryDto
            {
                Name = "string",
                Description = "string",
                IsWants = true,
                IsSavings = false,
                IsNeeds = false
            };

            //Act
            var response = await _client.PostAsJsonAsync(requestUri, paymentCategoryDto);

            //Assert
            var returnedGuid = await response.GetReturnedGuidDtoAsync();
            returnedGuid.Should().NotBeNull();
            returnedGuid?.Id.Should().NotBeEmpty();
        }

        [Fact]
        public async Task Should_ReturnUnprocessableEntity_WhenIncomeCategoryPayloadIsInvalid()
        {
            //Arrange
            string requestUri = $"/api/Categories/income";
            string paymentCategoryDto = "{\"name\":\"string\"}";

            //Act
            var response = await _client.PostAsJsonAsync(requestUri, paymentCategoryDto);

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
        public async Task Should_ReturnOk_WhenIncomeCategoryPayloadIsValid()
        {
            //Arrange
            string requestUri = $"/api/Categories/income";
            var paymentCategoryDto = new PostIncomeCategoryDto
            {
                Name = "string",
                Description = "string",
            };

            //Act
            var response = await _client.PostAsJsonAsync(requestUri, paymentCategoryDto);

            //Assert
            var returnedGuid = await response.GetReturnedGuidDtoAsync();
            returnedGuid.Should().NotBeNull();
            returnedGuid?.Id.Should().NotBeEmpty();
        }
    }
}
