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

namespace BudgetTracker.Tests.FunctionalTests.Income
{
    public class GetIncomeTests : IntegrationTestBase
    {
        private readonly HttpClient _client;
        public GetIncomeTests(WebApplicationFactory<Program> factory) : base(factory)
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
            int page = 1;
            int pageSize = 10;
            string requestUri = $"/api/Budgets/{invalidGuid}/incomes?" +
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
            responseProblem?.Message.Should().Be("Invalid guid");
        }

        [Fact]
        public async Task Should_ReturnNotfound_WhenBudgetGuidInvalid()
        {
            //Arrange
            Guid febBudgetGuid = DbSeed.Budget.Feb;
            int page = 1;
            int pageSize = 10;
            string requestUri = $"/api/Budgets/{febBudgetGuid}/incomes?" +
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
        public async Task Should_ReturnIncomesDto_WhenBudgetGuidIsValid()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 10;
            string requestUri = $"/api/Budgets/{janBudgetGuid}/incomes?" +
                $"page={page}&pageSize={pageSize}";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var responseIncome = await response.GetIncomesDtoAsync();
            responseIncome.Should().NotBeNull();
            responseIncome?.Count().Should().BeGreaterThan(0);
        }


        [Fact]
        public async Task Should_ReturnBadRequest_WhenPageOrPageSizeAreWrong()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 0;
            int pageSize = -1;
            string requestUri = $"/api/Budgets/{janBudgetGuid}/incomes?" +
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
        public async Task Should_ReturnBadRequest_WhenAscOrderQueryIsNotAllowed()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 12;
            string orderBy = "surplusFirst";
            string order = "ASC";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/incomes?" +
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
            responseProblem?
                .Message.Should().Be($"Invalid query (order '{order}' not allowed in query '{orderBy}')");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenDescOrderQueryIsNotAllowed()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 12;
            string orderBy = "surplusFirst";
            string order = "DESC";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/incomes?" +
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
            responseProblem?
                .Message.Should().Be($"Invalid query (order '{order}' not allowed in query '{orderBy}')");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenOrderByQueryIsNotAllowed()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 12;
            string orderBy = "dateStart";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/incomes?" +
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
        public async Task Should_ReturnBadRequest_WhenOrderByQueryIsInvalid()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 12;
            string orderBy = "AScenido";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/incomes?" +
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
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 12;
            string orderBy = "wage";
            string order = "asci";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/incomes?" +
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
        public async Task Should_ReturnBadRequest_WhenOnlyOrderQueryIsPresent()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 12;
            string order = "asc";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/incomes?" +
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
        public async Task Should_ReturnOk_WhenDateUpdatedOrderByQuery()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 12;
            string orderBy = "dateUpdated";
            string order = "asc";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/incomes?" +
                $"orderBy={orderBy}&order={order}&page={page}&pageSize={pageSize}";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var budgetsResponse = await response.GetIncomesDtoAsync();
            budgetsResponse.Should().NotBeNull();
            budgetsResponse?.ElementAt(0).Name.Should().Be("Nadwyżka");
            budgetsResponse?.ElementAt(1).Name.Should().Be("Oszczednosci");
            budgetsResponse?.ElementAt(2).Name.Should().Be("Wypłata");
        }

        [Fact]
        public async Task Should_ReturnOk_WhenWageOrderByQuery()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 12;
            string orderBy = "wage";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/incomes?" +
                $"orderBy={orderBy}&page={page}&pageSize={pageSize}";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var budgetsResponse = await response.GetIncomesDtoAsync();
            budgetsResponse.Should().NotBeNull();
            budgetsResponse?.Count().Should().BeGreaterThan(2);
            budgetsResponse?.ElementAt(0).Wage.Should().Be(2355);
            budgetsResponse?.ElementAt(1).Wage.Should().Be(2055);
            budgetsResponse?.ElementAt(2).Wage.Should().BeLessThan(1000);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenSurplusFirstOrderByQuery()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 12;
            string orderBy = "surplusFirst";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/incomes?" +
                $"orderBy={orderBy}&page={page}&pageSize={pageSize}";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var budgetsResponse = await response.GetIncomesDtoAsync();
            budgetsResponse.Should().NotBeNull();
            budgetsResponse?.Count().Should().BeGreaterThan(1);
            budgetsResponse?.ElementAt(0).Name.Should().Be("Nadwyżka");
        }

        [Fact]
        public async Task Should_ReturnOk_WhenDateUpdatedOrderByQueryDefault()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 12;
            string orderBy = "dateUpdated";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/incomes?" +
                $"orderBy={orderBy}&page={page}&pageSize={pageSize}";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var budgetsResponse = await response.GetIncomesDtoAsync();
            budgetsResponse.Should().NotBeNull();
            budgetsResponse?.Count().Should().Be(3);
            budgetsResponse?.ElementAt(0).Name.Should().Be("Wypłata");
            budgetsResponse?.ElementAt(1).Name.Should().Be("Oszczednosci");
            budgetsResponse?.ElementAt(2).Name.Should().Be("Nadwyżka");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenDateQueryIsInvalid()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string fromDate = "11/01/2024"; //MM.dd.yyyy
            string toDate = "01/01/2024"; //MM.dd.yyyy
            string requestUri = $"/api/Budgets/{janBudgetGuid}/incomes?" +
                $"fromDate={fromDate}&toDate={toDate}";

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
        public async Task Should_ReturnOk_WhenDateIsRangeQueryIsValid()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string fromDate = "29/12/2023"; //dd.MM.yyyy
            string toDate = "10/01/2024"; //dd.MM.yyyy
            string requestUri = $"/api/Budgets/{janBudgetGuid}/incomes?" +
                $"fromDate={fromDate}&toDate={toDate}";

            //Act
            var response = await _client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var incomeResponse = await response.GetIncomesDtoAsync();
            incomeResponse.Should().NotBeNull();
            incomeResponse?.Count().Should().BeGreaterThan(0);
        }
    }
}
