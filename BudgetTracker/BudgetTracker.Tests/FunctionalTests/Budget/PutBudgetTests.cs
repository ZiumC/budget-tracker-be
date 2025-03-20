using BudgetTracker.Models.Dtos;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;

namespace BudgetTracker.Tests.FunctionalTests.Budget
{
    public class PutBudgetTests : IntegrationTestBase
    {
        public PutBudgetTests(WebApplicationFactory<Program> factory) : base(factory) { }

        [Fact]
        public async Task Should_ReturnNotFound_WhenBudgetGuidNotExist()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string randomGuid = Guid.NewGuid().ToString();
            string requestUri = $"{host}/api/Budgets/{randomGuid}";
            var budgetDto = new PutBudgetDto
            {
                Name = "AAAA",
                DateStart = DateTime.Parse("01.02.2024"),
                DateEnd = DateTime.Parse("28.02.2024")
            };

            //Act
            var response = await Client.PutAsJsonAsync(requestUri, budgetDto);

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
        public async Task Should_ReturnUnprocessableEntity_WhenDatesAreInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string febBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(Utils.Seed.BudgetSeed.Month.FEB)
                .ToString();
            string requestUri = $"{host}/api/Budgets/{febBudgetGuid}";
            var budgetDto = new PutBudgetDto
            {
                Name = "AAAA",
                DateStart = DateTime.Parse("01.02.2024"),
                DateEnd = DateTime.Parse("01.02.2024")
            };

            //Act
            var response = await Client.PutAsJsonAsync(requestUri, budgetDto);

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
        public async Task Should_ReturnNoContent_WhenBudgetDataIsValid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string febBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(Utils.Seed.BudgetSeed.Month.FEB)
                .ToString();
            string requestUri = $"{host}/api/Budgets/{febBudgetGuid}";
            var budgetDto = new PutBudgetDto
            {
                Name = "AAAA",
                DateStart = DateTime.Parse("01.02.2024"),
                DateEnd = DateTime.Parse("28.02.2024")
            };

            //Act
            var response = await Client.PutAsJsonAsync(requestUri, budgetDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

    }
}
