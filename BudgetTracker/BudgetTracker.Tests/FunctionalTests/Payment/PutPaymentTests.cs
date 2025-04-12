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
    public class PutPaymentTests : IntegrationTestBase
    {
        public PutPaymentTests(WebApplicationFactory<Program> factory) : base(factory) { }

        [Fact]
        public async Task Should_ReturnOk_WhenPayloadAndGuidAreValid()
        {
            //Arrange
            Guid dogPaymentGuid = DbSeed.Payment.DogsFood;
            string requestUri = $"/api/Payments/{dogPaymentGuid}";
            var paymentDto = new PutReguralPaymentDto
            {
                Name = "aaaaaaaaaa",
                Price = 133.00m,
                Refund = 20.00m,
                IsPaid = false
            };

            //Act
            var response = await Client.PutAsJsonAsync(requestUri, paymentDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }


        [Fact]
        public async Task Should_ReturnNotFound_WhenPaymentGuidNotExist()
        {
            //Arrange
            Guid randomGuid = Guid.NewGuid();
            string requestUri = $"/api/Payments/{randomGuid}";
            var paymentDto = new PutReguralPaymentDto
            {
                Name = "aaaaaaaaaa",
                Price = 133.00m,
                Refund = 20.00m,
                IsPaid = false
            };

            //Act
            var response = await Client.PutAsJsonAsync(requestUri, paymentDto);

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
            string requestUri = $"/api/Payments/{dogPaymentGuid}";
            var paymentDto = new PutReguralPaymentDto
            {
                Name = "",
                Price = -133.00m,
                Refund = 20.00m,
                IsPaid = false
            };

            //Act
            var response = await Client.PutAsJsonAsync(requestUri, paymentDto);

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
