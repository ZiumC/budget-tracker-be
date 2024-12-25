using BudgetTracker.Tests.DbContexts;
using BudgetTracker.Services.DatabaseServices.BudgetService;
using FluentAssertions;
using BudgetTracker.Services.BusinessServices;
using AutoMapper;
using BudgetTracker.Infrastructure.MapperProfiles;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Seed;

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
        public async Task GetBudgetAsync_ReturnsNull() 
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                budgetDbService);
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await budgetBusinessService
                .GetBudgetAsync(randomGuid);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetBudgetAsync_ReturnsBudget()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                budgetDbService);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN);

            //Act
            var result = await budgetBusinessService
                .GetBudgetAsync(janBudgetGuid);

            //Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task GetBudgetsAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                budgetDbService);

            //Act
            var result = await budgetBusinessService
                .GetBudgetsAsync(0, 0, null, null, null);

            //Assert
            result.Should().BeNullOrEmpty();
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
            int pageSize = 50;

            //Act
            var result = await budgetBusinessService
                .GetBudgetsAsync(page, pageSize, null, null, null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().BeGreaterThanOrEqualTo(2);
        }

        [Fact]
        public async Task CreateBudgetAsync_ReturnsEmptyGuid() 
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetDbService = new BudgetDbService(await dbContext);
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                budgetDbService);
            var budgetDate = DateTime.Parse("01.01.2024");

            //Act
            var result = await budgetBusinessService
                .CreateBudgetAsync(budgetDate);

            //Assert
            result.Should().Be(null);
        }
    }
}
