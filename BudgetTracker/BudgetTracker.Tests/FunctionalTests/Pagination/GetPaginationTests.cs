using BudgetTracker.Configurations;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;

namespace BudgetTracker.Tests.FunctionalTests.Pagination
{
    public class GetPaginationTests : IntegrationTestBase
    {
        protected readonly HttpClient Client;
        public GetPaginationTests(WebApplicationFactory<Program> factory) : base(factory)
        {
            Client = factory.CreateClient();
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
            int pageSize = 1;
            string fromDate = "13/01/2024";
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string requestUri = $"/api/Pagination/budget/{janBudgetGuid}/payments?" +
                $"pageSize={pageSize}&fromDate={fromDate}";

            //Act
            var response = await Client.GetAsync(requestUri);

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
            int pageSize = 1;
            string fromDate = "01/02/2024";
            string toDate = "01/03/2024";
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string requestUri = $"/api/Pagination/budget/{janBudgetGuid}/payments?" +
                $"pageSize={pageSize}&fromDate={fromDate}&toDate={toDate}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var pageDto = await response.GetPageDtoAsync();
            pageDto.Should().NotBeNull();
            pageDto?.Pages.Should().Be(0);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenPaymentsNotFoundInBudget()
        {
            //Arrange
            int pageSize = 1;
            Guid febBudgetGuid = DbSeed.Budget.Feb;
            string requestUri = $"/api/Pagination/budget/{febBudgetGuid}/payments?" +
                $"pageSize={pageSize}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var pageDto = await response.GetPageDtoAsync();
            pageDto.Should().NotBeNull();
            pageDto?.Pages.Should().Be(0);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenIncomesNotFoundInBudget()
        {
            //Arrange
            int pageSize = 1;
            Guid febBudgetGuid = DbSeed.Budget.Feb;
            string requestUri = $"/api/Pagination/budget/{febBudgetGuid}/incomes?" +
                $"pageSize={pageSize}";

            //Act
            var response = await Client.GetAsync(requestUri);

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
            int pageSize = -1;
            string fromDate = "13/01/2024";
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string requestUri = $"/api/Pagination/budget/{janBudgetGuid}/payments?" +
                $"pageSize={pageSize}&fromDate={fromDate}";

            //Act
            var response = await Client.GetAsync(requestUri);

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
            int pageSize = 1;
            string fromDate = "13/01/2024";
            string toDate = "13/01/2024";
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string requestUri = $"/api/Pagination/budget/{janBudgetGuid}/payments?" +
                $"pageSize={pageSize}&fromDate={fromDate}&toDate={toDate}";

            //Act
            var response = await Client.GetAsync(requestUri);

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
            int pageSize = 1;
            string fromDate = "10/01/2024";
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string requestUri = $"/api/Pagination/budget/{janBudgetGuid}/incomes?" +
                $"pageSize={pageSize}&fromDate={fromDate}";

            //Act
            var response = await Client.GetAsync(requestUri);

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
            int pageSize = 1;
            string fromDate = "01/02/2024";
            string toDate = "01/03/2024";
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string requestUri = $"/api/Pagination/budget/{janBudgetGuid}/incomes?" +
                $"pageSize={pageSize}&fromDate={fromDate}&toDate={toDate}";

            //Act
            var response = await Client.GetAsync(requestUri);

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
            int pageSize = 1;
            Guid randomGuid = Guid.NewGuid();
            string requestUri = $"/api/Pagination/budget/{randomGuid}/incomes?" +
                $"pageSize={pageSize}";

            //Act
            var response = await Client.GetAsync(requestUri);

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
            int pageSize = -1;
            string fromDate = "10/01/2024";
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string requestUri = $"/api/Pagination/budget/{janBudgetGuid}/incomes?" +
                $"pageSize={pageSize}&fromDate={fromDate}";

            //Act
            var response = await Client.GetAsync(requestUri);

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
            int pageSize = 1;
            string fromDate = "10/01/2024";
            string toDate = "10/01/2024";
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string requestUri = $"/api/Pagination/budget/{janBudgetGuid}/payments?" +
                $"pageSize={pageSize}&fromDate={fromDate}&toDate={toDate}";

            //Act
            var response = await Client.GetAsync(requestUri);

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
        public async Task Should_ReturnBadRequest_WhenPlannedPaymentPageSizeIsInvalid()
        {
            //Arrange
            int pageSize = -1;
            string fromDate = "13/01/2024";
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string requestUri = $"/api/Pagination/budget/{janBudgetGuid}/payments/planned?" +
                $"pageSize={pageSize}&fromDate={fromDate}";

            //Act
            var response = await Client.GetAsync(requestUri);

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
        public async Task Should_ReturnBadRequest_WhenPlannedPaymentsFromAndToDateAreInvalid()
        {
            //Arrange
            int pageSize = 1;
            string fromDate = "13/01/2024";
            string toDate = "13/01/2024";
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string requestUri = $"/api/Pagination/budget/{janBudgetGuid}/payments/planned?" +
                $"pageSize={pageSize}&fromDate={fromDate}&toDate={toDate}";

            //Act
            var response = await Client.GetAsync(requestUri);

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
        public async Task Should_ReturnOk_WhenPlannedPaymentsParamsAreValid()
        {
            //Arrange
            int pageSize = 1;
            string fromDate = "10/01/2024";
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string requestUri = $"/api/Pagination/budget/{janBudgetGuid}/payments/planned?" +
                $"pageSize={pageSize}&fromDate={fromDate}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var pageDto = await response.GetPageDtoAsync();
            pageDto.Should().NotBeNull();
            pageDto?.Pages.Should().BeGreaterThanOrEqualTo(2);
        }

        [Fact]
        public async Task Should_ReturnOk_PlannedPaymentsNotFound()
        {
            //Arrange
            int pageSize = 1;
            string fromDate = "01/02/2024";
            string toDate = "01/03/2024";
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string requestUri = $"/api/Pagination/budget/{janBudgetGuid}/payments/planned?" +
                $"pageSize={pageSize}&fromDate={fromDate}&toDate={toDate}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var pageDto = await response.GetPageDtoAsync();
            pageDto.Should().NotBeNull();
            pageDto?.Pages.Should().Be(0);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenPlannedPaymentsNotFoundInBudget()
        {
            //Arrange
            int pageSize = 1;
            Guid febBudgetGuid = DbSeed.Budget.Feb;
            string requestUri = $"/api/Pagination/budget/{febBudgetGuid}/payments/planned?" +
                $"pageSize={pageSize}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var pageDto = await response.GetPageDtoAsync();
            pageDto.Should().NotBeNull();
            pageDto?.Pages.Should().Be(0);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenIsNeedsCategory()
        {
            //Arrange
            int pageSize = 1;
            string type = "needs";
            string requestUri = $"/api/Pagination/categories/payment" +
                $"?type={type}&pageSize={pageSize}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var pageDto = await response.GetPageDtoAsync();
            pageDto.Should().NotBeNull();
            pageDto?.Pages.Should().Be(3);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenIsWantsCategory()
        {
            //Arrange
            int pageSize = 1;
            string type = "wants";
            string requestUri = $"/api/Pagination/categories/payment" +
                $"?type={type}&pageSize={pageSize}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var pageDto = await response.GetPageDtoAsync();
            pageDto.Should().NotBeNull();
            pageDto?.Pages.Should().Be(1);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenIsSavingsCategory()
        {
            //Arrange
            int pageSize = 10;
            string type = "savings";
            string requestUri = $"/api/Pagination/categories/payment" +
                $"?type={type}&pageSize={pageSize}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var pageDto = await response.GetPageDtoAsync();
            pageDto.Should().NotBeNull();
            pageDto?.Pages.Should().Be(1);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenIsInvalidType()
        {
            //Arrange
            int pageSize = 1;
            string type = "aaaaa";
            string requestUri = $"/api/Pagination/categories/payment" +
                $"?type={type}&pageSize={pageSize}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be($"Invalid query (type '{type}' is not allowed)");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenIncomeCategoryPageSizeIsInvalid()
        {
            //Arrange
            int pageSize = -1;
            string requestUri = $"/api/Pagination/categories/income" +
                $"?pageSize={pageSize}";

            //Act
            var response = await Client.GetAsync(requestUri);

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
        public async Task Should_ReturnOk_WhenIncomeCategoriesAreOnOnePage()
        {
            //Arrange
            int pageSize = 2;
            string requestUri = $"/api/Pagination/categories/income" +
                $"?pageSize={pageSize}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var pageDto = await response.GetPageDtoAsync();
            pageDto.Should().NotBeNull();
            pageDto?.Pages.Should().Be(1);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenIncomeCategoriesAreOnTwoPages()
        {
            //Arrange
            int pageSize = 1;
            string requestUri = $"/api/Pagination/categories/income" +
                $"?pageSize={pageSize}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var pageDto = await response.GetPageDtoAsync();
            pageDto.Should().NotBeNull();
            pageDto?.Pages.Should().Be(2);
        }
    }
}
