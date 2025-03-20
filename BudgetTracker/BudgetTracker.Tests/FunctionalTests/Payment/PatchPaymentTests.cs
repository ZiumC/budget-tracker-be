using BudgetTracker.Models.Dtos;
using BudgetTracker.Tests.FunctionalTests.Abstractions.PostFunctional;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Extensions;
using BudgetTracker.Tests.Utils.Seed.DatabaseModelSeed;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Net.Http.Json;

namespace BudgetTracker.Tests.FunctionalTests.Payment
{
    public class PatchPaymentTests : BaseFunctionalPostTest
    {
        public PatchPaymentTests(FunctionalPostTestWebAppFactory factory) :
            base(factory)
        {
        }

        [Fact]
        public async Task Should_ReturnNoContent_WhenPayloadAndGuidAreValid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string firtsPaymentGuid = SeedStaticValues.PaymentsGuid
                .GetValueOrDefault(PaymentSeed.Row.FIRST)
                .ToString();
            string requestUri = $"{host}/api/Payments/{firtsPaymentGuid}/status";
            var paymentDto = new PatchPaymentDto
            {
                IsPaid = true,
            };

            //Act
            var response = await HttpClient.PatchAsJsonAsync(requestUri, paymentDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenPaymentGuidNotExist()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string randomGuid = Guid.NewGuid().ToString();
            string requestUri = $"{host}/api/Payments/{randomGuid}/status";
            var paymentDto = new PatchPaymentDto
            {
                IsPaid = true,
            };

            //Act
            var response = await HttpClient.PatchAsJsonAsync(requestUri, paymentDto);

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
            string host = SeedStaticValues.Host;
            string firtsPaymentGuid = SeedStaticValues.PaymentsGuid
                .GetValueOrDefault(PaymentSeed.Row.FIRST)
                .ToString();
            string requestUri = $"{host}/api/Payments/{firtsPaymentGuid}/status";
            var paymentDto = new
            {
                IsPaid = "True",
            };

            //Act
            var response = await HttpClient.PatchAsJsonAsync(requestUri, paymentDto);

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
