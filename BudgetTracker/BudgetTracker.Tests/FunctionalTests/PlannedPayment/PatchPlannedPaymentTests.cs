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
    public class PatchPlannedPaymentTests : IntegrationTestBase
    {
        protected readonly HttpClient Client;
        public PatchPlannedPaymentTests(WebApplicationFactory<Program> factory) : base(factory)
        {
            Client = factory.CreateClient();
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenGuidIsInvalid()
        {
            //Arrange
            string invlaidGuid = "aaaAASdaSD!1231-1231231232";
            string requestUri = $"/api/Payments/{invlaidGuid}/planned/status";
            var plannedPaymentDto = new PaymentStatusDto()
            {
                IsPaid = false
            };

            //Act
            var response = await Client.PatchAsJsonAsync(requestUri, plannedPaymentDto);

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
        public async Task Should_ReturnNotFound_WhenPlannedPaymentNotExist()
        {
            //Arrange
            Guid randomGuid = Guid.NewGuid();
            string requestUri = $"/api/Payments/{randomGuid}/planned/status";
            var plannedPaymentDto = new PaymentStatusDto()
            {
                IsPaid = false
            };

            //Act
            var response = await Client.PatchAsJsonAsync(requestUri, plannedPaymentDto);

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
            string requestUri = $"/api/Payments/{paymentGuid}/planned/status";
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
        public async Task Should_ReturnUnprocessableEntity_WhenDataIsInvalid()
        {
            //Arrange
            Guid vetPlannedPaymentGuid = DbSeed.PlannedPayment.Vet;
            string requestUri = $"/api/Payments/{vetPlannedPaymentGuid}/planned/status";
            var plannedPaymentDto = new
            {
                IsPaid = "TRUE"
            };

            //Act
            var response = await Client.PatchAsJsonAsync(requestUri, plannedPaymentDto);

            //Assert
            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unprocessable Entity");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status422UnprocessableEntity);
            responseProblem?.Message.Should().Be("Model contains errors");
        }

        [Fact]
        public async Task Should_ReturnUnprocessableEntity_WhenStatusIsInvalidAndRealPriseIs0()
        {
            //Arrange
            Guid vetPlannedPaymentGuid = DbSeed.PlannedPayment.Vet;
            string putPaymentDataRequestUri = $"/api/Payments/{vetPlannedPaymentGuid}/planned";
            string patchStatusRequestUri = $"/api/Payments/{vetPlannedPaymentGuid}/planned/status";
            var plannedPaymentStatusDto = new
            {
                IsPaid = true
            };
            var plannedPaymentDto = new PutPlannedPaymentDto
            {
                Name = "aaaa",
                IsPaid = false,
                Comment = "",
                Estimated = 10m,
                RealPrice = 0m,
                IdPaymentCategory = DbSeed.PaymentCategory.Vet,
                AssignmentComment = ""
            };

            //Act
            var plannedPaymentDataResponse = await Client.PutAsJsonAsync(putPaymentDataRequestUri, plannedPaymentDto);
            var plannedPaymentStatusResponse = await Client.PatchAsJsonAsync(patchStatusRequestUri, plannedPaymentStatusDto);

            //Assert
            plannedPaymentDataResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
            plannedPaymentStatusResponse.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);

            var responseProblem = await plannedPaymentStatusResponse.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unprocessable Entity");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status422UnprocessableEntity);
            responseProblem?.Message.Should().Be("Model contains errors");
        }

        [Fact]
        public async Task Should_ReturnNoContent_WhenPlannedPaymentIsValid()
        {
            //Arrange
            Guid vetPlannedPaymentGuid = DbSeed.PlannedPayment.Vet;
            string requestUri = $"/api/Payments/{vetPlannedPaymentGuid}/planned/status";
            var plannedPaymentDto = new PaymentStatusDto()
            {
                IsPaid = true
            };

            //Act
            var response = await Client.PatchAsJsonAsync(requestUri, plannedPaymentDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }
    }
}
