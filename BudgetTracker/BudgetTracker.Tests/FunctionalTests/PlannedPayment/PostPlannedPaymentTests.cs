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
    public class PostPlannedPaymentTests : IntegrationTestBase
    {
        protected readonly HttpClient Client;
        public PostPlannedPaymentTests(WebApplicationFactory<Program> factory) : base(factory)
        {
            Client = factory.CreateClient();
        }

        [Fact]
        public async Task Should_ReturnOk_WhenBudgetGuidIsValid()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments/planned";
            var plannedPaymentDto = new PostPlannedPaymentDto()
            {
                Name = "test",
                Estimated = 120m,
                RealPrice = 11.22m,
                Comment = "",
                IsPaid = false,
                IdPaymentCategory = DbSeed.PaymentCategory.Savings
            };

            //Act
            var response = await Client.PostAsJsonAsync(requestUri, plannedPaymentDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var returnedGuid = await response.GetReturnedGuidDtoAsync();
            returnedGuid.Should().NotBeNull();
            returnedGuid?.Id.Should().NotBeEmpty();
        }

        [Fact]
        public async Task Shoiuld_ReturnBadRequest_WhenGuidIsInvalid()
        {
            //Arrange
            string invlaidGuid = "aaaAASdaSD!1231-1231231232";
            string requestUri = $"/api/Budgets/{invlaidGuid}/payments/planned";
            var plannedPaymentDto = new PostPlannedPaymentDto()
            {
                Name = "test",
                Estimated = 120m,
                RealPrice = 11.22m,
                Comment = "",
                IsPaid = false
            };

            //Act
            var response = await Client.PostAsJsonAsync(requestUri, plannedPaymentDto);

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
        public async Task Should_ReturnNotFound_WhenBudgetGuidNotFound()
        {
            //Arrange
            Guid randomGuid = Guid.NewGuid();
            string requestUri = $"/api/Budgets/{randomGuid}/payments/planned";
            var plannedPaymentDto = new PostPlannedPaymentDto()
            {
                Name = "test",
                Estimated = 120m,
                RealPrice = 11.22m,
                Comment = "",
                IsPaid = false
            };

            //Act
            var response = await Client.PostAsJsonAsync(requestUri, plannedPaymentDto);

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
        public async Task Should_ReturnUnprocessableEntity_WhenPlannedPaymentIsInvalid()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payments/planned";
            var plannedPaymentDto = new PostPlannedPaymentDto()
            {
                Name = "",
                Estimated = -120m,
                RealPrice = -11.22m,
                Comment = "",
                IsPaid = false
            };

            //Act
            var response = await Client.PostAsJsonAsync(requestUri, plannedPaymentDto);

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
