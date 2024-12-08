using BudgetTracker.Infrastructure.Requests.Headers;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using System.Net;

namespace BudgetTracker.Tests.FunctionalTests.Payments
{
    public class PaymentTests : BaseFunctionalTest
    {
        private readonly string _host = "https://localhost:7139";
        public PaymentTests(FunctionalTestWebAppFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Should_ReturnUnprocessableEntity_WhenGuidIsInvalid()
        {
            //Arrange
            string host = _host;
            string invalidGuid = "AAAAAAAaaaaa11111";
            string requestUri = $"{_host}/api/Payments/{invalidGuid}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unprocessable Entity");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status422UnprocessableEntity);
            responseProblem?.Message.Should().Be("Invalid guid");
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenGuidIsValid()
        {
            //Arrange
            string host = _host;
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
        public async Task Should_ReturnPaymentDto_WhenGuidIsValid()
        {
            //Arrange
            string host = _host;
            string paymentGuid = Dictionaries.PaymentsGuid
                .GetValueOrDefault(Utils.Payments.FIRST)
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
            responsePayment?.Price.Should().Be(180.00m);
            responsePayment?.Refund.Should().Be(95.00m);
            responsePayment?.DateUpdated.Should().NotBe(null);
            responsePayment?.IsPaid.Should().BeFalse();
        }
    }
}
