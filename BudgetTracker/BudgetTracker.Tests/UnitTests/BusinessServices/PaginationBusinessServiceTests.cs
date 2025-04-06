using AutoMapper;
using BudgetTracker.Configurations;
using BudgetTracker.Infrastructure.MapperProfiles;
using BudgetTracker.Services.BusinessServices;
using BudgetTracker.Services.DatabaseServices;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;

namespace BudgetTracker.Tests.UnitTests.BusinessServices
{
    public class PaginationBusinessServiceTests
    {
        private readonly IMapper _mapper;

        public PaginationBusinessServiceTests()
        {
            if (_mapper == null)
            {
                var mappingConfig = new MapperConfiguration(cfg =>
                {
                    cfg.AddProfile(new PageMapperProfile());
                });
                IMapper mapper = mappingConfig.CreateMapper();
                _mapper = mapper;
            }
        }

        [Fact]
        public async Task GetBudgetPaymentPagesAsync_ReturnsTotalZeroPages()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationBusinessService = new PaginationBusinessService(
                _mapper,
                new PaginationDbService(dbContext));
            Guid randomGuid = Guid.NewGuid();
            int pageSize = 1;

            //Act
            var result = await paginationBusinessService
                .GetBudgetPaymentsPagesAsync(
                    randomGuid,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().NotBeNull();
            result.Pages.Should().Be(0);
        }

        [Fact]
        public async Task GetBudgetPaymentPagesAsync_ReturnsTotalOnePages()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationBusinessService = new PaginationBusinessService(
                _mapper,
                new PaginationDbService(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            int pageSize = 3;

            //Act
            var result = await paginationBusinessService
                .GetBudgetPaymentsPagesAsync(
                    janBudgetGuid,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().NotBeNull();
            result.Pages.Should().Be(1);
        }

        [Fact]
        public async Task GetBudgetPaymentPagesAsync_ReturnsTotalTwoPages()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationBusinessService = new PaginationBusinessService(
                _mapper,
                new PaginationDbService(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            int pageSize = 1;

            //Act
            var result = await paginationBusinessService
                .GetBudgetPaymentsPagesAsync(
                    janBudgetGuid,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().NotBeNull();
            result.Pages.Should().Be(2);
        }

        [Fact]
        public async Task GetBudgetIncomesPagesAsync_ReturnsTotalZeroPages()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationBusinessService = new PaginationBusinessService(
                _mapper,
                new PaginationDbService(dbContext));
            Guid randomGuid = Guid.NewGuid();
            int pageSize = 1;

            //Act
            var result = await paginationBusinessService
                .GetBudgetIncomesPagesAsync(
                    randomGuid,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().NotBeNull();
            result.Pages.Should().Be(0);
        }

        [Fact]
        public async Task GetBudgetIncomesPagesAsync_ReturnsTotalOnePages()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationBusinessService = new PaginationBusinessService(
                _mapper,
                new PaginationDbService(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            int pageSize = 3;

            //Act
            var result = await paginationBusinessService
                .GetBudgetIncomesPagesAsync(
                    janBudgetGuid,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().NotBeNull();
            result.Pages.Should().Be(1);
        }

        [Fact]
        public async Task GetBudgetIncomesPagesAsync_ReturnsTotalTwoPages()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationBusinessService = new PaginationBusinessService(
                _mapper,
                new PaginationDbService(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            int pageSize = 2;

            //Act
            var result = await paginationBusinessService
                .GetBudgetIncomesPagesAsync(
                    janBudgetGuid,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().NotBeNull();
            result.Pages.Should().Be(2);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentPagesAsync_ReturnsTotalZeroPages()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationBusinessService = new PaginationBusinessService(
                _mapper,
                new PaginationDbService(dbContext));
            Guid randomGuid = Guid.NewGuid();
            int pageSize = 1;

            //Act
            var result = await paginationBusinessService
                .GetBudgetPlannedPaymentsPagesAsync(
                    randomGuid,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().NotBeNull();
            result.Pages.Should().Be(0);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentPagesAsync_ReturnsTotalOnePages()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationBusinessService = new PaginationBusinessService(
                _mapper,
                new PaginationDbService(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            int pageSize = 3;

            //Act
            var result = await paginationBusinessService
                .GetBudgetPlannedPaymentsPagesAsync(
                    janBudgetGuid,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().NotBeNull();
            result.Pages.Should().Be(1);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentPagesAsync_ReturnsTotalThreePages()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationBusinessService = new PaginationBusinessService(
                _mapper,
                new PaginationDbService(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            int pageSize = 1;

            //Act
            var result = await paginationBusinessService
                .GetBudgetPlannedPaymentsPagesAsync(
                    janBudgetGuid,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().NotBeNull();
            result.Pages.Should().Be(3);
        }
    }
}
