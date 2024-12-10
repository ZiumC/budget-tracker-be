
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils.Extensions;
using BudgetTracker.Tests.Utils;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using System.Net;
using BudgetTracker.Tests.Utils.Seed;

namespace BudgetTracker.Tests.FunctionalTests.Budget
{
    public class GetBudgetTests : BaseFunctionalTest
    {
        public GetBudgetTests(FunctionalTestWebAppFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Should_ReturnUnprocessableEntity_WhenBudgetGuidIsInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string invalidGuid = "AAAAAAAaaaaa11111";
            string requestUri = $"{host}/api/Budgets/{invalidGuid}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unprocessable Entity");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status422UnprocessableEntity);
            responseProblem?.Message.Should().Be("Invalid guid");
        }

        [Fact]
        public async Task Should_ReturnNotfound_WhenBudgetGuidIsValid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string randomGuid = Guid.NewGuid().ToString();
            string requestUri = $"{host}/api/Budgets/{randomGuid}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
        public async Task Should_ReturnOk_WhenBudgetGuidIsValid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string febBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.FEB)
                .ToString();
            string requestUri = $"{host}/api/Budgets/{febBudgetGuid}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var responseBudget = await response.GetBudgetDtoAsync();
            responseBudget.Should().NotBeNull();
            responseBudget?.Id.Should().NotBeEmpty();
            responseBudget?.Name.Should().NotBeNullOrEmpty();
            responseBudget?.DateStart.Should().NotBe(null);
            responseBudget?.DateEnd.Should().NotBe(null);
        }

        [Fact]
        public async Task Should_ReturnUnprocessableEntity_WhenQueryIsInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            int page = 0;
            int pageSize = -1;
            string requestUri = $"{host}/api/Budgets?page={page}&pageSize={pageSize}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unprocessable Entity");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status422UnprocessableEntity);
            responseProblem?.Message.Should().Be("Invalid query");
        }

        [Fact]
        public async Task Should_ReturnNotfound_WhenQueryIsValid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            int page = 3;
            int pageSize = 1;
            string requestUri = $"{host}/api/Budgets?page={page}&pageSize={pageSize}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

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
        public async Task Should_ReturnOk_WhenQueryIsValid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            int page = 1;
            int pageSize = 12;
            string requestUri = $"{host}/api/Budgets?page={page}&pageSize={pageSize}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var responseBudget = await response.GetBudgetsDtoAsync();
            response.Should().NotBeNull();
            responseBudget?.Count().Should().Be(2);
        }
    }
}
