using BudgetTracker.Configurations;
using BudgetTracker.Services.DatabaseServices;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;

namespace BudgetTracker.Tests.UnitTests.DatabaseServices
{
    public class PaginationDbServiceTests
    {
        [Fact]
        public async Task GetBudgetIncomesCountAsync_ReturnsAllJanIncomesCount()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationDbService = new PaginationDbService(await dbContext);
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;

            //Act
            var result = await paginationDbService
                .GetBudgetIncomesCountAsync(
                    janBudgetGuid,
                    null,
                    null);

            //Assert
            result.Should().Be(3);
        }

        [Fact]
        public async Task GetBudgetIncomesCountAsync_ReturnsIncomesCountFrom10thOfJan()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationDbService = new PaginationDbService(await dbContext);
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            DateTime fromDate = DateTime.Parse("11/01/2025");

            //Act
            var result = await paginationDbService
                .GetBudgetIncomesCountAsync(
                    janBudgetGuid,
                    fromDate,
                    null);

            //Assert
            result.Should().Be(1);
        }

        [Fact]
        public async Task GetBudgetPAymentsCountAsync_ReturnsAllJanPaymentsCount()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationDbService = new PaginationDbService(await dbContext);
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;

            //Act
            var result = await paginationDbService
                .GetBudgetPaymentsCountAsync(
                    janBudgetGuid,
                    null,
                    null);

            //Assert
            result.Should().Be(2);
        }

        [Fact]
        public async Task GetBudgetPaymentsCountAsync_ReturnsPaymentsCountTo12thOfJan()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationDbService = new PaginationDbService(await dbContext);
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            DateTime toDate = DateTime.Parse("12/01/2025");

            //Act
            var result = await paginationDbService
                .GetBudgetPaymentsCountAsync(
                    janBudgetGuid,
                    null,
                    toDate);

            //Assert
            result.Should().Be(1);
        }

        [Fact]
        public async Task GetBudgetPAymentsCountAsync_ReturnsAllJanPlannedPaymentsCount()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationDbService = new PaginationDbService(await dbContext);
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;

            //Act
            var result = await paginationDbService
                .GetBudgetPlannedPaymentsCountAsync(
                    janBudgetGuid,
                    null,
                    null);

            //Assert
            result.Should().Be(3);
        }

        [Fact]
        public async Task GetBudgetPaymentsCountAsync_ReturnsPlannedPaymentsCountTo2ndOfJan()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationDbService = new PaginationDbService(await dbContext);
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            DateTime toDate = DateTime.Parse("02/01/2025");

            //Act
            var result = await paginationDbService
                .GetBudgetPlannedPaymentsCountAsync(
                    janBudgetGuid,
                    null,
                    toDate);

            //Assert
            result.Should().Be(2);
        }
    }
}
