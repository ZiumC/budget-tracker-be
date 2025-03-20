using BudgetTracker.Configurations;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;

namespace BudgetTracker.Tests.FunctionalTests.Budget
{
    public class PostBudgetTests : IntegrationTestBase
    {
        public PostBudgetTests(WebApplicationFactory<Program> factory) : base(factory) { }

        [Fact]
        public async Task Should_ReturnOk_WhenBudgetDateIsMarch()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            var validBudgetDate = DateTime.Parse("01.03.2025");
            string requestUri = $"{host}/api/Budgets?" +
                $"budgetDate={validBudgetDate}";

            //Act
            var response = await Client.PostAsync(requestUri, null);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var returnedGuid = await response.GetReturnedGuidDtoAsync();
            returnedGuid.Should().NotBeNull();
            returnedGuid?.Id.Should().NotBeEmpty();
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenBudgetDateIsInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            var invalidBudgetDate = "azsddasasdsadasd";
            string requestUri = $"{host}/api/Budgets?" +
                $"budgetDate={invalidBudgetDate}";

            //Act
            var response = await Client.PostAsync(requestUri, null);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Invalid query (date)");
        }

        [Fact]
        public async Task Should_ReturnConflict_WhenBudgetAlreadyExist()
        {

            DbContext.Budget.Any();
            //Arrange
            string host = SeedStaticValues.Host;
            var validBudgetDate = DbSeed.BudgetDate.JanEndDate.Date;
            string requestUri = $"{host}/api/Budgets?" +
                $"budgetDate={validBudgetDate}";

            //Act
            var response = await Client.PostAsync(requestUri, null);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.Conflict);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Conflict");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status409Conflict);
            responseProblem?.Message.Should().Be("Resource alreaty exist");
        }
    }
}
