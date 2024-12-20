using BudgetTracker.Tests.DbContexts;
using BudgetTracker.Tests.Utils.Seed.DatabaseModelSeed;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Services.DatabaseServices.IncomeService;
using FluentAssertions;
using BudgetTracker.Tests.Utils.Seed;

namespace BudgetTracker.Tests.UnitTests.DatabaseServices
{
    public class IncomeDbServiceTest
    {
        [Fact]
        public async Task GetBudgetIncomesAsync_ReturnsOneJanIncome()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeDbService = new IncomeDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid.
                GetValueOrDefault(BudgetSeed.Month.JAN);
            int page = 1;
            int pageSize = 1;

            //Act
            var result = await incomeDbService
                .GetBudgetIncomesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null,
                    null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().HaveCount(1);
            result?.FirstOrDefault()?.Id.Should().NotBeEmpty();
            result?.FirstOrDefault()?.Name.Should().NotBeNullOrEmpty();
            result?.FirstOrDefault()?.Wage.Should().Be(121.22m);
            result?.FirstOrDefault()?.IsSurplus.Should().BeTrue();
            result?.FirstOrDefault()?.IdBudget.Should().NotBeEmpty();
        }

        [Fact]
        public async Task GetBudgetIncomesAsync_ReturnsAllJanIncome()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeDbService = new IncomeDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid.
                GetValueOrDefault(BudgetSeed.Month.JAN);
            int page = 1;
            int pageSize = 10;

            //Act
            var result = await incomeDbService
                .GetBudgetIncomesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null,
                    null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().HaveCount(3);
        }

        [Fact]
        public async Task GetBudgetIncomesAsync_ReturnsEmptyJanIncome()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeDbService = new IncomeDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid.
                GetValueOrDefault(BudgetSeed.Month.JAN);
            int page = 4;
            int pageSize = 1;

            //Act
            var result = await incomeDbService
                .GetBudgetIncomesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null,
                    null);

            //Assert
            result.Should().BeNullOrEmpty();
            result.Should().HaveCount(0);
        }

        [Fact]
        public async Task GetBudgetIncomesAsync_ReturnsFebIncome()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeDbService = new IncomeDbService(await dbContext);
            Guid febBudgetGuid = SeedStaticValues.BudgetsGuid.
                GetValueOrDefault(BudgetSeed.Month.FEB);
            int page = 1;
            int pageSize = 10;

            //Act
            var result = await incomeDbService
                .GetBudgetIncomesAsync(
                    febBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null,
                    null);

            //Assert
            result.Should().BeNullOrEmpty();
            result.Should().HaveCount(0);
        }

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
    //need to create date range and order by tests!
}
