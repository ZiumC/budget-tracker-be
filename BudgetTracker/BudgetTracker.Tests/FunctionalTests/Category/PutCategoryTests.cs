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
    public class PutCategoryTests : IntegrationTestBase
    {
        protected readonly HttpClient _client;
        public PutCategoryTests(WebApplicationFactory<Program> factory) : base(factory)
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
        public async Task Should_ReturnNoContent_WhenPutPaymentCategoryIsValid()
        {
            //Arrange
            Guid categoryGuid = DbSeed.PaymentCategory.Savings;
            string requestUri = $"/api/Categories/payment/{categoryGuid}";
            var putPaymentCategoryDto = new PutPaymentCategoryDto
            {
                Name = "string",
                Description = "string",
                IsWants = true,
                IsNeeds = false,
                IsSavings = false
            };

            //Act
            var response = await _client.PutAsJsonAsync(requestUri, putPaymentCategoryDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenCategoryGuidNotExist()
        {
            //Arrange
            Guid categoryGuid = Guid.NewGuid();
            string requestUri = $"/api/Categories/payment/{categoryGuid}";
            var putPaymentCategoryDto = new PutPaymentCategoryDto
            {
                Name = "string",
                Description = "string",
                IsWants = true,
                IsNeeds = false,
                IsSavings = false
            };

            //Act
            var response = await _client.PutAsJsonAsync(requestUri, putPaymentCategoryDto);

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
        public async Task Should_ReturnUnprocessableEntity_WhenThereAreThreeTrueFlags()
        {
            //Arrange
            Guid categoryGuid = DbSeed.PaymentCategory.Savings;
            string requestUri = $"/api/Categories/payment/{categoryGuid}";
            var putPaymentCategoryDto = new PutPaymentCategoryDto
            {
                Name = "string",
                Description = "string",
                IsWants = true,
                IsNeeds = true,
                IsSavings = true
            };

            //Act
            var response = await _client.PutAsJsonAsync(requestUri, putPaymentCategoryDto);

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
        public async Task Should_ReturnUnprocessableEntity_WhenThereAreTwoTrueFlags()
        {
            //Arrange
            Guid categoryGuid = DbSeed.PaymentCategory.Savings;
            string requestUri = $"/api/Categories/payment/{categoryGuid}";
            var putPaymentCategoryDto = new PutPaymentCategoryDto
            {
                Name = "string",
                Description = "string",
                IsWants = true,
                IsNeeds = true,
                IsSavings = false
            };

            //Act
            var response = await _client.PutAsJsonAsync(requestUri, putPaymentCategoryDto);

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
        public async Task Should_ReturnUnprocessableEntity_WhenThereAreThreeFalseFlags()
        {
            //Arrange
            Guid categoryGuid = DbSeed.PaymentCategory.Savings;
            string requestUri = $"/api/Categories/payment/{categoryGuid}";
            var putPaymentCategoryDto = new PutPaymentCategoryDto
            {
                Name = "string",
                Description = "string",
                IsWants = false,
                IsNeeds = false,
                IsSavings = false
            };

            //Act
            var response = await _client.PutAsJsonAsync(requestUri, putPaymentCategoryDto);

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
        public async Task Should_ReturnUnprocessableEntity_WhenPayloadIsInvalid()
        {
            //Arrange
            Guid categoryGuid = DbSeed.PaymentCategory.Savings;
            string requestUri = $"/api/Categories/payment/{categoryGuid}";
            string categoryPayload = "{\"name\":\"string\",\"description\":\"string\",\"isNeeds\":true}";

            //Act
            var response = await _client.PutAsJsonAsync(requestUri, categoryPayload);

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
        public async Task Should_ReturnNoContent_WhenPutIncomeCategoryIsValid()
        {
            //Arrange
            Guid guid = DbSeed.IncomeCategory.Savings;
            string requestUri = $"/api/Categories/income/{guid}";
            var putIncomeCategoryDto = new PutIncomeCategoryDto
            {
                Name = "string",
                Description = "string"
            };

            //Act
            var response = await _client.PutAsJsonAsync(requestUri, putIncomeCategoryDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenIncomeCategoryGuidNotExist()
        {
            //Arrange
            Guid guid = Guid.NewGuid();
            string requestUri = $"/api/Categories/income/{guid}";
            var putIncomeCategoryDto = new PutIncomeCategoryDto
            {
                Name = "string",
                Description = "string"
            };

            //Act
            var response = await _client.PutAsJsonAsync(requestUri, putIncomeCategoryDto);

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
        public async Task Should_ReturnNotFound_WhenIsPaymentCategoryInsteadOfIncome()
        {
            //Arrange
            Guid guid = DbSeed.PaymentCategory.Savings;
            string requestUri = $"/api/Categories/income/{guid}";
            var putIncomeCategoryDto = new PutIncomeCategoryDto
            {
                Name = "string",
                Description = "string"
            };

            //Act
            var response = await _client.PutAsJsonAsync(requestUri, putIncomeCategoryDto);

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
        public async Task Should_ReturnUnprocessableEntity_WhenPutIncomeCategoryIsInvalid()
        {
            //Arrange
            Guid guid = Guid.NewGuid();
            string requestUri = $"/api/Categories/income/{guid}";
            var putIncomeCategoryDto = new PutIncomeCategoryDto
            {
                Name = ""
            };

            //Act
            var response = await _client.PutAsJsonAsync(requestUri, putIncomeCategoryDto);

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
