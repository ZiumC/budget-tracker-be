using BudgetTracker.Tests.FunctionalTests.Abstractions.PostFunctional;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Extensions;
using BudgetTracker.Tests.Utils.Seed;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using System.Net;

namespace BudgetTracker.Tests.FunctionalTests.Budget
{
    public class PostBudgetTests : BaseFunctionalPostTest
    {
        public PostBudgetTests(FunctionalPostTestWebAppFactory factory) :
            base(factory)
        {
        }

        [Fact]
        public async Task Should_ReturnOk_WhenBudgetDateIsMarch()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            var validBudgetDate = DateTime.Parse("01.03.2024");
            string requestUri = $"{host}/api/Budgets?" +
                $"budgetDate={validBudgetDate}";

            //Act
            var response = await HttpClient.PostAsync(requestUri, null);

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
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            var invalidBudgetDate = "azsddasasdsadasd";
            string requestUri = $"{host}/api/Budgets?" +
                $"budgetDate={invalidBudgetDate}";

            //Act
            var response = await HttpClient.PostAsync(requestUri, null);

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
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            var validBudgetDate = DateTime.Parse("01.01.2024");
            string requestUri = $"{host}/api/Budgets?" +
                $"budgetDate={validBudgetDate}";

            //Act
            var response = await HttpClient.PostAsync(requestUri, null);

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
