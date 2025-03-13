using BudgetTracker.Tests.FunctionalTests.Abstractions.GetFunctional;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Extensions;
using BudgetTracker.Tests.Utils.Seed;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using System.Net;

namespace BudgetTracker.Tests.FunctionalTests.PlannedPayment
{
    public class GetPlannedPaymentTests : BaseFunctionalGetTest
    {
        public GetPlannedPaymentTests(FunctionalGetTestWebAppFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenBudgetGuidIsInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string invalidGuid = "AAAAAAAaaaaa11111";
            string requestUri = $"{host}/api/Budgets/{invalidGuid}/payments/planned";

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
        public async Task Should_ReturnNotFound_WhenBudgetGuidIsInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string randomGuid = Guid.NewGuid().ToString();
            string requestUri = $"{host}/api/Budgets/{randomGuid}/payments/planned";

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
        public async Task Should_ReturnNotFound_WhenBudgetGuidIsValidAndPageNotExist()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            int page = 100;
            int pageSize = 1;
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments/planned?page={page}&pageSize={pageSize}";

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
        public async Task Should_ReturnBadRequest_WhenPageOrPageSizeAreWrong()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            int page = -2;
            int pageSize = 0;
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments/planned?page={page}&pageSize={pageSize}";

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
        public async Task Should_ReturnOk_WhenBudgetGuidIsValidAndHasPayments()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments/planned";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentsResponse = await response.GetPlannedPaymentsDtoAsync();
            paymentsResponse.Should().NotBeNull();
            paymentsResponse?.Count().Should().BeGreaterThan(0);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenEstimatedOrderByQuery()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string orderBy = "estimated";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments/planned?orderBy={orderBy}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentsResponse = await response.GetPlannedPaymentsDtoAsync();
            paymentsResponse?.ElementAt(0).Estimated.Should().Be(1451.22m);
            paymentsResponse?.ElementAt(1).Estimated.Should().Be(901.00m);
            paymentsResponse?.ElementAt(2).Estimated.Should().Be(312.00m);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenDateUpdatedOrderByQuery()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string orderBy = "dateUpdated";
            string order = "ASC";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments/planned?orderBy={orderBy}&order={order}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentsResponse = await response.GetPlannedPaymentsDtoAsync();
            paymentsResponse?.ElementAt(0).Name.Should().Be("Spółdzielnia mieszkaniowa");
            paymentsResponse?.ElementAt(1).Name.Should().Be("Luxmed");
            paymentsResponse?.ElementAt(2).Name.Should().Be("Studia");
        }

        [Fact]
        public async Task Should_ReturnOk_WhenRealPriceOrderByQuery()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string orderBy = "realPrice";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments/planned?orderBy={orderBy}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentsResponse = await response.GetPlannedPaymentsDtoAsync();
            paymentsResponse?.ElementAt(0).RealPrice.Should().Be(801.00m);
            paymentsResponse?.ElementAt(1).RealPrice.Should().Be(0.00m);
            paymentsResponse?.ElementAt(2).RealPrice.Should().Be(0.00m);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenPaidFirstOrderByQuery()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string orderBy = "paidFirst";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments/planned?orderBy={orderBy}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentsResponse = await response.GetPlannedPaymentsDtoAsync();
            paymentsResponse?.ElementAt(0).IsPaid.Should().Be(true);
            paymentsResponse?.ElementAt(1).IsPaid.Should().Be(true);
            paymentsResponse?.ElementAt(2).IsPaid.Should().Be(false);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenSurplusFirstOrderByQuery()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string orderBy = "surplusFirst";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments/planned?orderBy={orderBy}";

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
        public async Task Should_ReturnBadRequest_WhenPriceOrderByQuery()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string orderBy = "price";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments/planned?orderBy={orderBy}";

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
        public async Task Should_ReturnBadRequest_WhenWageOrderByQuery()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string orderBy = "wage";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments/planned?orderBy={orderBy}";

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
    }
}
