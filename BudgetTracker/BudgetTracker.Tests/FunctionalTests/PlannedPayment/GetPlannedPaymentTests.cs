using BudgetTracker.Configurations;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;

namespace BudgetTracker.Tests.FunctionalTests.PlannedPayment
{
    public class GetPlannedPaymentTests : IntegrationTestBase
    {
        protected readonly HttpClient Client;
        public GetPlannedPaymentTests(WebApplicationFactory<Program> factory) : base(factory)
        {
            Client = factory.CreateClient();
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenBudgetGuidIsInvalid()
        {
            //Arrange
            string invalidGuid = "AAAAAAAaaaaa11111";
            string requestUri = $"/api/Budgets/{invalidGuid}/payments/planned";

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
        public async Task Should_ReturnNotFound_WhenPlannedPaymentNotExist()
        {
            //Arrange
            Guid randomGuid = Guid.NewGuid();
            string requestUri = $"/api/Budgets/{randomGuid}/payments/planned";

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
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 100;
            int pageSize = 1;
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments/planned?" +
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
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = -2;
            int pageSize = 0;
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments/planned?" +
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
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments/planned";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentsResponse = await response.GetPlannedPaymentsDtoAsync();
            paymentsResponse.Should().NotBeNull();
            paymentsResponse?.Count().Should().Be(4);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenEstimatedOrderByQuery()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string orderBy = "estimated";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments/planned?" +
                $"orderBy={orderBy}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentsResponse = await response.GetPlannedPaymentsDtoAsync();
            paymentsResponse?.ElementAt(0).Id.Should().Be(DbSeed.PlannedPayment.Health);
            paymentsResponse?.ElementAt(1).Id.Should().Be(DbSeed.PlannedPayment.Vet);
            paymentsResponse?.ElementAt(2).Id.Should().Be(DbSeed.PlannedPayment.Motobike);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenDateUpdatedOrderByQuery()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string orderBy = "dateUpdated";
            string order = "ASC";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments/planned?" +
                $"orderBy={orderBy}&order={order}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentsResponse = await response.GetPlannedPaymentsDtoAsync();
            paymentsResponse?.ElementAt(0).Id.Should().Be(DbSeed.PlannedPayment.Motobike);
            paymentsResponse?.ElementAt(1).Id.Should().Be(DbSeed.PlannedPayment.Health);
            paymentsResponse?.ElementAt(2).Id.Should().Be(DbSeed.PlannedPayment.Vet);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenRealPriceOrderByQuery()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string orderBy = "realPrice";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments/planned?" +
                $"orderBy={orderBy}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentsResponse = await response.GetPlannedPaymentsDtoAsync();
            paymentsResponse?.ElementAt(0).Id.Should().Be(DbSeed.PlannedPayment.Vet);
            paymentsResponse?.ElementAt(1).Id.Should().Be(DbSeed.PlannedPayment.Motobike);
            paymentsResponse?.ElementAt(2).Id.Should().Be(DbSeed.PlannedPayment.Health);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenPaidFirstOrderByQuery()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string orderBy = "paidFirst";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments/planned?" +
                $"orderBy={orderBy}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentsResponse = await response.GetPlannedPaymentsDtoAsync();
            paymentsResponse?.ElementAt(0).Id.Should().Be(DbSeed.PlannedPayment.Vet);
            paymentsResponse?.ElementAt(1).Id.Should().Be(DbSeed.PlannedPayment.Electronic);
            paymentsResponse?.ElementAt(2).IsPaid.Should().Be(false);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenSurplusFirstOrderByQuery()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string orderBy = "surplusFirst";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments/planned?" +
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
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string orderBy = "price";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments/planned?" +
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
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string orderBy = "wage";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments/planned?" +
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
        public async Task Should_ReturnOk_WhenPlannedPaymentAssignmentExist()
        {
            //Arrange
            Guid paymentGuid = DbSeed.PlannedPayment.Vet;
            string requestUri = $"/api/Payments/{paymentGuid}/planned/assignment";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentResponse = await response.GetPaymentAssignment();
            paymentResponse.Should().NotBeNull();
            paymentResponse!.Id.Should().Be(DbSeed.PaymentCategoryAssignment.Vet);
            paymentResponse!.Category.Id.Should().Be(DbSeed.PaymentCategory.Vet);
            paymentResponse!.Category.IsNeeds.Should().BeTrue();
            paymentResponse!.Category.IsWants.Should().BeFalse();
            paymentResponse!.Category.IsSavings.Should().BeFalse();
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenPlannedPaymentAssignmentNotExist()
        {
            //Arrange
            Guid paymentGuid = DbSeed.PlannedPayment.Electronic;
            string requestUri = $"/api/Payments/{paymentGuid}/planned/assignment";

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
        public async Task Should_ReturnNotFound_WhenIsPayment()
        {
            //Arrange
            Guid plannedPaymentGuid = DbSeed.Payment.DogsFood;
            string requestUri = $"/api/Payments/{plannedPaymentGuid}/planned/assignment";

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
        public async Task Should_ReturnUnprocessableEntity_WhenPaidStatusIsTrueAndRealPriceIs0()
        {
            //Arrange
            Guid plannedPaymentGuid = DbSeed.PlannedPayment.Vet;
            string requestUri = $"/api/Payments/{plannedPaymentGuid}/planned";
            var plannedPaymentBody = new PostPlannedPaymentDto
            {
                Name = "test",
                IsPaid = true,
                Comment = "",
                Estimated = 0m,
                RealPrice = 0m,
                IdPaymentCategory = DbSeed.PaymentCategory.Savings
            };

            //Act
            var response = await Client.PutAsJsonAsync(
                requestUri,
                plannedPaymentBody);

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
