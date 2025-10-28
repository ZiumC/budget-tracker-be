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
    public class GetBudgetTests : IntegrationTestBase
    {
        private readonly HttpClient _client;

        public GetBudgetTests(WebApplicationFactory<Program> factory) : base(factory)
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
        public async Task Should_ReturnBadRequest_WhenBudgetGuidIsInvalid()
        {
            //Arrange
            string invalidGuid = "AAAAAAAaaaaa11111";
            string requestUri = $"/api/Budgets/{invalidGuid}";

            //Act
            var response = await _client.GetAsync(requestUri);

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
        public async Task Should_ReturnNotfound_WhenBudgetGuidIsValid()
        {
            //Arrange
            Guid randomGuid = Guid.NewGuid();
            string requestUri = $"/api/Budgets/{randomGuid}";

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
        public async Task Should_ReturnOk_WhenBudgetGuidIsValid()
        {
            //Arrange
            Guid febBudgetGuid = DbSeed.Budget.Feb;
            string requestUri = $"/api/Budgets/{febBudgetGuid}";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var responseBudget = await response.GetBudgetDtoAsync();
            responseBudget.Should().NotBeNull();
            responseBudget?.Id.Should().NotBeEmpty();
            responseBudget?.Name.Should().NotBeNullOrEmpty();
            responseBudget?.DateStart.Should().NotBe(null);
            responseBudget?.DateEnd.Should().NotBe(null);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenPaginateQueryIsInvalid()
        {
            //Arrange
            int page = 0;
            int pageSize = -1;
            string requestUri = $"/api/Budgets?" +
                $"page={page}&pageSize={pageSize}";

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
        public async Task Should_ReturnNotfound_WhenPaginateQueryIsValid()
        {
            //Arrange
            int page = 100;
            int pageSize = 1;
            string requestUri = $"/api/Budgets?" +
                $"page={page}&pageSize={pageSize}";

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
        public async Task Should_ReturnOk_WhenPaginateQueryIsValid()
        {
            //Arrange
            int page = 1;
            int pageSize = 12;
            string requestUri = $"/api/Budgets?" +
                $"page={page}&pageSize={pageSize}";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var responseBudget = await response.GetBudgetsDtoAsync();
            response.Should().NotBeNull();
            responseBudget?.Count().Should().Be(3);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenOrderByQueryIsInvalid()
        {
            //Arrange
            int page = 1;
            int pageSize = 12;
            string orderBy = "AScenido";
            string requestUri = $"/api/Budgets?" +
                $"page={page}&pageSize={pageSize}&orderBy={orderBy}";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Invalid query (order by)");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenOrderQueryIsInvalid()
        {
            //Arrange
            int page = 1;
            int pageSize = 12;
            string orderBy = "DateStart";
            string order = "AScenido";
            string requestUri = $"/api/Budgets?" +
                $"page={page}&pageSize={pageSize}&orderBy={orderBy}&order={order}";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Invalid query (order)");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenOrderByQueryIsNotAllowed()
        {
            //Arrange
            int page = 1;
            int pageSize = 12;
            string orderBy = "price";
            string requestUri = $"/api/Budgets?" +
                $"page={page}&pageSize={pageSize}&orderBy={orderBy}";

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
        public async Task Should_ReturnBadRequest_WhenOnlyOrderQueryIsPresent()
        {
            //Arrange
            int page = 1;
            int pageSize = 12;
            string order = "desc";
            string requestUri = $"/api/Budgets?" +
                $"page={page}&pageSize={pageSize}&order={order}";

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
        public async Task Should_ReturnOk_WhenDateStartOrderByQuery()
        {
            //Arrange
            int page = 1;
            int pageSize = 12;
            string orderBy = "dateStart";
            string order = "asc";
            string requestUri = $"/api/Budgets?" +
                $"page={page}&pageSize={pageSize}&orderBy={orderBy}&order={order}";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var budgetsResponse = await response.GetBudgetsDtoAsync();
            budgetsResponse.Should().NotBeNull();
            budgetsResponse?.Count().Should().BeGreaterThanOrEqualTo(3);
            budgetsResponse?.ElementAt(0)
                .Id.Should().Be(DbSeed.Budget.Jan);
            budgetsResponse?.ElementAt(1)
                .Id.Should().Be(DbSeed.Budget.Feb);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenDateStartOrderByQueryDefault()
        {

            //Arrange
            int page = 1;
            int pageSize = 12;
            string orderBy = "dateStart";
            string requestUri = $"/api/Budgets?" +
                $"page={page}&pageSize={pageSize}&orderBy={orderBy}";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var budgetsResponse = await response.GetBudgetsDtoAsync();
            budgetsResponse.Should().NotBeNull();
            budgetsResponse?.Count().Should().BeGreaterThanOrEqualTo(3);
            budgetsResponse?.ElementAt(0)
                .Id.Should().Be(DbSeed.Budget.Mar);
            budgetsResponse?.ElementAt(1)
                .Id.Should().Be(DbSeed.Budget.Feb);
            budgetsResponse?.ElementAt(2)
                .Id.Should().Be(DbSeed.Budget.Jan);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenFromDateParseIsInvalid()
        {
            //Arrange
            int page = 1;
            int pageSize = 12;
            string fromDate = "null";
            string requestUri = $"/api/Budgets?" +
                $"page={page}&pageSize={pageSize}&fromDate={fromDate}";

            //Act
            var response = await _client.GetAsync(requestUri);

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
        public async Task Should_ReturnBadRequest_WhenToDateParseIsInvalid()
        {
            //Arrange
            int page = 1;
            int pageSize = 12;
            string toDate = "2130132132";
            string requestUri = $"/api/Budgets?" +
                $"page={page}&pageSize={pageSize}&toDate={toDate}";

            //Act
            var response = await _client.GetAsync(requestUri);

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
        public async Task Should_ReturnBadRequest_WhenToDateIsOlderThanFromDate()
        {
            //Arrange
            string fromDate = "10.01.2024"; //dd.MM.yyyy
            string toDate = "09.01.2024"; //dd.MM.yyyy
            string requestUri = $"/api/Budgets?fromDate={fromDate}&toDate={toDate}";

            //Act
            var response = await _client.GetAsync(requestUri);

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
        public async Task Should_ReturnBadRequest_WhenToDateEqualsToFromDate()
        {
            //Arrange
            string fromDate = "10.01.2024"; //dd.MM.yyyy
            string toDate = "10.01.2024"; //dd.MM.yyyy
            string requestUri = $"/api/Budgets?fromDate={fromDate}&toDate={toDate}";

            //Act
            var response = await _client.GetAsync(requestUri);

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
        public async Task Should_ReturnNotFound_WhenDateRangeQueryIsValid()
        {
            //Arrange
            string fromDate = "04.01.2024"; //dd.MM.yyyy
            string toDate = "10.01.2024"; //dd.MM.yyyy
            string requestUri = $"/api/Budgets?fromDate={fromDate}&toDate={toDate}";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        }
    }
}
