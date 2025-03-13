using BudgetTracker.Tests.FunctionalTests.Abstractions.GetFunctional;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Extensions;
using BudgetTracker.Tests.Utils.Seed;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using System.Net;

namespace BudgetTracker.Tests.FunctionalTests.Income
{
    public class GetIncomeTests : BaseFunctionalGetTest
    {
        public GetIncomeTests(FunctionalGetTestWebAppFactory factory) :
            base(factory)
        {
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenBudgetGuidIsInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string invalidGuid = "AAAAAAAaaaaa11111";
            int page = 1;
            int pageSize = 10;
            string requestUri = $"{host}/api/Budgets/{invalidGuid}/incomes?page={page}&pageSize={pageSize}";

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
        public async Task Should_ReturnNotfound_WhenBudgetGuidInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string febBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.FEB)
                .ToString();
            int page = 1;
            int pageSize = 10;
            string requestUri = $"{host}/api/Budgets/{febBudgetGuid}/incomes?page={page}&pageSize={pageSize}";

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
        public async Task Should_ReturnIncomesDto_WhenBudgetGuidIsValid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            int page = 1;
            int pageSize = 10;
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/incomes?page={page}&pageSize={pageSize}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            int page = 0;
            int pageSize = -1;
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/incomes?page={page}&pageSize={pageSize}";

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
        public async Task Should_ReturnBadRequest_WhenAscOrderQueryIsNotAllowed()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            int page = 1;
            int pageSize = 12;
            string orderBy = "surplusFirst";
            string order = "ASC";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/incomes" +
                $"?page={page}&pageSize={pageSize}&orderBy={orderBy}&order={order}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            int page = 1;
            int pageSize = 12;
            string orderBy = "surplusFirst";
            string order = "DESC";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/incomes" +
                $"?page={page}&pageSize={pageSize}&orderBy={orderBy}&order={order}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            int page = 1;
            int pageSize = 12;
            string orderBy = "dateStart";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/incomes" +
                $"?page={page}&pageSize={pageSize}&orderBy={orderBy}";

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
        public async Task Should_ReturnBadRequest_WhenOrderByQueryIsInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            int page = 1;
            int pageSize = 12;
            string orderBy = "AScenido";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/incomes" +
                $"?page={page}&pageSize={pageSize}&orderBy={orderBy}";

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
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            int page = 1;
            int pageSize = 12;
            string orderBy = "wage";
            string order = "asci";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/incomes" +
                $"?page={page}&pageSize={pageSize}&orderBy={orderBy}&order={order}";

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
        public async Task Should_ReturnBadRequest_WhenOnlyOrderQueryIsPresent()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            int page = 1;
            int pageSize = 12;
            string order = "asc";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/incomes" +
                $"?page={page}&pageSize={pageSize}&order={order}";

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
        public async Task Should_ReturnOk_WhenDateUpdatedOrderByQuery()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            int page = 1;
            int pageSize = 12;
            string orderBy = "dateUpdated";
            string order = "asc";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/incomes?" +
                $"orderBy={orderBy}&order={order}&page={page}&pageSize={pageSize}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var budgetsResponse = await response.GetIncomesDtoAsync();
            budgetsResponse.Should().NotBeNull();
            budgetsResponse?.ElementAt(0).Name.Should().Be("Nadwyżka");
            budgetsResponse?.ElementAt(1).Name.Should().Be("Wypłata");
            budgetsResponse?.ElementAt(2).Name.Should().Be("Oszczednosci");
        }

        [Fact]
        public async Task Should_ReturnOk_WhenWageOrderByQuery()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            int page = 1;
            int pageSize = 12;
            string orderBy = "wage";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/incomes?" +
                $"orderBy={orderBy}&page={page}&pageSize={pageSize}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            int page = 1;
            int pageSize = 12;
            string orderBy = "surplusFirst";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/incomes?" +
                $"orderBy={orderBy}&page={page}&pageSize={pageSize}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            int page = 1;
            int pageSize = 12;
            string orderBy = "dateUpdated";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/incomes?" +
                $"orderBy={orderBy}&page={page}&pageSize={pageSize}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var budgetsResponse = await response.GetIncomesDtoAsync();
            budgetsResponse.Should().NotBeNull();
            budgetsResponse?.Count().Should().BeGreaterThan(1);
            budgetsResponse?.ElementAt(0).Name.Should().Be("Oszczednosci");
            budgetsResponse?.ElementAt(1).Name.Should().Be("Wypłata");
            budgetsResponse?.ElementAt(2).Name.Should().Be("Nadwyżka");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenDateQueryIsInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string fromDate = "11/01/2024"; //MM.dd.yyyy
            string toDate = "01/01/2024"; //MM.dd.yyyy
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/incomes?" +
                $"fromDate={fromDate}&toDate={toDate}";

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
        public async Task Should_ReturnOk_WhenDateIsRangeQueryIsValid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string fromDate = "29/12/2023"; //dd.MM.yyyy
            string toDate = "10/01/2024"; //dd.MM.yyyy
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/incomes?" +
                $"fromDate={fromDate}&toDate={toDate}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var incomeResponse = await response.GetIncomesDtoAsync();
            incomeResponse.Should().NotBeNull();
            incomeResponse?.Count().Should().BeGreaterThan(0);
        }
    }
}
