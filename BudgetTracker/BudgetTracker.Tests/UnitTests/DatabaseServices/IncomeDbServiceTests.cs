using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Services.DatabaseServices;
using BudgetTracker.Tests.DbContexts;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Seed;
using BudgetTracker.Tests.Utils.Seed.DatabaseModelSeed;
using FluentAssertions;

namespace BudgetTracker.Tests.UnitTests.DatabaseServices
{
    public class IncomeDbServiceTests
    {
        [Fact]
        public async Task GetBudgetIncomeEntitiesAsync_ReturnsOneJanIncome()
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
                .GetBudgetIncomeEntitiesAsync(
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
        public async Task GetBudgetIncomeEntitiesAsync_ReturnsAllJanIncome()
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
                .GetBudgetIncomeEntitiesAsync(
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
        public async Task GetBudgetIncomeEntitiesAsync_ReturnsEmptyJanIncome()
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
                .GetBudgetIncomeEntitiesAsync(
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
        public async Task GetBudgetIncomeEntitiesAsync_ReturnsFebIncome()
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
                .GetBudgetIncomeEntitiesAsync(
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
        public async Task GetIncomeEntityAsync_ReturnIncome()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeDbService = new IncomeDbService(await dbContext);
            Guid incomeGuid = SeedStaticValues.IncomesGuid
                .GetValueOrDefault(IncomeSeed.Type.SURPLUS);

            //Act
            var result = await incomeDbService
                .GetIncomeEntityAsync(incomeGuid);

            //Assert
            result.Should().NotBeNull();
            result?.IdBudget.Should().NotBeEmpty();
            result?.Name.Should().NotBeNullOrEmpty();
            result?.Wage.Should().Be(121.22m);
            result?.DateUpdated.Should().NotBe(null);
            result?.IsSurplus.Should().BeTrue();
        }

        [Fact]
        public async Task GetIncomeEntityAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeDbService = new IncomeDbService(await dbContext);
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await incomeDbService
                .GetIncomeEntityAsync(randomGuid);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetBudgetIncomeEntitiesAsync_ReturnsIncomesOrderByDescending()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeDbService = new IncomeDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN);
            int page = 1;
            int pageSize = 12;
            string orderDesc = "DESC";

            //Act
            var result = await incomeDbService
                .GetBudgetIncomeEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null,
                    orderDesc);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(3);
            result?.ElementAt(0).Name.Should().Be("Oszczednosci");
            result?.ElementAt(1).Name.Should().Be("Wypłata");
            result?.ElementAt(2).Name.Should().Be("Nadwyżka");
        }

        [Fact]
        public async Task GetBudgetIncomeEntitiesAsync_ReturnsIncomesOrderByAscending()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeDbService = new IncomeDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN);
            int page = 1;
            int pageSize = 12;
            string orderAsc = "ASC";

            //Act
            var result = await incomeDbService
                .GetBudgetIncomeEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null,
                    orderAsc);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(3);
            result?.ElementAt(0).Name.Should().Be("Nadwyżka");
            result?.ElementAt(1).Name.Should().Be("Oszczednosci");
            result?.ElementAt(2).Name.Should().Be("Wypłata");
        }

        [Fact]
        public async Task GetBudgetIncomeEntitiesAsync_ReturnsIncomesFrom10thOfJan()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeDbService = new IncomeDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN);
            int page = 0;
            int pageSize = 12;
            DateTime fromDate = DateTime.Parse("10/01/2024");

            //Act
            var result = await incomeDbService
                .GetBudgetIncomeEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    fromDate,
                    null,
                    null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(2);
        }

        [Fact]
        public async Task GetBudgetIncomeEntitiesAsync_ReturnsIncomesTo29OfDec()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeDbService = new IncomeDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN);
            int page = 0;
            int pageSize = 12;
            DateTime toDate = DateTime.Parse("29/12/2023");

            //Act
            var result = await incomeDbService
                .GetBudgetIncomeEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    toDate,
                    null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(1);
        }

        [Fact]
        public async Task GetBudgetIncomeEntitiesAsync_ReturnsBetween29OfDecAnd10OfJan()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeDbService = new IncomeDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN);
            int page = 1;
            int pageSize = 12;
            DateTime fromDate = DateTime.Parse("29/12/2023");
            DateTime toDate = DateTime.Parse("10/01/2024");

            //Act
            var result = await incomeDbService
                .GetBudgetIncomeEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    fromDate,
                    toDate,
                    null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(3);
        }

        [Fact]
        public async Task CreateBudgetIncomeAsync_ReturnsCreatedIncomeGuid()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeDbService = new IncomeDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN);
            var incomeEntity = new Income
            {
                Name = "test",
                DateUpdated = DateTime.Now,
                Wage = 2,
                IsSurplus = false,
                IdBudget = janBudgetGuid
            };

            //Act
            var result = await incomeDbService
                .CreateBudgetIncomeEntityAsync(
                    incomeEntity);

            //Assert
            result.Should().NotBeEmpty();
        }

        [Fact]
        public async Task UpdateIncomeAsync_ReturnsSuccess()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeDbService = new IncomeDbService(await dbContext);
            var incomeEntity = new Income
            {
                Name = "aaaaaaaaaa",
                Wage = 133.00m,
                IsSurplus = false
            };

            //Act
            var result = await incomeDbService
                .UpdateIncomeEntityDataAsync(incomeEntity);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task DeleteIncomeAsync_ReturnsSuccess()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeDbService = new IncomeDbService(await dbContext);
            Guid savingIncomeGuid = SeedStaticValues.IncomesGuid
                .GetValueOrDefault(IncomeSeed.Type.SAVINGS);

            //Act
            var incomeEntity = await incomeDbService
                .GetIncomeEntityAsync(savingIncomeGuid);
            var result = await incomeDbService
                .DeleteIncomeEntityAsync(incomeEntity);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task GetBudgetIncomesCountAsync_ReturnsJanIncomesCount()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeDbService = new IncomeDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN);

            //Act
            var paymentsCount = await incomeDbService
                .GetBudgetIncomesCountAsync(janBudgetGuid, null, null);

            paymentsCount.Should().Be(3);
        }

        [Fact]
        public async Task GetBudgetIncomesCountAsync_ReturnsJanIncomesFromDateCount()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeDbService = new IncomeDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN);
            DateTime fromDate = DateTime.Parse("10/01/2024");

            //Act
            var paymentsCount = await incomeDbService
                .GetBudgetIncomesCountAsync(janBudgetGuid, fromDate, null);

            paymentsCount.Should().Be(2);
        }

        [Fact]
        public async Task GetBudgetIncomesCountAsync_ReturnsJanIncomestsToDateCount()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeDbService = new IncomeDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN);
            DateTime toDate = DateTime.Parse("09/01/2024");

            //Act
            var paymentsCount = await incomeDbService
                .GetBudgetIncomesCountAsync(janBudgetGuid, null, toDate);

            paymentsCount.Should().Be(1);
        }

        [Fact]
        public async Task GetBudgetIncomesCountAsync_ReturnsFebIncomesCount()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeDbService = new IncomeDbService(await dbContext);
            Guid febBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.FEB);

            //Act
            var paymentsCount = await incomeDbService
                .GetBudgetIncomesCountAsync(febBudgetGuid, null, null);

            paymentsCount.Should().Be(0);
        }
    }
}
