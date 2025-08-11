using BudgetTracker.Configurations;
using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Repositories;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;

namespace BudgetTracker.Tests.UnitTests.DatabaseServices
{
    public class BudgetRepositoryTests
    {
        [Fact]
        public async Task GetBudgetEntityAsync_ReturnsBudget()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetRepository = new BudgetRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;

            //Act
            var result = await budgetRepository
                .GetBudgetEntityAsync(janBudgetGuid);

            //Assert
            result.Should().NotBeNull();
            result?.Id.Should().Be(janBudgetGuid);
            result?.Name.Should().NotBeNullOrEmpty();
            result?.DateStart.Should().NotBe(null);
            result?.DateEnd.Should().NotBe(null);
        }

        [Fact]
        public async Task GetBudgetEntityAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetRepository = new BudgetRepository(dbContext);
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await budgetRepository
                .GetBudgetEntityAsync(randomGuid);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetBudgetEntitiesAsync_ReturnsBudgetsStartsFromFeb()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetRepository = new BudgetRepository(dbContext);
            DateTime fromDate = DateTime.Parse("01.02.2025"); //dd.MM.yyyy

            //Act
            var result = await budgetRepository
                .GetBudgetEntitiesAsync(fromDate, null, null, null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(1);
            result?.ElementAt(0)?.Id.Should().NotBeEmpty();
            result?.ElementAt(0)?.Name.Should().Be("February");
            result?.ElementAt(0)?.DateStart.Should().NotBe(null);
            result?.ElementAt(0)?.DateEnd.Should().NotBe(null);
        }

        [Fact]
        public async Task GetBudgetEntitiesAsync_ReturnsBudgetsEndsToJan()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetRepository = new BudgetRepository(dbContext);
            DateTime toDate = DateTime.Parse("01.01.2025"); //dd.MM.yyyy

            //Act
            var result = await budgetRepository
                .GetBudgetEntitiesAsync(null, toDate, null, null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(1);
            result?.ElementAt(0)?.Id.Should().NotBeEmpty();
            result?.ElementAt(0)?.Name.Should().Be("January");
            result?.ElementAt(0)?.DateStart.Should().NotBe(null);
            result?.ElementAt(0)?.DateEnd.Should().NotBe(null);
        }

        [Fact]
        public async Task GetBudgetEntitiesAsync_ReturnsBudgetsAscOrder()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetRepository = new BudgetRepository(dbContext);
            string orderBy = "DateStart";
            string order = "ASC";

            //Act
            var result = await budgetRepository
                .GetBudgetEntitiesAsync(null, null, orderBy, order);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().BeGreaterThanOrEqualTo(2);
            result?.ElementAt(0).Id.Should().NotBeEmpty();
            result?.ElementAt(0).Name.Should().Be("January");
            result?.ElementAt(1).Id.Should().NotBeEmpty();
            result?.ElementAt(1).Name.Should().Be("February");
        }

        [Fact]
        public async Task GetBudgetEntitiesAsync_ReturnsBudgetsDescOrder()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetRepository = new BudgetRepository(dbContext);
            string orderBy = "DateStart";

            //Act
            var result = await budgetRepository
                .GetBudgetEntitiesAsync(null, null, orderBy, null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().BeGreaterThanOrEqualTo(2);
            result?.ElementAt(0).Id.Should().NotBeEmpty();
            result?.ElementAt(0).Name.Should().Be("February");
            result?.ElementAt(1).Id.Should().NotBeEmpty();
            result?.ElementAt(1).Name.Should().Be("January");
        }

        [Fact]
        public async Task GetBudgetEntitiesAsync_ReturnsBudgetsOnSecondPage()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetRepository = new BudgetRepository(dbContext);
            int page = 2;
            int pageSize = 1;

            //Act
            var result = await budgetRepository
                .GetBudgetEntitiesAsync(page, pageSize, null, null, null, null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().BeGreaterThanOrEqualTo(1);
            result?.ElementAt(0)?.Id.Should().NotBeEmpty();
            result?.ElementAt(0)?.Name.Should().BeSameAs("February");
            result?.ElementAt(0)?.DateStart.Should().NotBe(null);
            result?.ElementAt(0)?.DateEnd.Should().NotBe(null);
        }

        [Fact]
        public async Task CreateBudgetEntityAsync_ReturnsCreatedBudgetGuid()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetRepository = new BudgetRepository(dbContext);
            var budgetData = new BudgetModel
            {
                Name = "Test",
                DateStart = DateTime.Parse("01.01.2020"),
                DateEnd = DateTime.Parse("31.01.2020"),
            };

            //Act
            var result = await budgetRepository
                .CreateBudgetEntityAsync(budgetData);

            //Assert
            result.Should().NotBeEmpty();
        }

        [Fact]
        public async Task UpdateBudgetEntityAsync_ReturnsTrue()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetRepository = new BudgetRepository(dbContext);
            var budgetData = new BudgetModel
            {
                Name = "Test",
                DateStart = DateTime.Parse("01.02.2020"),
                DateEnd = DateTime.Parse("28.02.2020"),
            };

            //Act
            var result = await budgetRepository
                .UpdateBudgetEntityDataAsync(budgetData);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task GetBudgetsCountAsync_ReturnsBudgetsCount()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetRepository = new BudgetRepository(dbContext);

            //Act
            var result = await budgetRepository.GetBudgetsCountAsync();

            //Assert
            result.Should().NotBe(null);
            result.Should().NotBe(0);
            result.Should().Be(2);
        }

        [Fact]
        public async Task GetBudgetIncomeWageSumAsync_ShouldReturnSum()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetRepository = new BudgetRepository(dbContext);
            Guid guid = DbSeed.Budget.Jan;

            //Act
            var result = await budgetRepository
                .GetBudgetIncomeWageSumAsync(guid);

            //Assert
            result.Should().Be(4531.22m);
        }

        [Fact]
        public async Task GetBudgetIncomeSavingsSumAsync_ShouldReturnSum()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetRepository = new BudgetRepository(dbContext);
            Guid guid = DbSeed.Budget.Jan;

            //Act
            var result = await budgetRepository
                .GetBudgetIncomeSavingsSumAsync(guid);

            //Assert
            result.Should().Be(123.00m);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentEstimatedSumAsync_ShouldReturnSum()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetRepository = new BudgetRepository(dbContext);
            Guid guid = DbSeed.Budget.Jan;

            //Act
            var result = await budgetRepository
                .GetBudgetPlannedPaymentEstimatedSumAsync(guid);

            //Assert
            result.Should().Be(1377.01m);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentRealPriceSumAsync_ShouldReturnSum()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetRepository = new BudgetRepository(dbContext);
            Guid guid = DbSeed.Budget.Jan;

            //Act
            var result = await budgetRepository
                .GetBudgetPlannedPaymentRealPriceSumAsync(guid);

            //Assert
            result.Should().Be(962.01m);
        }

        [Fact]
        public async Task GetBudgetRegularPaymentPriceSumAsync_ShouldReturnSum()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetRepository = new BudgetRepository(dbContext);
            Guid guid = DbSeed.Budget.Jan;

            //Act
            var result = await budgetRepository
                .GetBudgetRegularPaymentPriceSumAsync(guid);

            //Assert
            result.Should().Be(675.22m);
        }

        [Fact]
        public async Task GetBudgetRegularPaymentRefundSumAsync_ShouldReturnSum()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetRepository = new BudgetRepository(dbContext);
            Guid guid = DbSeed.Budget.Jan;

            //Act
            var result = await budgetRepository
                .GetBudgetRegularPaymentRefundSumAsync(guid);

            //Assert
            result.Should().Be(151.02m);
        }
    }
}
