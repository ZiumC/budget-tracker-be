using AutoMapper;
using BudgetTracker.Configurations;
using BudgetTracker.Infrastructure.MapperProfiles;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Repositories;
using BudgetTracker.Services.AppServices;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;

namespace BudgetTracker.Tests.UnitTests.BusinessServices
{
    public class PaginationAppServiceTests
    {
        private readonly IMapper _mapper;

        public PaginationAppServiceTests()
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
            var paginationAppService = new PaginationAppService(
                _mapper,
                new PaginationRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();
            int pageSize = 1;

            //Act
            var result = await paginationAppService
                .GetBudgetPaymentsPagesAsync(
                    randomGuid,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.Pages.Should().Be(0);
        }

        [Fact]
        public async Task GetBudgetPaymentPagesAsync_ReturnsTotalOnePages()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationAppService = new PaginationAppService(
                _mapper,
                new PaginationRepository(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int pageSize = 3;

            //Act
            var result = await paginationAppService
                .GetBudgetPaymentsPagesAsync(
                    janBudgetGuid,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.Pages.Should().Be(1);
        }

        [Fact]
        public async Task GetBudgetPaymentPagesAsync_ReturnsTotalTwoPages()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationAppService = new PaginationAppService(
                _mapper,
                new PaginationRepository(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int pageSize = 1;

            //Act
            var result = await paginationAppService
                .GetBudgetPaymentsPagesAsync(
                    janBudgetGuid,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.Pages.Should().Be(3);
        }

        [Fact]
        public async Task GetBudgetIncomesPagesAsync_ReturnsTotalZeroPages()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationAppService = new PaginationAppService(
                _mapper,
                new PaginationRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();
            int pageSize = 1;

            //Act
            var result = await paginationAppService
                .GetBudgetIncomesPagesAsync(
                    randomGuid,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.Pages.Should().Be(0);
        }

        [Fact]
        public async Task GetBudgetIncomesPagesAsync_ReturnsTotalOnePages()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationAppService = new PaginationAppService(
                _mapper,
                new PaginationRepository(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int pageSize = 3;

            //Act
            var result = await paginationAppService
                .GetBudgetIncomesPagesAsync(
                    janBudgetGuid,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.Pages.Should().Be(1);
        }

        [Fact]
        public async Task GetBudgetIncomesPagesAsync_ReturnsTotalTwoPages()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationAppService = new PaginationAppService(
                _mapper,
                new PaginationRepository(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int pageSize = 2;

            //Act
            var result = await paginationAppService
                .GetBudgetIncomesPagesAsync(
                    janBudgetGuid,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.Pages.Should().Be(2);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentPagesAsync_ReturnsTotalZeroPages()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationAppService = new PaginationAppService(
                _mapper,
                new PaginationRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();
            int pageSize = 1;

            //Act
            var result = await paginationAppService
                .GetBudgetPlannedPaymentsPagesAsync(
                    randomGuid,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.Pages.Should().Be(0);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentPagesAsync_ReturnsTotalOnePages()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationAppService = new PaginationAppService(
                _mapper,
                new PaginationRepository(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int pageSize = 5;

            //Act
            var result = await paginationAppService
                .GetBudgetPlannedPaymentsPagesAsync(
                    janBudgetGuid,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.Pages.Should().Be(1);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentPagesAsync_ReturnsTotalThreePages()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationAppService = new PaginationAppService(
                _mapper,
                new PaginationRepository(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int pageSize = 1;

            //Act
            var result = await paginationAppService
                .GetBudgetPlannedPaymentsPagesAsync(
                    janBudgetGuid,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.Pages.Should().Be(4);
        }
    }
}
