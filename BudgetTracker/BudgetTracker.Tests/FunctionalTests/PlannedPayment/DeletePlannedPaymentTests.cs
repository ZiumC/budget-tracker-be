using BudgetTracker.Configurations;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;

namespace BudgetTracker.Tests.FunctionalTests.PlannedPayment
{
    public class DeletePlannedPaymentTests : IntegrationTestBase
    {
        protected readonly HttpClient Client;
        public DeletePlannedPaymentTests(WebApplicationFactory<Program> factory) : base(factory)
        {
            Client = factory.CreateClient();
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenPlannedPaymentNotExist()
        {
            //Arrange
            Guid randomGuid = Guid.NewGuid();
            string requestUri = $"/api/Payments/{randomGuid}/planned";

            //Act
            var response = await Client.DeleteAsync(requestUri);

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
        public async Task Should_ReturnNotFound_WhenEpForPlannedPaymentAndGuidIsPayment()
        {
            //Arrange
            Guid paymentGuid = DbSeed.Payment.DogsFood;
            string requestUri = $"/api/Payments/{paymentGuid}/planned";

            //Act
            var response = await Client.DeleteAsync(requestUri);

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
        public async Task Should_ReturnBadRequest_WhenBudgetGuidIsInvalid()
        {
            //Arrange
            string invlaidGuid = "asdasdaaa11-111-11-1";
            string requestUri = $"/api/Payments/{invlaidGuid}/planned";

            //Act
            var response = await Client.DeleteAsync(requestUri);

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
        public async Task Should_NoContent_WhenPlannedPaymentExist()
        {
            //Arrange
            Guid vetPlannedPaymentGuid = DbSeed.PlannedPayment.Health;
            string requestUri = $"/api/Payments/{vetPlannedPaymentGuid}/planned";

            //Act
            var response = await Client.DeleteAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }
    }
}
