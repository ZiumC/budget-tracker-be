using BudgetTracker.Tests.FunctionalTests.Abstractions.GetFunctional;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Extensions;
using BudgetTracker.Tests.Utils.Seed;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using System.Net;

namespace BudgetTracker.Tests.FunctionalTests.Budget
{
    public class GetBudgetTests : BaseFunctionalGetTest
    {
        public GetBudgetTests(FunctionalGetTestWebAppFactory factory) :
            base(factory)
        {
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenBudgetGuidIsInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string invalidGuid = "AAAAAAAaaaaa11111";
            string requestUri = $"{host}/api/Budgets/{invalidGuid}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
            string host = SeedStaticValues.Host;
            string randomGuid = Guid.NewGuid().ToString();
            string requestUri = $"{host}/api/Budgets/{randomGuid}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
            string host = SeedStaticValues.Host;
            string febBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.FEB)
                .ToString();
            string requestUri = $"{host}/api/Budgets/{febBudgetGuid}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
            string host = SeedStaticValues.Host;
            int page = 0;
            int pageSize = -1;
            string requestUri = $"{host}/api/Budgets?" +
                $"page={page}&pageSize={pageSize}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
            string host = SeedStaticValues.Host;
            int page = 100;
            int pageSize = 1;
            string requestUri = $"{host}/api/Budgets?" +
                $"page={page}&pageSize={pageSize}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
            string host = SeedStaticValues.Host;
            int page = 1;
            int pageSize = 12;
            string requestUri = $"{host}/api/Budgets?" +
                $"page={page}&pageSize={pageSize}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var responseBudget = await response.GetBudgetsDtoAsync();
            response.Should().NotBeNull();
            responseBudget?.Count().Should().BeGreaterThanOrEqualTo(2);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenOrderByQueryIsInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            int page = 1;
            int pageSize = 12;
            string orderBy = "AScenido";
            string requestUri = $"{host}/api/Budgets?" +
                $"page={page}&pageSize={pageSize}&orderBy={orderBy}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
            string host = SeedStaticValues.Host;
            int page = 1;
            int pageSize = 12;
            string orderBy = "DateStart";
            string order = "AScenido";
            string requestUri = $"{host}/api/Budgets?" +
                $"page={page}&pageSize={pageSize}&orderBy={orderBy}&order={order}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
            string host = SeedStaticValues.Host;
            int page = 1;
            int pageSize = 12;
            string orderBy = "price";
            string requestUri = $"{host}/api/Budgets?" +
                $"page={page}&pageSize={pageSize}&orderBy={orderBy}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
            string host = SeedStaticValues.Host;
            int page = 1;
            int pageSize = 12;
            string order = "desc";
            string requestUri = $"{host}/api/Budgets?" +
                $"page={page}&pageSize={pageSize}&order={order}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
            string host = SeedStaticValues.Host;
            int page = 1;
            int pageSize = 12;
            string orderBy = "dateStart";
            string order = "asc";
            string requestUri = $"{host}/api/Budgets?" +
                $"page={page}&pageSize={pageSize}&orderBy={orderBy}&order={order}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var budgetsResponse = await response.GetBudgetsDtoAsync();
            budgetsResponse.Should().NotBeNull();
            budgetsResponse?.Count().Should().BeGreaterThanOrEqualTo(2);
            budgetsResponse?.ElementAt(0)
                .Id.Should().Be(SeedStaticValues.BudgetsGuid
        .GetValueOrDefault(BudgetSeed.Month.JAN));
            budgetsResponse?.ElementAt(1)
                .Id.Should().Be(SeedStaticValues.BudgetsGuid
                    .GetValueOrDefault(BudgetSeed.Month.FEB));
        }

        [Fact]
        public async Task Should_ReturnOk_WhenDateStartOrderByQueryDefault()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            int page = 1;
            int pageSize = 12;
            string orderBy = "dateStart";
            string requestUri = $"{host}/api/Budgets?" +
                $"page={page}&pageSize={pageSize}&orderBy={orderBy}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var budgetsResponse = await response.GetBudgetsDtoAsync();
            budgetsResponse.Should().NotBeNull();
            budgetsResponse?.Count().Should().BeGreaterThanOrEqualTo(2);
            budgetsResponse?.ElementAt(0)
                .Id.Should().Be(SeedStaticValues.BudgetsGuid
                    .GetValueOrDefault(BudgetSeed.Month.FEB));
            budgetsResponse?.ElementAt(1)
                .Id.Should().Be(SeedStaticValues.BudgetsGuid
                    .GetValueOrDefault(BudgetSeed.Month.JAN));
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenFromDateParseIsInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            int page = 1;
            int pageSize = 12;
            string fromDate = "null";
            string requestUri = $"{host}/api/Budgets?" +
                $"page={page}&pageSize={pageSize}&fromDate={fromDate}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
            string host = SeedStaticValues.Host;
            int page = 1;
            int pageSize = 12;
            string toDate = "2130132132";
            string requestUri = $"{host}/api/Budgets?" +
                $"page={page}&pageSize={pageSize}&toDate={toDate}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
            string host = SeedStaticValues.Host;
            string fromDate = "10.01.2024"; //dd.MM.yyyy
            string toDate = "09.01.2024"; //dd.MM.yyyy
            string requestUri = $"{host}/api/Budgets?fromDate={fromDate}&toDate={toDate}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
            string host = SeedStaticValues.Host;
            string fromDate = "10.01.2024"; //dd.MM.yyyy
            string toDate = "10.01.2024"; //dd.MM.yyyy
            string requestUri = $"{host}/api/Budgets?fromDate={fromDate}&toDate={toDate}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
            string host = SeedStaticValues.Host;
            string fromDate = "04.01.2024"; //dd.MM.yyyy
            string toDate = "10.01.2024"; //dd.MM.yyyy
            string requestUri = $"{host}/api/Budgets?fromDate={fromDate}&toDate={toDate}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
