using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils.Extensions;
using BudgetTracker.Tests.Utils;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using System.Net;
using BudgetTracker.Tests.DbContexts;
using Microsoft.EntityFrameworkCore;
using BudgetTracker.DbContexts;
using BudgetTracker.Tests.Utils.Seed;

namespace BudgetTracker.Tests.FunctionalTests.Income
{
    public class GetIncomeTests : BaseFunctionalTest
    {
        public GetIncomeTests(FunctionalTestWebAppFactory factory) :
            base(factory)
        {
        }

        [Fact]
        public async Task Should_ReturnUnprocessableEntity_WhenBudgetGuidIsInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string invalidGuid = "AAAAAAAaaaaa11111";
            int page = 1;
            int pageSize = 10;
            string requestUri = $"{host}/api/Budgets/{invalidGuid}/incomes?page={page}&pageSize={pageSize}";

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
        public async Task Should_ReturnNotfound_WhenBudgetGuidInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string februaryGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.FEB)
                .ToString();
            int page = 1;
            int pageSize = 10;
            string requestUri = $"{host}/api/Budgets/{februaryGuid}/incomes?page={page}&pageSize={pageSize}";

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
        public async Task Should_ReturnIncomesDto_WhenBudgetGuidIsValid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string budgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            int page = 1;
            int pageSize = 10;
            string requestUri = $"{host}/api/Budgets/{budgetGuid}/incomes?page={page}&pageSize={pageSize}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var responseIncome = await response.GetIncomesDtoAsync();
            responseIncome.Should().NotBeNull();
            responseIncome?.Count().Should().Be(3);
        }


        [Fact]
        public async Task Should_ReturnUnprocessableEntity_WhenPageOrPageSizeAreWrong()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string budgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            int page = 0;
            int pageSize = -1;
            string requestUri = $"{host}/api/Budgets/{budgetGuid}/incomes?page={page}&pageSize={pageSize}";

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
    }
}
