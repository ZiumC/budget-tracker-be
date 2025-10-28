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
    public class PostPaymentTests : IntegrationTestBase
    {
        protected readonly HttpClient Client;
        public PostPaymentTests(WebApplicationFactory<Program> factory) : base(factory)
        {
            Client = factory.CreateClient();
        }

        [Fact]
        public async Task Should_ReturnOk_WhenPayloadAndGuidAreValid()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payment";
            var incomeDto = new PostReguralPaymentDto
            {
                Name = "testtest",
                Price = 133.00m,
                Refund = 60.00m,
                IsPaid = false,
                Comment = "AAAAAAAAAAAAAAA",
                IdPaymentCategory = DbSeed.PaymentCategory.Savings
            };

            //Act
            var response = await Client.PostAsJsonAsync(requestUri, incomeDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var returnedGuid = await response.GetReturnedGuidDtoAsync();
            returnedGuid.Should().NotBeNull();
            returnedGuid?.Id.Should().NotBeEmpty();
        }

        [Fact]
        public async Task Should_ReturnUnprocessableEntity_WhenPayloadIsInvalid()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payment";
            var incomeDto = new PostReguralPaymentDto
            {
                Name = "",
                Price = 133.00m,
                Refund = -20.00m,
                IsPaid = false,
                IdPaymentCategory = DbSeed.PaymentCategory.Health
            };

            //Act
            var response = await Client.PostAsJsonAsync(requestUri, incomeDto);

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
        public async Task Should_ReturnNotFound_WhenCategoryNotExist()
        {
            //Arrange
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            string requestUri = $"/api/Budgets/{janBudgetGuid}/payment";
            var incomeDto = new PostReguralPaymentDto
            {
                Name = "testtest",
                Price = 133.00m,
                Refund = 60.00m,
                IsPaid = false,
                Comment = "AAAAAAAAAAAAAAA",
                IdPaymentCategory = Guid.NewGuid()
            };

            //Act
            var response = await Client.PostAsJsonAsync(requestUri, incomeDto);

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
        public async Task Should_ReturnNotFound_WhenBudgetNotExist()
        {
            //Arrange
            Guid randomGuid = Guid.NewGuid();
            string requestUri = $"/api/Budgets/{randomGuid}/payment";
            var incomeDto = new PostIncomeDto
            {
                Name = "testtest",
                Wage = 2m,
                IsSurplus = false
            };

            //Act
            var response = await Client.PostAsJsonAsync(requestUri, incomeDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            responseProblem?.Message.Should().BeNullOrEmpty();
        }
    }
}
