using BudgetTracker.Configurations;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;

namespace BudgetTracker.Tests.FunctionalTests.PlannedPayment
{
    public class GetPlannedPaymentTests : IntegrationTestBase
    {
        public GetPlannedPaymentTests(WebApplicationFactory<Program> factory) : base(factory) { }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenBudgetGuidIsInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string invalidGuid = "AAAAAAAaaaaa11111";
            string requestUri = $"{host}/api/Budgets/{invalidGuid}/payments/planned";

            //Act
            var response = await Client.GetAsync(requestUri);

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
        public async Task Should_ReturnNotFound_WhenBudgetGuidIsInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            Guid randomGuid = Guid.NewGuid();
            string requestUri = $"{host}/api/Budgets/{randomGuid}/payments/planned";

            //Act
            var response = await Client.GetAsync(requestUri);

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
        public async Task Should_ReturnNotFound_WhenBudgetGuidIsValidAndPageNotExist()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            int page = 100;
            int pageSize = 1;
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments/planned?" +
                $"page={page}&pageSize={pageSize}";

            //Act
            var response = await Client.GetAsync(requestUri);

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
        public async Task Should_ReturnBadRequest_WhenPageOrPageSizeAreWrong()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            int page = -2;
            int pageSize = 0;
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments/planned?" +
                $"page={page}&pageSize={pageSize}";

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
        public async Task Should_ReturnOk_WhenBudgetGuidIsValidAndHasPayments()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments/planned";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentsResponse = await response.GetPlannedPaymentsDtoAsync();
            paymentsResponse.Should().NotBeNull();
            paymentsResponse?.Count().Should().Be(3);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenEstimatedOrderByQuery()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            string orderBy = "estimated";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments/planned?" +
                $"orderBy={orderBy}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentsResponse = await response.GetPlannedPaymentsDtoAsync();
            paymentsResponse?.ElementAt(0).Id.Should().Be(DbSeed.PlannedPayment.HealtGuid);
            paymentsResponse?.ElementAt(1).Id.Should().Be(DbSeed.PlannedPayment.VetGuid);
            paymentsResponse?.ElementAt(2).Id.Should().Be(DbSeed.PlannedPayment.MotobikeGuid);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenDateUpdatedOrderByQuery()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            string orderBy = "dateUpdated";
            string order = "ASC";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments/planned?" +
                $"orderBy={orderBy}&order={order}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentsResponse = await response.GetPlannedPaymentsDtoAsync();
            paymentsResponse?.ElementAt(0).Id.Should().Be(DbSeed.PlannedPayment.MotobikeGuid);
            paymentsResponse?.ElementAt(1).Id.Should().Be(DbSeed.PlannedPayment.HealtGuid);
            paymentsResponse?.ElementAt(2).Id.Should().Be(DbSeed.PlannedPayment.VetGuid);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenRealPriceOrderByQuery()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            string orderBy = "realPrice";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments/planned?" +
                $"orderBy={orderBy}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentsResponse = await response.GetPlannedPaymentsDtoAsync();
            paymentsResponse?.ElementAt(0).Id.Should().Be(DbSeed.PlannedPayment.VetGuid);
            paymentsResponse?.ElementAt(1).Id.Should().Be(DbSeed.PlannedPayment.MotobikeGuid);
            paymentsResponse?.ElementAt(2).Id.Should().Be(DbSeed.PlannedPayment.HealtGuid);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenPaidFirstOrderByQuery()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            string orderBy = "paidFirst";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments/planned?" +
                $"orderBy={orderBy}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentsResponse = await response.GetPlannedPaymentsDtoAsync();
            paymentsResponse?.ElementAt(0).Id.Should().Be(DbSeed.PlannedPayment.VetGuid);
            paymentsResponse?.ElementAt(1).IsPaid.Should().Be(false);
            paymentsResponse?.ElementAt(2).IsPaid.Should().Be(false);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenSurplusFirstOrderByQuery()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            string orderBy = "surplusFirst";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments/planned?" +
                $"orderBy={orderBy}";

            //Act
            var response = await Client.GetAsync(requestUri);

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
        public async Task Should_ReturnBadRequest_WhenPriceOrderByQuery()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            string orderBy = "price";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments/planned?" +
                $"orderBy={orderBy}";

            //Act
            var response = await Client.GetAsync(requestUri);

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
        public async Task Should_ReturnBadRequest_WhenWageOrderByQuery()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            string orderBy = "wage";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments/planned?" +
                $"orderBy={orderBy}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be($"Invalid query (order by '{orderBy}' is not allowed)");
        }
    }
}
