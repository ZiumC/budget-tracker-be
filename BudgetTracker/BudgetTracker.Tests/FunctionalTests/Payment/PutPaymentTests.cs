using BudgetTracker.Models.Dtos;
using BudgetTracker.Tests.FunctionalTests.Abstractions.PutFunctional;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Extensions;
using BudgetTracker.Tests.Utils.Seed.DatabaseModelSeed;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Net.Http.Json;
namespace BudgetTracker.Tests.FunctionalTests.Payment
{
    public class PutPaymentTests : BaseFunctionalPutTest
    {
        public PutPaymentTests(FunctionalPutTestWebAppFactory factory) :
            base(factory)
        {
        }

        [Fact]
        public async Task Should_ReturnOk_WhenPayloadAndGuidAreValid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string firstPaymentGuid = SeedStaticValues.PaymentsGuid
                .GetValueOrDefault(PaymentSeed.Row.FIRST)
                .ToString();
            string requestUri = $"{host}/api/Payments/{firstPaymentGuid}";
            var paymentDto = new PutPaymentDto
            {
                Name = "aaaaaaaaaa",
                Price = 133.00m,
                Refund = 20.00m,
                IsPaid = false
            };

            //Act
            var response = await HttpClient.PutAsJsonAsync(requestUri, paymentDto);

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
            string requestUri = $"{host}/api/Payments/{randomGuid}";
            var paymentDto = new PutPaymentDto
            {
                Name = "aaaaaaaaaa",
                Price = 133.00m,
                Refund = 20.00m,
                IsPaid = false
            };

            //Act
            var response = await HttpClient.PutAsJsonAsync(requestUri, paymentDto);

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
            string firstPaymentGuid = SeedStaticValues.PaymentsGuid
                .GetValueOrDefault(PaymentSeed.Row.FIRST)
                .ToString();
            string requestUri = $"{host}/api/Payments/{firstPaymentGuid}";
            var paymentDto = new PutPaymentDto
            {
                Name = "",
                Price = -133.00m,
                Refund = 20.00m,
                IsPaid = false
            };

            //Act
            var response = await HttpClient.PutAsJsonAsync(requestUri, paymentDto);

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
