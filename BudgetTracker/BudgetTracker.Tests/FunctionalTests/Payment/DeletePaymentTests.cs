using BudgetTracker.Tests.FunctionalTests.Abstractions.DeleteFunctional;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Extensions;
using BudgetTracker.Tests.Utils.Seed.DatabaseModelSeed;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using System.Net;

namespace BudgetTracker.Tests.FunctionalTests.Payment
{
    public class DeletePaymentTests : BaseFunctionalDeleteTest
    {
        public DeletePaymentTests(FunctionalDeleteTestWebAppFactory factory) :
            base(factory)
        {
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenPaymentGuidNotExist()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string randomGuid = Guid.NewGuid().ToString();
            string requestUri = $"{host}/api/Payments/{randomGuid}";

            //Act
            var response = await HttpClient.DeleteAsync(requestUri);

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
        public async Task Should_ReturnNoContent_WhenPaymentExist()
        {
            // Arrange
            string host = SeedStaticValues.Host;
            string secondPaymentGuid = SeedStaticValues.PaymentsGuid
                .GetValueOrDefault(PaymentSeed.Row.SECOND)
                .ToString();
            string requestUri = $"{host}/api/Payments/{secondPaymentGuid}";

            //Act
            var response = await HttpClient.DeleteAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenPaymentGuidIsInvalid()
        {
            // Arrange
            string host = SeedStaticValues.Host;
            string invalidGuid = "dupoaduopapaa";
            ; string requestUri = $"{host}/api/Payments/{invalidGuid}";

            //Act
            var response = await HttpClient.DeleteAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Invalid guid");
        }
    }
}
