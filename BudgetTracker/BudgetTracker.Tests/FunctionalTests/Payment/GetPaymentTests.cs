using BudgetTracker.Tests.FunctionalTests.Abstractions.GetFunctional;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Extensions;
using BudgetTracker.Tests.Utils.Seed;
using BudgetTracker.Tests.Utils.Seed.DatabaseModelSeed;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using System.Net;

namespace BudgetTracker.Tests.FunctionalTests.Payment
{
    public class GetPaymentTests : BaseFunctionalGetTest
    {
        public GetPaymentTests(FunctionalGetTestWebAppFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenPaymentGuidIsInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string invalidGuid = "AAAAAAAaaaaa11111";
            string requestUri = $"{host}/api/Payments/{invalidGuid}";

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
        public async Task Should_ReturnNotFound_WhenPaymentGuidIsValid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string randomGuid = Guid.NewGuid().ToString();
            string requestUri = $"{host}/api/Payments/{randomGuid}";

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
        public async Task Should_ReturnPaymentDto_WhenPaymentGuidIsValid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string paymentGuid = SeedStaticValues.PaymentsGuid
                .GetValueOrDefault(PaymentSeed.Row.FIRST)
                .ToString();
            string requestUri = $"{host}/api/Payments/{paymentGuid}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var responsePayment = await response.GetPaymentDtoAsync();
            responsePayment.Should().NotBeNull();
            responsePayment?.Name.Should().NotBeNullOrEmpty();
            responsePayment?.Price.Should().BeGreaterThanOrEqualTo(0);
            responsePayment?.Refund.Should().BeGreaterThanOrEqualTo(0);
            responsePayment?.DateUpdated.Should().NotBe(null);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenBudgetGuidIsInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string invalidGuid = "AAAAAAAaaaaa11111";
            int page = 1;
            int pageSize = 10;
            string requestUri = $"{host}/api/Budgets/{invalidGuid}/payments?page={page}&pageSize={pageSize}";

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
        public async Task Should_ReturnNotFound_WhenBudgetGuidIsValid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string randomGuid = Guid.NewGuid().ToString();
            int page = 1;
            int pageSize = 10;
            string requestUri = $"{host}/api/Budgets/{randomGuid}/payments?page={page}&pageSize={pageSize}";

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
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments?page={page}&pageSize={pageSize}";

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
            string randomGuid = Guid.NewGuid().ToString();
            int page = -1;
            int pageSize = -1;
            string requestUri = $"{host}/api/Budgets/{randomGuid}/payments?page={page}&pageSize={pageSize}";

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
            int page = 1;
            int pageSize = 15;
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments?page={page}&pageSize={pageSize}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentsResponse = await response.GetPaymentsDtoAsync();
            paymentsResponse.Should().NotBeNull();
            paymentsResponse?.Count().Should().BeGreaterThan(0);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenDateRangeQueryIsInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string fromDate = "null";
            string toDate = "123123123";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments?" +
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
        public async Task Should_ReturnBadRequest_WhenDateToIsBeforeDateFrom()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string fromDate = "14/01/2024";
            string toDate = "12/01/2024";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments?" +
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
        public async Task Should_ReturnBadRequest_WhenDateToEqualsToDateFrom()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string fromDate = "14/01/2024";
            string toDate = "14/01/2024";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments?" +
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
        public async Task Should_ReturnOk_WhenDateQueryIsValid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string fromDate = "12/01/2024";
            string toDate = "13/01/2024";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments?" +
                $"fromDate={fromDate}&toDate={toDate}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentsResponse = await response.GetPaymentsDtoAsync();
            paymentsResponse.Should().NotBeNull();
            paymentsResponse?.Count().Should().BeGreaterThan(0);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenOrderByQueryIsInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string orderBy = "ASCEdupa";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments?" +
                $"orderBy={orderBy}";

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
        public async Task Should_ReturnBadRequest_WhenOrderByQueryIsNotAllowed()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string orderBy = "wage";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments?" +
                $"orderBy={orderBy}";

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
        public async Task Should_ReturnBadRequest_WhenAscOrderQueryIsNotAllowed()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string orderBy = "paidFirst";
            string order = "ASC";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments?" +
                $"orderBy={orderBy}&order={order}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string orderBy = "paidFirst";
            string order = "DeSc";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments?" +
                $"orderBy={orderBy}&order={order}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string order = "DeSc";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments?" +
                $"&order={order}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string orderBy = "refund";
            string order = "dupa";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments?" +
                $"orderBy={orderBy}&order={order}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string orderBy = "dateUpdated";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments?" +
                $"orderBy={orderBy}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentResponse = await response.GetPaymentsDtoAsync();
            paymentResponse.Should().NotBeNull();
            paymentResponse?.ElementAt(0).Name.Should().Be("Jedzenie");
            paymentResponse?.ElementAt(1).Name.Should().Be("Nelka");
        }

        [Fact]
        public async Task Should_ReturnOk_WhenDateUpdatedOrderByQueryAsc()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string orderBy = "dateUpdated";
            string order = "asc";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments?" +
                $"orderBy={orderBy}&order={order}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string orderBy = "price";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments?" +
                $"orderBy={orderBy}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentResponse = await response.GetPaymentsDtoAsync();
            paymentResponse.Should().NotBeNull();
            paymentResponse?.ElementAt(0).Name.Should().Be("Jedzenie");
            paymentResponse?.ElementAt(1).Name.Should().Be("Nelka");
        }

        [Fact]
        public async Task Should_ReturnOk_WhenRefundOrderByQuery()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string orderBy = "refund";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments?" +
                $"orderBy={orderBy}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentResponse = await response.GetPaymentsDtoAsync();
            paymentResponse.Should().NotBeNull();
            paymentResponse?.ElementAt(0).Name.Should().Be("Nelka");
            paymentResponse?.ElementAt(1).Name.Should().Be("Jedzenie");
        }

        [Fact]
        public async Task Should_ReturnOk_WhenPaidFirstOrderByQuery()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string orderBy = "paidFiRsT";
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payments?" +
                $"orderBy={orderBy}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var paymentResponse = await response.GetPaymentsDtoAsync();
            paymentResponse.Should().NotBeNull();
            paymentResponse?.ElementAt(0).Name.Should().Be("Jedzenie");
            paymentResponse?.ElementAt(1).Name.Should().Be("Nelka");
        }
    }
}
