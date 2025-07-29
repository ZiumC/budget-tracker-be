using BudgetTracker.Configurations;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;

namespace BudgetTracker.Tests.FunctionalTests.Statistics
{
    public class GetStatisticsTests : IntegrationTestBase
    {
        public GetStatisticsTests(WebApplicationFactory<Program> factory) : base(factory) { }

        [Fact]
        public async Task Should_ReturnOk_WhenIncomeStatsExists()
        {
            //Arrange 
            Guid guid = DbSeed.Budget.Jan;
            string requestUri = $"/api/Statistics/budget/{guid}/incomes";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            var responseStatistics = await response.GetStatisticsDtoAsync();

            responseStatistics?.ElementAt(0).Key.ToString().Should().Be("Wypłata");
            responseStatistics?.ElementAt(0).Value.Should().Be(2355m);
            responseStatistics?.ElementAt(1).Key.ToString().Should().Be("Oszczędności");
            responseStatistics?.ElementAt(1).Value.Should().Be(2055m);
            responseStatistics?.ElementAt(2).Key.ToString().Should().Be("Not assigned");
            responseStatistics?.ElementAt(2).Value.Should().Be(121.22m);
        }

        [Fact]
        public async Task Should_ReturnSuccess_WhenIncomeWasAssignedToNotAssignedIncome()
        {
            //Arrange 
            Guid surplusGuid = DbSeed.Income.Surplus;
            string putSurplusUri = $"/api/Incomes/{surplusGuid}";
            var putBody = new PostIncomeDto
            {
                Name = "Nadwyżka",
                Wage = 121.22m,
                Savings = 0,
                IsSurplus = true,
                IdIncomeCategory = DbSeed.IncomeCategory.Savings,
                AssignmentComment = "a"
            };

            Guid budgetGuid = DbSeed.Budget.Jan;
            string getStatisticsUri = $"/api/Statistics/budget/{budgetGuid}/incomes";

            //Act 
            var putResponse = await Client.PutAsJsonAsync(putSurplusUri, putBody);
            var getResponse = await Client.GetAsync(getStatisticsUri);

            //Assert
            putResponse.Should().NotBeNull();
            putResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            getResponse.Should().NotBeNull();
            var responseStatistics = await getResponse.GetStatisticsDtoAsync();
            responseStatistics?.Keys.Should().HaveCount(2);
            responseStatistics?.Values.Should().HaveCount(2);
            responseStatistics?.ElementAt(0).Key.ToString().Should().Be("Wypłata");
            responseStatistics?.ElementAt(0).Value.Should().Be(2355m);
            responseStatistics?.ElementAt(1).Key.ToString().Should().Be("Oszczędności");
            responseStatistics?.ElementAt(1).Value.Should().Be(2176.22m);

        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenIncomeStatsNotExists()
        {
            //Arrange 
            Guid guid = DbSeed.Budget.Feb;
            string requestUri = $"/api/Statistics/budget/{guid}/incomes";

            //Act
            var response = await Client.GetAsync(requestUri);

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
        public async Task Should_ReturnBadRequest_WhenGuidIsInvalidForIncomeStats()
        {
            //Arrange 
            string guid = "AAAAAAAA";
            string requestUri = $"/api/Statistics/budget/{guid}/incomes";

            //Act
            var response = await Client.GetAsync(requestUri);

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
        public async Task Should_ReturnOk_WhenPaymentStatsExists()
        {
        }

        [Fact]
        public async Task Should_ReturnSuccess_WhenCategoryWasAssignedToNotAssignedPayment()
        {
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenPaymentStatsNotFound()
        {
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenGuidIsInvalidForPaymentStats()
        {
        }
    }
}
