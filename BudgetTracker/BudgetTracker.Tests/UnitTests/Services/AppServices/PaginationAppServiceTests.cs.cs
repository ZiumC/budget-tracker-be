using AutoMapper;
using BudgetTracker.Configurations;
using BudgetTracker.Infrastructure.MapperProfiles;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Repositories;
using BudgetTracker.Services.AppServices;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;
using Microsoft.Extensions.Configuration;

namespace BudgetTracker.Tests.UnitTests.Services.AppServices
{
    public class PaginationAppServiceTests
    {
        private readonly IConfiguration _config;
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

            if (_config == null)
            {
                var inMemorySettings = new Dictionary<string, string> {
                {"Application:Request:AllowedPaymentCategoryQuery:Types:0", "Needs"},
                {"Application:Request:AllowedPaymentCategoryQuery:Types:1", "Wants"},
                {"Application:Request:AllowedPaymentCategoryQuery:Types:2", "Savings"}
            };

                _config = new ConfigurationBuilder()
                    .AddInMemoryCollection(inMemorySettings)
                    .Build();
            }
        }

        [Fact]
        public async Task GetBudgetPaymentPagesAsync_ReturnsTotalZeroPages()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paginationAppService = new PaginationAppService(
                _mapper,
                _config,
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
                .GetMainDatabaseContextAsync();
            var paginationAppService = new PaginationAppService(
                _mapper,
                _config,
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
                .GetMainDatabaseContextAsync();
            var paginationAppService = new PaginationAppService(
                _mapper,
                _config,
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
                .GetMainDatabaseContextAsync();
            var paginationAppService = new PaginationAppService(
                _mapper,
                _config,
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
                .GetMainDatabaseContextAsync();
            var paginationAppService = new PaginationAppService(
                _mapper,
                _config,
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
                .GetMainDatabaseContextAsync();
            var paginationAppService = new PaginationAppService(
                _mapper,
                _config,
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
                .GetMainDatabaseContextAsync();
            var paginationAppService = new PaginationAppService(
                _mapper,
                _config,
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
                .GetMainDatabaseContextAsync();
            var paginationAppService = new PaginationAppService(
                _mapper,
                _config,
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
                .GetMainDatabaseContextAsync();
            var paginationAppService = new PaginationAppService(
                _mapper,
                _config,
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


        [Fact]
        public async Task GetCategoryPagesAsync_ReturnsTotalThreePages()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paginationAppService = new PaginationAppService(
                _mapper,
                _config,
                new PaginationRepository(dbContext));
            string type = "needs";
            int pageSize = 1;

            //Act
            var result = await paginationAppService
                .GetCategoryPagesAsync(
                    type,
                    pageSize);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.Pages.Should().Be(3);
        }

        [Fact]
        public async Task GetCategoryPagesAsync_ReturnsTotalTwoPages()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paginationAppService = new PaginationAppService(
                _mapper,
                _config,
                new PaginationRepository(dbContext));
            string type = "needs";
            int pageSize = 2;

            //Act
            var result = await paginationAppService
                .GetCategoryPagesAsync(
                    type,
                    pageSize);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.Pages.Should().Be(2);
        }

        [Fact]
        public async Task GetCategoryPagesAsync_ReturnsTotalOnePage()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paginationAppService = new PaginationAppService(
                _mapper,
                _config,
                new PaginationRepository(dbContext));
            string type = "needs";
            int pageSize = 12;

            //Act
            var result = await paginationAppService
                .GetCategoryPagesAsync(
                    type,
                    pageSize);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.Pages.Should().Be(1);
        }

        [Fact]
        public async Task GetIncomeCategoryPagesAsync_ReturnsTotalOnePage()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paginationAppService = new PaginationAppService(
                _mapper,
                _config,
                new PaginationRepository(dbContext));
            int pageSize = 12;

            //Act
            var result = await paginationAppService
                .GetIncomeCategoryPagesAsync(
                    pageSize);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.Pages.Should().Be(1);
        }

        [Fact]
        public async Task GetIncomeCategoryPagesAsync_ReturnsTotalTwoPages()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paginationAppService = new PaginationAppService(
                _mapper,
                _config,
                new PaginationRepository(dbContext));
            int pageSize = 1;

            //Act
            var result = await paginationAppService
                .GetIncomeCategoryPagesAsync(
                    pageSize);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.Pages.Should().Be(2);
        }
    }
}
