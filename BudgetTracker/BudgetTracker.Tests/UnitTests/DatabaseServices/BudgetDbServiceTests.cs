using BudgetTracker.Services.DatabaseServices.BudgetService;
using BudgetTracker.Tests.DbContexts;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Seed;
using FluentAssertions;

namespace BudgetTracker.Tests.UnitTests.DatabaseServices
{
    public class BudgetDbServiceTests
    {
        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsOneJanPayment()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid.
                GetValueOrDefault(BudgetSeed.Month.JAN);
            int page = 1;
            int pageSize = 1;

            //Act
            var result = await budgetDbService
                .GetBudgetPaymentsAsync(
                    janBudgetGuid,
                    page,
                    pageSize);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().HaveCount(1);
            result?.FirstOrDefault()?.Name.Should().NotBeNullOrEmpty();
            result?.FirstOrDefault()?.Price.Should().Be(180.00m);
            result?.FirstOrDefault()?.Refund.Should().Be(95.00m);
            result?.FirstOrDefault()?.DateUpdated.Should().NotBe(null);
            result?.FirstOrDefault()?.IsPaid.Should().BeFalse();
            result?.FirstOrDefault()?.IdBudget.Should().NotBeEmpty();
        }

        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsAllJanPayments()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid.
                GetValueOrDefault(BudgetSeed.Month.JAN);
            int page = 1;
            int pageSize = 15;

            //Act
            var result = await budgetDbService
                .GetBudgetPaymentsAsync(
                    janBudgetGuid,
                    page,
                    pageSize);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsEmptyJanPayments()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid.
                GetValueOrDefault(BudgetSeed.Month.JAN);
            int page = 3;
            int pageSize = 1;

            //Act
            var result = await budgetDbService
                .GetBudgetPaymentsAsync(
                    janBudgetGuid,
                    page,
                    pageSize);

            //Assert
            result.Should().BeNullOrEmpty();
        }

        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsEmptyFebPayments()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            Guid febBudgetGuid = SeedStaticValues.BudgetsGuid.
                GetValueOrDefault(BudgetSeed.Month.FEB);
            int page = 1;
            int pageSize = 15;

            //Act
            var result = await budgetDbService
                .GetBudgetPaymentsAsync(
                    febBudgetGuid,
                    page,
                    pageSize);

            //Assert
            result.Should().BeNullOrEmpty();
        }

        [Fact]
        public async Task GetBudgetIncomesAsync_ReturnsOneJanIncome()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid.
                GetValueOrDefault(BudgetSeed.Month.JAN);
            int page = 1;
            int pageSize = 1;

            //Act
            var result = await budgetDbService
                .GetBudgetIncomesAsync(
                    janBudgetGuid,
                    page,
                    pageSize);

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
            var budgetDbService = new BudgetDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid.
                GetValueOrDefault(BudgetSeed.Month.JAN);
            int page = 1;
            int pageSize = 10;

            //Act
            var result = await budgetDbService
                .GetBudgetIncomesAsync(
                    janBudgetGuid,
                    page,
                    pageSize);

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
            var budgetDbService = new BudgetDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid.
                GetValueOrDefault(BudgetSeed.Month.JAN);
            int page = 4;
            int pageSize = 1;

            //Act
            var result = await budgetDbService
                .GetBudgetIncomesAsync(
                    janBudgetGuid,
                    page,
                    pageSize);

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
            var budgetDbService = new BudgetDbService(await dbContext);
            Guid febBudgetGuid = SeedStaticValues.BudgetsGuid.
                GetValueOrDefault(BudgetSeed.Month.FEB);
            int page = 1;
            int pageSize = 10;

            //Act
            var result = await budgetDbService
                .GetBudgetIncomesAsync(
                    febBudgetGuid,
                    page,
                    pageSize);

            //Assert
            result.Should().BeNullOrEmpty();
            result.Should().HaveCount(0);
        }
    }
}
