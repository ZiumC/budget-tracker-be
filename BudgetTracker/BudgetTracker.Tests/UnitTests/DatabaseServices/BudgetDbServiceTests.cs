using BudgetTracker.Tests.DbContexts;
using BudgetTracker.Tests.Utils.Seed;
using BudgetTracker.Tests.Utils;
using FluentAssertions;
using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Services.DatabaseServices;

namespace BudgetTracker.Tests.UnitTests.DatabaseServices
{
    public class BudgetDbServiceTests
    {
        [Fact]
        public async Task GetBudgetEntityAsync_ReturnsBudget()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN);

            //Act
            var result = await budgetDbService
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
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await budgetDbService
                .GetBudgetEntityAsync(randomGuid);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetBudgetEntitiesAsync_ReturnsBudgetsStartsFromFeb()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            DateTime fromDate = DateTime.Parse("02.01.2024"); //dd.MM.yyyy

            //Act
            var result = await budgetDbService
                .GetBudgetEntitiesAsync(fromDate, null, null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().BeGreaterThanOrEqualTo(1);
            result?.ElementAt(0)?.Id.Should().NotBeEmpty();
            result?.ElementAt(0)?.Name.Should().Be("February");
            result?.ElementAt(0)?.DateStart.Should().NotBe(null);
            result?.ElementAt(0)?.DateEnd.Should().NotBe(null);
        }

        [Fact]
        public async Task GetBudgetEntitiesAsync_ReturnsBudgetsEndsToJan()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            DateTime toDate = DateTime.Parse("01.01.2024"); //dd.MM.yyyy

            //Act
            var result = await budgetDbService
                .GetBudgetEntitiesAsync(null, toDate, null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().BeGreaterThanOrEqualTo(1);
            result?.ElementAt(0)?.Id.Should().NotBeEmpty();
            result?.ElementAt(0)?.Name.Should().Be("January");
            result?.ElementAt(0)?.DateStart.Should().NotBe(null);
            result?.ElementAt(0)?.DateEnd.Should().NotBe(null);
        }

        [Fact]
        public async Task GetBudgetEntitiesAsync_ReturnsBudgetsAscOrder()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            string ascOrder = "ASC";

            //Act
            var result = await budgetDbService
                .GetBudgetEntitiesAsync(null, null, ascOrder);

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
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            string ascOrder = "DESC";

            //Act
            var result = await budgetDbService
                .GetBudgetEntitiesAsync(null, null, ascOrder);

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
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            int page = 2;
            int pageSize = 1;

            //Act
            var result = await budgetDbService
                .GetBudgetEntitiesAsync(page, pageSize, null, null, null);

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
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            var budgetData = new Budget
            {
                Name = "Test",
                DateStart = DateTime.Parse("01.01.2020"),
                DateEnd = DateTime.Parse("31.01.2020"),
            };

            //Act
            var result = await budgetDbService
                .CreateBudgetEntityAsync(budgetData);

            //Assert
            result.Should().NotBeEmpty();
        }

        [Fact]
        public async Task UpdateBudgetEntityAsync_ReturnsTrue() 
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            var budgetData = new Budget
            {
                Name = "Test",
                DateStart = DateTime.Parse("01.02.2020"),
                DateEnd = DateTime.Parse("28.02.2020"),
            };

            //Act
            var result = await budgetDbService
                .UpdateBudgetEntityDataAsync(budgetData);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task DeleteBudgetEntityAsync_ReturnsTrue() 
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            var budgetData = new Budget
            {
                Name = "Test",
                DateStart = DateTime.Parse("01.02.2020"),
                DateEnd = DateTime.Parse("28.02.2020"),
            };

            //Act
            var createdBudgetId = await budgetDbService
                .CreateBudgetEntityAsync(budgetData);
            budgetData.Id = createdBudgetId;
            var result = await budgetDbService
                .DeleteBudgetEntityAsync(budgetData);

            //Assert
            result.Should().BeTrue();
        }
    }
}
