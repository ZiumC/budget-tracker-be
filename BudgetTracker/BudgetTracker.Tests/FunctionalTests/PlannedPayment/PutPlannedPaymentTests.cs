using BudgetTracker.Configurations;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;

namespace BudgetTracker.Tests.FunctionalTests.PlannedPayment
{
    public class PutPlannedPaymentTests : IntegrationTestBase
    {
        protected readonly HttpClient Client;
        public PutPlannedPaymentTests(WebApplicationFactory<Program> factory) : base(factory)
        {
            Client = factory.CreateClient();
        }

        [Fact]
        public async Task Should_NoContent_WhenOnlyPaymentPayloadValid()
        {
            //Arrange
            Guid healthPlannedPaymentGuid = DbSeed.PlannedPayment.Health;
            string requestUri = $"/api/Payments/{healthPlannedPaymentGuid}/planned";
            var paymentDto = new PutPlannedPaymentDto
            {
                Name = "aaaaaaaaaa",
                Estimated = 133.00m,
                RealPrice = 20.00m,
                IsPaid = false,
                IdPaymentCategory = DbSeed.PaymentCategory.Health,
                AssignmentComment = "Wizyta"
            };

            //Act
            var response = await Client.PutAsJsonAsync(requestUri, paymentDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task Should_NoContent_WhenOnlyPaymentAssignmentPayloadValid()
        {
            //Arrange
            Guid healthPlannedPaymentGuid = DbSeed.PlannedPayment.Health;
            string requestUri = $"/api/Payments/{healthPlannedPaymentGuid}/planned";
            var paymentDto = new PutPlannedPaymentDto
            {
                Name = "Lekarz",
                Estimated = 600.00m,
                RealPrice = 200.00m,
                IsPaid = false,
                IdPaymentCategory = DbSeed.PaymentCategory.Motorization,
                AssignmentComment = ""
            };

            //Act
            var response = await Client.PutAsJsonAsync(requestUri, paymentDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task Should_NoContent_WhenPaymentAndAssignmentPayloadValid()
        {
            //Arrange
            Guid healthPlannedPaymentGuid = DbSeed.PlannedPayment.Health;
            string requestUri = $"/api/Payments/{healthPlannedPaymentGuid}/planned";
            var paymentDto = new PutPlannedPaymentDto
            {
                Name = "Lekarz",
                Estimated = 400.00m,
                RealPrice = 500.00m,
                IsPaid = true,
                IdPaymentCategory = DbSeed.PaymentCategory.Health,
                AssignmentComment = "Stomatolog"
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
            string requestUri = $"/api/Payments/{randomGuid}/planned";
            var paymentDto = new PutPlannedPaymentDto
            {
                Name = "aaaaaaaaaa",
                Estimated = 133.00m,
                RealPrice = 20.00m,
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
            Guid vetPlannedPaymentGuid = DbSeed.PlannedPayment.Vet;
            string requestUri = $"/api/Payments/{vetPlannedPaymentGuid}/planned";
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


        [Fact]
        public async Task Should_ReturnBadRequest_WhenGuidIsInvalid()
        {
            //Arrange
            string randomGuid = "asasdad!!aaa";
            string requestUri = $"/api/Payments/{randomGuid}/planned";
            var paymentDto = new PutPlannedPaymentDto
            {
                Name = "aaaaaaaaaa",
                Estimated = 133.00m,
                RealPrice = 20.00m,
                IsPaid = false
            };

            //Act
            var response = await Client.PutAsJsonAsync(requestUri, paymentDto);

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
