using BudgetTracker.Configurations;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Repositories;
using BudgetTracker.Services.AppServices;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;

namespace BudgetTracker.Tests.UnitTests.AppServices
{
    public class StatisticsAppServiceTests
    {
        [Fact]
        public async Task GetBudgetIncomeStatisticsAsync_ShouldReturnSuccess()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext));
            Guid guid = DbSeed.Budget.Jan;

            //Act
            var result = await statisticsAppService
                .GetBudgetIncomeStatisticsAsync(guid);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result?.Keys.Should().HaveCount(3);
            result.Result?.Values.Should().HaveCount(3);
            result.Result?.ElementAt(0).Key.Should().BeSameAs("Wypłata");
            result.Result?.ElementAt(0).Value.Should().Be(2355m);
            result.Result?.ElementAt(1).Key.Should().BeSameAs("Oszczędności");
            result.Result?.ElementAt(1).Value.Should().Be(2055m);
            result.Result?.ElementAt(2).Key.Should().BeSameAs("Not assigned");
            result.Result?.ElementAt(2).Value.Should().Be(121.22m);
        }

        [Fact]
        public async Task GetBudgetIncomeStatisticsAsync_ShouldReturnNotFoundWhenBudgetIncomesNotExist()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext));
            Guid guid = DbSeed.Budget.Feb;

            //Act
            var result = await statisticsAppService
                .GetBudgetIncomeStatisticsAsync(guid);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task GetBudgetIncomeStatisticsAsync_ShouldReturnNotFound()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext));
            Guid guid = Guid.NewGuid();

            //Act
            var result = await statisticsAppService
                .GetBudgetIncomeStatisticsAsync(guid);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }
    }
}
