using BudgetTracker.Tests.DbContexts;
using BudgetTracker.Tests.Utils.Seed.DatabaseModelSeed;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Services.DatabaseServices.IncomeService;
using FluentAssertions;

namespace BudgetTracker.Tests.UnitTests.DatabaseServices
{
    public class IncomeDbServiceTest
    {
        [Fact]
        public async Task GetIncomeAsync_ReturnsIncome()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeDbService = new IncomeDbService(await dbContext);
            Guid incomeGuid = SeedStaticValues.IncomesGuid
                .GetValueOrDefault(IncomeSeed.Type.SURPLUS);

            //Act
            var result = await incomeDbService
                .GetIncomeAsync(incomeGuid);

            //Assert
            result.Should().NotBeNull();
            result?.IdBudget.Should().NotBeEmpty();
            result?.Name.Should().NotBeNullOrEmpty();
            result?.Wage.Should().Be(121.22m);
            result?.DateUpdated.Should().NotBe(null);
            result?.IsSurplus.Should().BeTrue();
        }

        [Fact]
        public async Task GetIncomeAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeDbService = new IncomeDbService(await dbContext);
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await incomeDbService
                .GetIncomeAsync(randomGuid);

            //Assert
            result.Should().BeNull();
        }
    }
}
