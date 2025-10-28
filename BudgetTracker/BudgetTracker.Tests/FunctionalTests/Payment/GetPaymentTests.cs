using BudgetTracker.Configurations;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;

namespace BudgetTracker.Tests.FunctionalTests.Payment
{
    public class GetPaymentTests : IntegrationTestBase
    {
        protected readonly HttpClient Client;
        public GetPaymentTests(WebApplicationFactory<Program> factory) : base(factory)
        {
            Client = factory.CreateClient();
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenPaymentGuidIsInvalid()
        {
            //Arrange
            string invalidGuid = "AAAAAAAaaaaa11111";
            string requestUri = $"/api/Payments/{invalidGuid}";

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
        public async Task Should_ReturnNotFound_WhenPaymentGuidIsValid()
        {
            //Arrange
            Guid randomGuid = Guid.NewGuid();
            string requestUri = $"/api/Payments/{randomGuid}";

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
        public async Task Should_ReturnOk_WhenPaymentGuidIsValid()
        {
            //Arrange
            Guid foodPaymentGuid = DbSeed.Payment.Food;
            string requestUri = $"/api/Payments/{foodPaymentGuid}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var responsePayment = await response.GetPaymentDtoAsync();
            responsePayment.Should().NotBeNull();
            responsePayment?.Id.Should().Be(foodPaymentGuid);
            responsePayment?.DateUpdated.Should().NotBe(null);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenBudgetGuidIsInvalid()
        {
            //Arrange
            string invalidGuid = "AAAAAAAaaaaa11111";
            int page = 1;
            int pageSize = 10;
            string requestUri = $"/api/Budgets/{invalidGuid}/payments?" +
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
            responseProblem?.Message.Should().Be("Invalid guid");
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenBudgetGuidIsValid()
        {
            //Arrange
            Guid randomGuid = Guid.NewGuid();
            int page = 1;
            int pageSize = 10;
            string requestUri = $"/api/Budgets/{randomGuid}/payments?" +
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
        public async Task Should_ReturnNotFound_WhenBudgetGuidIsValidAndPageNotExist()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 100;
            int pageSize = 1;
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments?" +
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
            Guid randomGuid = Guid.NewGuid();
            int page = -1;
            int pageSize = -1;
            string requestUri = $"/api/Budgets/{randomGuid}/payments?" +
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
            int page = 1;
            int pageSize = 15;
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments?" +
                $"page={page}&pageSize={pageSize}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentsResponse = await response.GetPaymentsDtoAsync();
            paymentsResponse.Should().NotBeNull();
            paymentsResponse?.Count().Should().Be(3);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenDateRangeQueryIsInvalid()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string fromDate = "null";
            string toDate = "123123123";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments?" +
                $"fromDate={fromDate}&toDate={toDate}";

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
        public async Task Should_ReturnBadRequest_WhenDateToIsBeforeDateFrom()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string fromDate = "14/01/2024";
            string toDate = "12/01/2024";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments?" +
                $"fromDate={fromDate}&toDate={toDate}";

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
        public async Task Should_ReturnBadRequest_WhenDateToEqualsToDateFrom()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string fromDate = "14/01/2024";
            string toDate = "14/01/2024";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments?" +
                $"fromDate={fromDate}&toDate={toDate}";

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
        public async Task Should_ReturnOk_WhenDateQueryIsValid()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string fromDate = "12/01/2025";
            string toDate = "13/01/2025";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments?" +
                $"fromDate={fromDate}&toDate={toDate}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentsResponse = await response.GetPaymentsDtoAsync();
            paymentsResponse.Should().NotBeNull();
            paymentsResponse?.Count().Should().Be(3);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenOrderByQueryIsInvalid()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string orderBy = "ASCEdupa";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments?" +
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
            responseProblem?.Message.Should().Be("Invalid query (order by)");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenOrderByQueryIsNotAllowed()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string orderBy = "wage";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments?" +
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
        public async Task Should_ReturnBadRequest_WhenAscOrderQueryIsNotAllowed()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string orderBy = "paidFirst";
            string order = "ASC";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments?" +
                $"orderBy={orderBy}&order={order}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message
                .Should().Be($"Invalid query (order '{order}' not allowed in query '{orderBy}')");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenDescOrderQueryIsNotAllowed()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string orderBy = "paidFirst";
            string order = "DeSc";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments?" +
                $"orderBy={orderBy}&order={order}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message
                .Should().Be($"Invalid query (order '{order}' not allowed in query '{orderBy}')");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenOnlyOrderQueryIsPresent()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string order = "DeSc";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments?" +
                $"&order={order}";

            //Act
            var response = await Client.GetAsync(requestUri);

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
        public async Task Should_ReturnBadRequest_WhenOrderQueryIsInvalid()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string orderBy = "refund";
            string order = "dupa";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments?" +
                $"orderBy={orderBy}&order={order}";

            //Act
            var response = await Client.GetAsync(requestUri);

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
        public async Task Should_ReturnOk_WhenDateUpdatedOrderByQueryDefault()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string orderBy = "dateUpdated";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments?" +
                $"orderBy={orderBy}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentResponse = await response.GetPaymentsDtoAsync();
            paymentResponse.Should().NotBeNull();
            paymentResponse?.ElementAt(0).Name.Should().Be("Leki");
            paymentResponse?.ElementAt(1).Name.Should().Be("Jedzenie");
            paymentResponse?.ElementAt(2).Name.Should().Be("Nelka");
        }

        [Fact]
        public async Task Should_ReturnOk_WhenDateUpdatedOrderByQueryAsc()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string orderBy = "dateUpdated";
            string order = "asc";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments?" +
                $"orderBy={orderBy}&order={order}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentResponse = await response.GetPaymentsDtoAsync();
            paymentResponse.Should().NotBeNull();
            paymentResponse?.ElementAt(0).Name.Should().Be("Nelka");
            paymentResponse?.ElementAt(1).Name.Should().Be("Jedzenie");
        }

        [Fact]
        public async Task Should_ReturnOk_WhenPricedOrderByQuery()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string orderBy = "price";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments?" +
                $"orderBy={orderBy}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentResponse = await response.GetPaymentsDtoAsync();
            paymentResponse.Should().NotBeNull();
            paymentResponse?.ElementAt(0).Name.Should().Be("Leki");
            paymentResponse?.ElementAt(1).Name.Should().Be("Jedzenie");
            paymentResponse?.ElementAt(2).Name.Should().Be("Nelka");
        }

        [Fact]
        public async Task Should_ReturnOk_WhenRefundOrderByQuery()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string orderBy = "refund";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments?" +
                $"orderBy={orderBy}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentResponse = await response.GetPaymentsDtoAsync();
            paymentResponse.Should().NotBeNull();
            paymentResponse?.ElementAt(0).Name.Should().Be("Nelka");
            paymentResponse?.ElementAt(1).Name.Should().Be("Leki");
            paymentResponse?.ElementAt(2).Name.Should().Be("Jedzenie");
        }

        [Fact]
        public async Task Should_ReturnOk_WhenPaidFirstOrderByQuery()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string orderBy = "paidFiRsT";
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments?" +
                $"orderBy={orderBy}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentResponse = await response.GetPaymentsDtoAsync();
            paymentResponse.Should().NotBeNull();
            paymentResponse?.ElementAt(0).Name.Should().Be("Jedzenie");
            paymentResponse?.ElementAt(1).Name.Should().Be("Nelka");
        }

        [Fact]
        public async Task Should_ReturnOk_WhenPaymentAssignmentExist()
        {
            //Arrange
            Guid paymentGuid = DbSeed.Payment.DogsFood;
            string requestUri = $"/api/Payments/{paymentGuid}/assignment";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentResponse = await response.GetPaymentAssignment();
            paymentResponse.Should().NotBeNull();
            paymentResponse!.Id.Should().Be(DbSeed.PaymentCategoryAssignment.DogsFood);
            paymentResponse!.Category.Id.Should().Be(DbSeed.PaymentCategory.Vet);
            paymentResponse!.Category.IsNeeds.Should().BeTrue();
            paymentResponse!.Category.IsWants.Should().BeFalse();
            paymentResponse!.Category.IsSavings.Should().BeFalse();
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenPaymentAssignmentNotExist()
        {
            //Arrange
            Guid paymentGuid = DbSeed.Payment.Pills;
            string requestUri = $"/api/Payments/{paymentGuid}/assignment";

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
        public async Task Should_ReturnNotFound_WhenIsPlannedPayment()
        {
            //Arrange
            Guid plannedPaymentGuid = DbSeed.PlannedPayment.Electronic;
            string requestUri = $"/api/Payments/{plannedPaymentGuid}/assignment";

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
        public async Task Should_ReturnOk_WhenCategoryWasDeletedAndUpdatedPaymentToNotPaid()
        {
            //Arrange
            Guid categoryGuid = DbSeed.PaymentCategory.Food;
            Guid paymentGuid = DbSeed.Payment.Food;
            string deleteCategoryRequestUri = $"/api/Categories/payment/{categoryGuid}";
            string getPaymentRequestUri = $"/api/Payments/{paymentGuid}";

            //Act
            var categoryResponse = await Client.DeleteAsync(deleteCategoryRequestUri);
            var paymentResponse = await Client.GetAsync(getPaymentRequestUri);

            //Assert
            categoryResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
            paymentResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var responsePayment = await paymentResponse.GetPaymentDtoAsync();
            responsePayment.Should().NotBeNull();
            responsePayment?.Id.Should().Be(paymentGuid);
            responsePayment?.IsPaid.Should().Be(false);
        }
    }
}
