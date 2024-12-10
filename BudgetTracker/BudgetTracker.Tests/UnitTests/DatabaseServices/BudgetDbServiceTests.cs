using BudgetTracker.Services.DatabaseServices.IncomeService;
using BudgetTracker.Tests.DbContexts;
using BudgetTracker.Tests.Utils.Seed.DatabaseModelSeed;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Seed;
using BudgetTracker.Services.DatabaseServices.BudgetService;
using FluentAssertions;

namespace BudgetTracker.Tests.UnitTests.DatabaseServices
{
    public class BudgetDbServiceTests
    {
        [Fact]
        public async Task GetBudgetAsync_ReturnsBudget()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN);

            //Act
            var result = await budgetDbService
                .GetBudgetAsync(janBudgetGuid);

            //Assert
            result.Should().NotBeNull();
            result?.Id.Should().Be(janBudgetGuid);
            result?.Name.Should().NotBeNullOrEmpty();
            result?.DateStart.Should().NotBe(null);
            result?.DateEnd.Should().NotBe(null);
        }

        [Fact]
        public async Task GetBudgetAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await budgetDbService
                .GetBudgetAsync(randomGuid);

            //Assert
            result.Should().BeNull();
        }
    }
}
