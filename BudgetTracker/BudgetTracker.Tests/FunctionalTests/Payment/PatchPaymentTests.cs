using BudgetTracker.Configurations;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;

namespace BudgetTracker.Tests.FunctionalTests.Payment
{
    public class PatchPaymentTests : IntegrationTestBase
    {
        protected readonly HttpClient Client;
        public PatchPaymentTests(WebApplicationFactory<Program> factory) : base(factory)
        {
            Client = factory.CreateClient();
        }

        [Fact]
        public async Task Should_ReturnNoContent_WhenPayloadAndGuidAreValid()
        {
            //Arrange
            Guid dogPaymentGuid = DbSeed.Payment.DogsFood;
            string requestUri = $"/api/Payments/{dogPaymentGuid}/status";
            var paymentDto = new PaymentStatusDto
            {
                IsPaid = true,
            };

            //Act
            var response = await Client.PatchAsJsonAsync(requestUri, paymentDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenPaymentGuidNotExist()
        {
            //Arrange
            Guid randomGuid = Guid.NewGuid();
            string requestUri = $"/api/Payments/{randomGuid}/status";
            var paymentDto = new PaymentStatusDto
            {
                IsPaid = true,
            };

            //Act
            var response = await Client.PatchAsJsonAsync(requestUri, paymentDto);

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
        public async Task Should_ReturnNotFound_WhenEpForPaymentAndGuidIsPlannedPayment()
        {
            //Arrange
            Guid plannedPaymentGuid = DbSeed.PlannedPayment.Vet;
            string requestUri = $"/api/Payments/{plannedPaymentGuid}/status";
            var paymentDto = new PaymentStatusDto
            {
                IsPaid = true,
            };

            //Act
            var response = await Client.PatchAsJsonAsync(requestUri, paymentDto);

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
        public async Task Should_ReturnUnprocessableEntity_WhenPayloadIsInvalid()
        {
            //Arrange
            Guid dogPaymentGuid = DbSeed.Payment.DogsFood;
            string requestUri = $"/api/Payments/{dogPaymentGuid}/status";
            var paymentDto = new
            {
                IsPaid = "True",
            };

            //Act
            var response = await Client.PatchAsJsonAsync(requestUri, paymentDto);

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
