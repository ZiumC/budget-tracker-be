using BudgetTracker.Tests.DbContexts;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Seed;
using BudgetTracker.Services.DatabaseServices.BudgetService;
using FluentAssertions;
using BudgetTracker.Services.BusinessServices;
using AutoMapper;
using BudgetTracker.Infrastructure.MapperProfiles;

namespace BudgetTracker.Tests.UnitTests.BusinessServices
{
    public class BudgetBusinessServiceTests
    {
        private readonly IMapper _mapper;

        public BudgetBusinessServiceTests()
        {
            if (_mapper == null)
            {
                var mappingConfig = new MapperConfiguration(cfg =>
                {
                    cfg.AddProfile(new BudgetMapperProfile());
                });
                IMapper mapper = mappingConfig.CreateMapper();
                _mapper = mapper;
            }
        }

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
                .GetBudgetEntityAsync(janBudgetGuid);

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
                .GetBudgetEntityAsync(randomGuid);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetBudgetsAsync_ReturnsAllBudgets()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            var budgetBusinessService = new BudgetBusinessService(
                _mapper, 
                budgetDbService);
            int page = 1;
            int pageSize = 12;

            //Act
            var result = await budgetBusinessService
                .GetBudgetsAsync(page, pageSize, null, null, null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(2);
        }

        [Fact]
        public async Task GetBudgetsAsync_ReturnsBudgetOnSecondPage()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            var budgetBusinessService = new BudgetBusinessService(
                _mapper, 
                budgetDbService);
            int page = 2;
            int pageSize = 1;

            //Act
            var result = await budgetBusinessService
                .GetBudgetsAsync(page, pageSize, null, null, null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(1);
            result?.FirstOrDefault()?.Id.Should().NotBeEmpty();
            result?.FirstOrDefault()?.Name.Should().BeSameAs("Luty");
            result?.FirstOrDefault()?.DateStart.Should().NotBe(null);
            result?.FirstOrDefault()?.DateEnd.Should().NotBe(null);
        }

        [Fact]
        public async Task GetBudgetsAsync_ReturnsBudgetsStartsFromFeb()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            var budgetBusinessService = new BudgetBusinessService(
                _mapper, 
                budgetDbService);
            int page = 1;
            int pageSize = 12;
            DateTime fromDate = DateTime.Parse("02.01.2024"); //dd.MM.yyyy


            //Act
            var result = await budgetBusinessService
                .GetBudgetsAsync(page, pageSize, fromDate, null, null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(1);
            result?.FirstOrDefault()?.Id.Should().NotBeEmpty();
            result?.FirstOrDefault()?.Name.Should().BeSameAs("Luty");
            result?.FirstOrDefault()?.DateStart.Should().NotBe(null);
            result?.FirstOrDefault()?.DateEnd.Should().NotBe(null);
        }

        [Fact]
        public async Task GetBudgetsAsync_ReturnsBudgetsEndsToJan()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            var budgetBusinessService = new BudgetBusinessService(
                _mapper, 
                budgetDbService);
            int page = 1;
            int pageSize = 12;
            DateTime toDate = DateTime.Parse("01.01.2024"); //dd.MM.yyyy


            //Act
            var result = await budgetBusinessService
                .GetBudgetsAsync(page, pageSize, null, toDate, null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(1);
            result?.FirstOrDefault()?.Id.Should().NotBeEmpty();
            result?.FirstOrDefault()?.Name.Should().BeSameAs("Styczeń");
            result?.FirstOrDefault()?.DateStart.Should().NotBe(null);
            result?.FirstOrDefault()?.DateEnd.Should().NotBe(null);
        }

        [Fact]
        public async Task GetBudgetsAsync_ReturnsBudgetsAscOrder()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            var budgetBusinessService = new BudgetBusinessService(
                _mapper, 
                budgetDbService);
            int page = 1;
            int pageSize = 12;
            string orderBy = "ASC";

            //Act
            var result = await budgetBusinessService
                .GetBudgetsAsync(page, pageSize, null, null, orderBy);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(2);
            result?.ElementAt(0).Id.Should().NotBeEmpty();
            result?.ElementAt(0).Name.Should().BeSameAs("Styczeń");
            result?.ElementAt(1).Id.Should().NotBeEmpty();
            result?.ElementAt(1).Name.Should().BeSameAs("Luty");
        }

        [Fact]
        public async Task GetBudgetsAsync_ReturnsBudgetsDescOrder()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            var budgetBusinessService = new BudgetBusinessService(
                _mapper, 
                budgetDbService);
            int page = 1;
            int pageSize = 12;
            string orderBy = "DESC";

            //Act
            var result = await budgetBusinessService
                .GetBudgetsAsync(page, pageSize, null, null, orderBy);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(2);
            result?.ElementAt(0).Id.Should().NotBeEmpty();
            result?.ElementAt(0).Name.Should().BeSameAs("Luty");
            result?.ElementAt(1).Id.Should().NotBeEmpty();
            result?.ElementAt(1).Name.Should().BeSameAs("Styczeń");
        }
    }
}
