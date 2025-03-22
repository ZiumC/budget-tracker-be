using BudgetTracker.Configurations;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;

namespace BudgetTracker.Tests.FunctionalTests.Payment
{
    public class DeletePaymentTests : IntegrationTestBase
    {
        public DeletePaymentTests(WebApplicationFactory<Program> factory) : base(factory) { }

        [Fact]
        public async Task Should_ReturnNotFound_WhenPaymentGuidNotExist()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            Guid randomGuid = Guid.NewGuid();
            string requestUri = $"{host}/api/Payments/{randomGuid}";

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
        public async Task Should_ReturnNoContent_WhenPaymentExist()
        {
            // Arrange
            string host = SeedStaticValues.Host;
            Guid secondPaymentGuid = DbSeed.Payment.FoodGuid;
            string requestUri = $"{host}/api/Payments/{secondPaymentGuid}";

            //Act
            var response = await Client.DeleteAsync(requestUri);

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
            string requestUri = $"{host}/api/Payments/{invalidGuid}";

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
    }
}
