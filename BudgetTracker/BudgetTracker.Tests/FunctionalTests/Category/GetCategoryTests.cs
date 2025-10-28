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
    public class GetCategoryTests : IntegrationTestBase
    {
        protected readonly HttpClient _client;
        public GetCategoryTests(WebApplicationFactory<Program> factory) : base(factory)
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
        public async Task Should_ReturnOk_WhenNeedsTypeOrderByNameAsc()
        {
            //Arrange
            string categoryType = "Needs";
            string orderBy = "name";
            string order = "asc";
            string requestUri = $"/api/Categories/payment" +
                $"?type={categoryType}&orderBy={orderBy}&order={order}&page=1&pageSize=10";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var responseCategories = await response.GetPaymentCategoriesDtoAsync();
            responseCategories.Should().NotBeNull();
            responseCategories!.Count().Should().Be(3);
            responseCategories!.ElementAt(0).Id.Should().Be(DbSeed.PaymentCategory.Food);
            responseCategories!.ElementAt(0).IsNeeds.Should().BeTrue();
            responseCategories!.ElementAt(0).IsWants.Should().BeFalse();
            responseCategories!.ElementAt(0).IsSavings.Should().BeFalse();

            responseCategories!.ElementAt(1).Id.Should().Be(DbSeed.PaymentCategory.Vet);
            responseCategories!.ElementAt(1).IsNeeds.Should().BeTrue();
            responseCategories!.ElementAt(1).IsWants.Should().BeFalse();
            responseCategories!.ElementAt(1).IsSavings.Should().BeFalse();

            responseCategories!.ElementAt(2).Id.Should().Be(DbSeed.PaymentCategory.Health);
            responseCategories!.ElementAt(2).IsNeeds.Should().BeTrue();
            responseCategories!.ElementAt(2).IsWants.Should().BeFalse();
            responseCategories!.ElementAt(2).IsSavings.Should().BeFalse();
        }

        [Fact]
        public async Task Should_ReturnOk_WhenWantsCategories()
        {
            //Arrange
            string categoryType = "wants";
            string requestUri = $"/api/Categories/payment" +
                $"?type={categoryType}&page=1&pageSize=10";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var responseCategories = await response.GetPaymentCategoriesDtoAsync();
            responseCategories.Should().NotBeNull();
            responseCategories!.Count().Should().Be(1);
            responseCategories!.ElementAt(0).IsNeeds.Should().BeFalse();
            responseCategories!.ElementAt(0).IsWants.Should().BeTrue();
            responseCategories!.ElementAt(0).IsSavings.Should().BeFalse();
        }

        [Fact]
        public async Task Should_ReturnOk_WheSavingsCategories()
        {
            //Arrange
            string categoryType = "savings";
            string requestUri = $"/api/Categories/payment" +
                $"?type={categoryType}&page=1&pageSize=10";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var responseCategories = await response.GetPaymentCategoriesDtoAsync();
            responseCategories.Should().NotBeNull();
            responseCategories!.Count().Should().Be(1);
            responseCategories!.ElementAt(0).IsNeeds.Should().BeFalse();
            responseCategories!.ElementAt(0).IsWants.Should().BeFalse();
            responseCategories!.ElementAt(0).IsSavings.Should().BeTrue();
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenCategoryIsInvalid()
        {
            //Arrange
            string categoryType = "aaaaaaaa";
            string requestUri = $"/api/Categories/payment" +
                $"?type={categoryType}&page=1&pageSize=10";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be($"Invalid query (type '{categoryType}' is not allowed)");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenOrderIsRandomValue()
        {
            //Arrange
            string categoryType = "Needs";
            string orderBy = "name";
            string order = "ASDASDASD";
            string requestUri = $"/api/Categories/payment" +
                $"?type={categoryType}&orderBy={orderBy}&order={order}&page=1&pageSize=10";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be($"Invalid query (order)");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenOrderByIsInvalid()
        {
            //Arrange
            string categoryType = "Needs";
            string orderBy = "paidFirst";
            string requestUri = $"/api/Categories/payment" +
                $"?type={categoryType}&orderBy={orderBy}&page=1&pageSize=10";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be($"Invalid query (order by '{orderBy}' is not allowed)");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenOrderIsInvalid()
        {
            //Arrange
            string categoryType = "Needs";
            string orderBy = "adsdsadsadsa";
            string requestUri = $"/api/Categories/payment" +
                $"?type={categoryType}&orderBy={orderBy}&page=1&pageSize=10";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be($"Invalid query (order by)");
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenPageIsOutOfRange()
        {
            //Arrange
            string categoryType = "Needs";
            int page = 100;
            int pageSize = 10;
            string requestUri = $"/api/Categories/payment" +
                $"?type={categoryType}&page={page}&pageSize={pageSize}";

            //Act
            var response = await _client.GetAsync(requestUri);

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
        public async Task Should_ReturnBadRequest_WhenOrderByIsMissing()
        {
            //Arrange
            string categoryType = "Needs";
            string order = "asc";
            string requestUri = $"/api/Categories/payment" +
                $"?type={categoryType}&order={order}&page=1&pageSize=10";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Invalid query (missing order by)");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenPaginationQueryIsInvalid()
        {
            //Arrange
            string categoryType = "Needs";
            int page = 0;
            int pageSize = -0;
            string requestUri = $"/api/Categories/payment" +
                $"?type={categoryType}&page={page}&pageSize={pageSize}";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Invalid query (pagination)");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenIncomeOrderByIsInvalid()
        {
            //Arrange
            string orderBy = "aaaaaaaa";
            string requestUri = $"/api/Categories/income" +
                $"?page=1&pageSize=10&orderBy={orderBy}";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be($"Invalid query (order by)");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenIncomeOrderIsInvalid()
        {
            //Arrange
            string order = "aaaaaaaa";
            string requestUri = $"/api/Categories/income" +
                $"?page=1&pageSize=10&order={order}&orderBy=name";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be($"Invalid query (order)");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenIncomeOrderIsPresent()
        {
            //Arrange
            string order = "asc";
            string requestUri = $"/api/Categories/income" +
                $"?page=1&pageSize=10&order={order}";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be($"Invalid query (missing order by)");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenIncomeOrderByIsNotAllowed()
        {
            //Arrange
            string orderBy = "surplusFirst";
            string requestUri = $"/api/Categories/income" +
                $"?page=1&pageSize=10&orderBy={orderBy}";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be($"Invalid query (order by '{orderBy}' is not allowed)");
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenIncomeCategoryPageIsOutOfRange()
        {
            //Arrange
            int page = 100;
            int pageSize = 1;
            string requestUri = $"/api/Categories/income" +
                $"?page={page}&pageSize={pageSize}";

            //Act
            var response = await _client.GetAsync(requestUri);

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
        public async Task Should_ReturnOk_WhenIncomeCategories()
        {
            //Arrange
            string requestUri = $"/api/Categories/income" +
                $"?page=1&pageSize=10";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var responseCategories = await response.GetIncomeCategoriesDtoAsync();
            responseCategories.Should().NotBeNull();
            responseCategories!.Count().Should().Be(1);
        }
    }
}
