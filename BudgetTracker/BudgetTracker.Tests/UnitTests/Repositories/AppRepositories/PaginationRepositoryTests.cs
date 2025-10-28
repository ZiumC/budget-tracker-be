using BudgetTracker.Configurations;
using BudgetTracker.Repositories;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;

namespace BudgetTracker.Tests.UnitTests.Repositories.AppRepositories
{
    public class paginationRepositoryTests
    {
        [Fact]
        public async Task GetBudgetIncomesCountAsync_ReturnsAllJanIncomesCount()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paginationRepository = new PaginationRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;

            //Act
            var result = await paginationRepository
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
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paginationRepository = new PaginationRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            DateTime fromDate = DateTime.Parse("11/01/2025");

            //Act
            var result = await paginationRepository
                .GetBudgetIncomesCountAsync(
                    janBudgetGuid,
                    fromDate,
                    null);

            //Assert
            result.Should().Be(1);
        }

        [Fact]
        public async Task GetBudgetPaymentsCountAsync_ReturnsAllJanPaymentsCount()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paginationRepository = new PaginationRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;

            //Act
            var result = await paginationRepository
                .GetBudgetPaymentsCountAsync(
                    janBudgetGuid,
                    null,
                    null);

            //Assert
            result.Should().Be(3);
        }

        [Fact]
        public async Task GetBudgetPaymentsCountAsync_ReturnsPaymentsCountTo12thOfJan()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paginationRepository = new PaginationRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            DateTime toDate = DateTime.Parse("12/01/2025");

            //Act
            var result = await paginationRepository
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
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paginationRepository = new PaginationRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;

            //Act
            var result = await paginationRepository
                .GetBudgetPlannedPaymentsCountAsync(
                    janBudgetGuid,
                    null,
                    null);

            //Assert
            result.Should().Be(4);
        }

        [Fact]
        public async Task GetBudgetPaymentsCountAsync_ReturnsPlannedPaymentsCountTo2ndOfJan()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paginationRepository = new PaginationRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            DateTime toDate = DateTime.Parse("02/01/2025");

            //Act
            var result = await paginationRepository
                .GetBudgetPlannedPaymentsCountAsync(
                    janBudgetGuid,
                    null,
                    toDate);

            //Assert
            result.Should().Be(2);
        }

        [Fact]
        public async Task GetBudgetIncomesCountAsync_ReturnsJanIncomesCount()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paginationRepository = new PaginationRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;

            //Act
            var paymentsCount = await paginationRepository
                .GetBudgetIncomesCountAsync(janBudgetGuid, null, null);

            paymentsCount.Should().Be(3);
        }

        [Fact]
        public async Task GetBudgetIncomesCountAsync_ReturnsJanIncomesFromDateCount()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paginationRepository = new PaginationRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            DateTime fromDate = DateTime.Parse("10/01/2025");

            //Act
            var paymentsCount = await paginationRepository
                .GetBudgetIncomesCountAsync(janBudgetGuid, fromDate, null);

            paymentsCount.Should().Be(2);
        }

        [Fact]
        public async Task GetBudgetIncomesCountAsync_ReturnsJanIncomestsToDateCount()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paginationRepository = new PaginationRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            DateTime toDate = DateTime.Parse("09/01/2025");

            //Act
            var incomesCount = await paginationRepository
                .GetBudgetIncomesCountAsync(janBudgetGuid, null, toDate);

            incomesCount.Should().Be(1);
        }

        [Fact]
        public async Task GetBudgetIncomesCountAsync_ReturnsFebIncomesCount()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paginationRepository = new PaginationRepository(dbContext);
            Guid febBudgetGuid = DbSeed.Budget.Feb;

            //Act
            var paymentsCount = await paginationRepository
                .GetBudgetIncomesCountAsync(febBudgetGuid, null, null);

            paymentsCount.Should().Be(0);
        }

        [Fact]
        public async Task GetBudgetPaymentsCountAsync_ReturnsJanPaymentsCount()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paginationRepository = new PaginationRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;

            //Act
            var paymentsCount = await paginationRepository
                .GetBudgetPaymentsCountAsync(janBudgetGuid, null, null);

            //Assert
            paymentsCount.Should().Be(3);
        }

        [Fact]
        public async Task GetBudgetPaymentsCountAsync_ReturnsJanPaymentsFromDateCount()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paginationRepository = new PaginationRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            DateTime fromDate = DateTime.Parse("13/01/2025");

            //Act
            var paymentsCount = await paginationRepository
                .GetBudgetPaymentsCountAsync(janBudgetGuid, fromDate, null);

            //Assert
            paymentsCount.Should().Be(2);
        }

        [Fact]
        public async Task GetBudgetPaymentsCountAsync_ReturnsJanPaymentsToDateCount()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paginationRepository = new PaginationRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            DateTime toDate = DateTime.Parse("12/01/2025");

            //Act
            var paymentsCount = await paginationRepository
                .GetBudgetPaymentsCountAsync(janBudgetGuid, null, toDate);

            //Assert
            paymentsCount.Should().Be(1);
        }

        [Fact]
        public async Task GetBudgetPaymentsCountAsync_ReturnsFebPaymentsCount()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paginationRepository = new PaginationRepository(dbContext);
            Guid febBudgetGuid = DbSeed.Budget.Feb;

            //Act
            var paymentsCount = await paginationRepository
                .GetBudgetPaymentsCountAsync(febBudgetGuid, null, null);

            //Assert
            paymentsCount.Should().Be(0);
        }

        [Fact]
        public async Task GetNeedsCategoriesCountAsync_ReturnsCategoriesCount()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paginationRepository = new PaginationRepository(dbContext);

            //Act
            var categoriesCount = await paginationRepository
                .GetNeedsCategoriesCountAsync();

            //Assert
            categoriesCount.Should().Be(3);
        }

        [Fact]
        public async Task GetWantsCategoriesCountAsync_ReturnsCategoriesCount()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paginationRepository = new PaginationRepository(dbContext);

            //Act
            var categoriesCount = await paginationRepository
                .GetWantsCategoriesCountAsync();

            //Assert
            categoriesCount.Should().Be(1);
        }

        [Fact]
        public async Task GetSavingsCategoriesCountAsync_ReturnsCategoriesCount()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paginationRepository = new PaginationRepository(dbContext);

            //Act
            var categoriesCount = await paginationRepository
                .GetSavingsCategoriesCountAsync();

            //Assert
            categoriesCount.Should().Be(1);
        }

        [Fact]
        public async Task GetIncomeCategoriesCountAsync_ReturnsCategoriesCount()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paginationRepository = new PaginationRepository(dbContext);

            //Act
            var categoriesCount = await paginationRepository
                .GetIncomeCategoriesCountAsync();

            //Assert
            categoriesCount.Should().Be(2);
        }
    }
}
