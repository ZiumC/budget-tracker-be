using BudgetTracker.Tests.FunctionalTests.Abstractions.GetFunctional;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Extensions;
using BudgetTracker.Tests.Utils.Seed;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using System.Net;

namespace BudgetTracker.Tests.FunctionalTests.Pagination
{
    public class GetPaginationTests : BaseFunctionalGetTest
    {
        public GetPaginationTests(FunctionalGetTestWebAppFactory factory) :
            base(factory)
        {
        }

        /* TO DO LATER
        [Fact]
        public async Task Should_ReturnOk_WhenPageSizeIsValid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            int pageSize = 12;
            string requestUri = $"{host}/api/Pagination/budgets?" +
                $"pageSize={pageSize}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var pageDto = await response.GetPageDtoAsync();
            pageDto.Should().NotBeNull();
            pageDto?.Pages.Should().BeGreaterThanOrEqualTo(1);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenPageSizeIsInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            int pageSize = -2;
            string requestUri = $"{host}/api/Pagination/budgets?" +
                $"pageSize={pageSize}";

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
        */

        [Fact]
        public async Task Should_ReturnOk_WhenPaymentsParamsAreValid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            int pageSize = 1;
            string fromDate = "13/01/2024";
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN).ToString();
            string requestUri = $"{host}/api/Pagination/budget/{janBudgetGuid}/payments?" +
                $"pageSize={pageSize}&fromDate={fromDate}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var pageDto = await response.GetPageDtoAsync();
            pageDto.Should().NotBeNull();
            pageDto?.Pages.Should().BeGreaterThanOrEqualTo(1);
        }

        [Fact]
        public async Task Should_ReturnOk_PaymentsNotFound()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            int pageSize = 1;
            string fromDate = "01/02/2024";
            string toDate = "01/03/2024";
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN).ToString();
            string requestUri = $"{host}/api/Pagination/budget/{janBudgetGuid}/payments?" +
                $"pageSize={pageSize}&fromDate={fromDate}&toDate={toDate}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var pageDto = await response.GetPageDtoAsync();
            pageDto.Should().NotBeNull();
            pageDto?.Pages.Should().Be(0);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenBudgetNotFound()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            int pageSize = 1;
            string janBudgetGuid = Guid.NewGuid().ToString();
            string requestUri = $"{host}/api/Pagination/budget/{janBudgetGuid}/payments?" +
                $"pageSize={pageSize}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var pageDto = await response.GetPageDtoAsync();
            pageDto.Should().NotBeNull();
            pageDto?.Pages.Should().Be(0);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenPaymentPageSizeIsInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            int pageSize = -1;
            string fromDate = "13/01/2024";
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN).ToString();
            string requestUri = $"{host}/api/Pagination/budget/{janBudgetGuid}/payments?" +
                $"pageSize={pageSize}&fromDate={fromDate}";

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
        public async Task Should_ReturnBadRequest_WhenPaymentFromAndToDateAreInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            int pageSize = 1;
            string fromDate = "13/01/2024";
            string toDate = "13/01/2024";
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN).ToString();
            string requestUri = $"{host}/api/Pagination/budget/{janBudgetGuid}/payments?" +
                $"pageSize={pageSize}&fromDate={fromDate}&toDate={toDate}";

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
        public async Task Should_ReturnOk_WhenIncomesParamsAreValid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            int pageSize = 1;
            string fromDate = "10/01/2024";
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN).ToString();
            string requestUri = $"{host}/api/Pagination/budget/{janBudgetGuid}/incomes?" +
                $"pageSize={pageSize}&fromDate={fromDate}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var pageDto = await response.GetPageDtoAsync();
            pageDto.Should().NotBeNull();
            pageDto?.Pages.Should().BeGreaterThanOrEqualTo(2);
        }

        [Fact]
        public async Task Should_ReturnOk_IncomesNotFound()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            int pageSize = 1;
            string fromDate = "01/02/2024";
            string toDate = "01/03/2024";
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN).ToString();
            string requestUri = $"{host}/api/Pagination/budget/{janBudgetGuid}/incomes?" +
                $"pageSize={pageSize}&fromDate={fromDate}&toDate={toDate}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var pageDto = await response.GetPageDtoAsync();
            pageDto.Should().NotBeNull();
            pageDto?.Pages.Should().Be(0);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenBudgetNotExist()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            int pageSize = 1;
            string randomGuid = Guid.NewGuid().ToString();
            string requestUri = $"{host}/api/Pagination/budget/{randomGuid}/incomes?" +
                $"pageSize={pageSize}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var pageDto = await response.GetPageDtoAsync();
            pageDto.Should().NotBeNull();
            pageDto?.Pages.Should().Be(0);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenIncomesPageSizeIsInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            int pageSize = -1;
            string fromDate = "10/01/2024";
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN).ToString();
            string requestUri = $"{host}/api/Pagination/budget/{janBudgetGuid}/incomes?" +
                $"pageSize={pageSize}&fromDate={fromDate}";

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
        public async Task Should_ReturnBadRequest_WhenIncomesFromAndToDateAreInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            int pageSize = 1;
            string fromDate = "10/01/2024";
            string toDate = "10/01/2024";
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN).ToString();
            string requestUri = $"{host}/api/Pagination/budget/{janBudgetGuid}/payments?" +
                $"pageSize={pageSize}&fromDate={fromDate}&toDate={toDate}";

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
    }
}
