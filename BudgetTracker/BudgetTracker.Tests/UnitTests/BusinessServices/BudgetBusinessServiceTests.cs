using AutoMapper;
using BudgetTracker.Configurations;
using BudgetTracker.Infrastructure.MapperProfiles;
using BudgetTracker.Infrastructure.Mappers;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Services.BusinessServices;
using BudgetTracker.Services.DatabaseServices;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;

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
                    cfg.AddProfile(new IncomeMapperProfile());
                    cfg.AddProfile(new PaymentMapperProfile());
                    cfg.AddProfile(new PageMapperProfile());
                    cfg.AddProfile(new PlannedPaymentMapperProfile());
                });
                IMapper mapper = mappingConfig.CreateMapper();
                _mapper = mapper;
            }
        }

        [Fact]
        public async Task GetBudgetAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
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
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;

            //Act
            var result = await budgetBusinessService
                .GetBudgetAsync(janBudgetGuid);

            //Assert
            result.Should().NotBeNull();
            result?.Id.Should().Be(janBudgetGuid);
        }

        [Fact]
        public async Task GetBudgetsAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));

            //Act
            var result = await budgetBusinessService
                .GetBudgetsAsync(0, 0, null, null, null, null);

            //Assert
            result.Should().BeNullOrEmpty();
        }

        [Fact]
        public async Task GetBudgetsAsync_ReturnsAllBudgets()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            int page = 1;
            int pageSize = 50;

            //Act
            var result = await budgetBusinessService
                .GetBudgetsAsync(page, pageSize, null, null, null, null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().BeGreaterThanOrEqualTo(2);
        }

        [Fact]
        public async Task GetBudgetIncomesAsync_ReturnsIncomes()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            int page = 1;
            int pageSize = 50;

            //Act
            var result = await budgetBusinessService
                .GetBudgetIncomesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(3);
        }

        [Fact]
        public async Task GetBudgetIncomesAsync_ReturnsEmptyList()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext)); ;
            Guid randomGuid = Guid.NewGuid();
            int page = 1;
            int pageSize = 50;

            //Act
            var result = await budgetBusinessService
                .GetBudgetIncomesAsync(
                    randomGuid,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().BeNullOrEmpty();
        }

        [Fact]
        public async Task CreateBudgetAsync_ReturnsEmptyGuid()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            var budgetDate = DateTime.Parse("01.01.2025");

            //Act
            var result = await budgetBusinessService
                .CreateBudgetAsync(budgetDate);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task CreateBudgetIncomeAsync_ReturnsCreatedIncomeGuid()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            Guid febBudgetGuid = DbSeed.Budget.FebGuid;
            var incomeDto = new PostIncomeDto
            {
                Name = "aaatest",
                Wage = 1,
                IsSurplus = false
            };

            //Act
            var result = await budgetBusinessService
                .CreateBudgetIncomeAsync(
                    febBudgetGuid,
                    incomeDto);

            //Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task CreateBudgetIncomeAsync_ReturnsEmptyGuid()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            Guid randomGuid = Guid.NewGuid();
            var incomeDto = new PostIncomeDto
            {
                Name = "aaatest",
                Wage = 1,
                IsSurplus = false
            };

            //Act
            var result = await budgetBusinessService
                .CreateBudgetIncomeAsync(
                    randomGuid,
                    incomeDto);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsEmptyPayments()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            Guid randomGuid = Guid.NewGuid();
            int page = 1;
            int pageSize = 100;

            //Act
            var result = await budgetBusinessService
                .GetBudgetPaymentsAsync(
                    randomGuid,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().BeNullOrEmpty();
        }

        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsBudgetPayments()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            int page = 1;
            int pageSize = 100;

            //Act
            var result = await budgetBusinessService
                .GetBudgetPaymentsAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(2);
        }

        [Fact]
        public async Task CreateBudgetPaymentAsync_ReturnsEmptyGuid()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            Guid randomGuid = Guid.NewGuid();
            var paymentDto = new PostPaymentDto
            {
                Name = "aaatest",
                Price = 1,
                Refund = 1,
                IsPaid = false,
                Comment = "aaa"
            };

            //Act
            var result = await budgetBusinessService
                .CreateBudgetPaymentAsync(
                    randomGuid,
                    paymentDto);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task CreateBudgetPlannedPaymentsAsync_ReturnsGuid()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            var plannedPaymentDto = new PostPlannedPaymentDto
            {
                Name = "Test",
                Estimated = 10m,
                RealPrice = 10m,
                IsPaid = false,
                Comment = ""
            };

            //Act
            var result = await budgetBusinessService
                .CreateBudgetPlannedPaymentAsync(janBudgetGuid, plannedPaymentDto);

            //Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task CreateBudgetPlannedPaymentsAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            Guid randomGuid = Guid.NewGuid();
            var plannedPaymentDto = new PostPlannedPaymentDto
            {
                Name = "Test",
                Estimated = 10m,
                RealPrice = 10m,
                IsPaid = false,
                Comment = ""
            };

            //Act
            var result = await budgetBusinessService
                .CreateBudgetPlannedPaymentAsync(randomGuid, plannedPaymentDto);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task CreateBudgetPaymentAsync_ReturnsCreatedPaymendGuid()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            var paymentDto = new PostPaymentDto
            {
                Name = "aaatest",
                Price = 1,
                Refund = 1,
                IsPaid = false,
                Comment = "aaa"
            };

            //Act
            var result = await budgetBusinessService
                .CreateBudgetPaymentAsync(
                    janBudgetGuid,
                    paymentDto);

            //Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task UpdateBudgetAsync_ReturnsFalseWhenDatesAreInvalid()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            Guid febBudgetGuid = DbSeed.Budget.FebGuid;
            var budgetDto = new PutBudgetDto
            {
                Name = "aaatest",
                DateStart = DateTime.Parse("31.01.2024"),
                DateEnd = DateTime.Parse("01.01.2024")
            };

            //Act
            var result = await budgetBusinessService
                .UpdateBudgetAsync(
                    febBudgetGuid,
                    budgetDto);

            //Assert
            result.Should().BeFalse();
        }

        [Fact]
        public async Task UpdateBudgetAsync_ReturnsFalseWhenMonthsAreInvalid()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            Guid febBudgetGuid = DbSeed.Budget.FebGuid;
            var budgetDto = new PutBudgetDto
            {
                Name = "aaatest",
                DateStart = DateTime.Parse("01.01.2024"),
                DateEnd = DateTime.Parse("01.02.2024")
            };

            //Act
            var result = await budgetBusinessService
                .UpdateBudgetAsync(
                    febBudgetGuid,
                    budgetDto);

            //Assert
            result.Should().BeFalse();
        }


        [Fact]
        public async Task UpdateBudgetAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            Guid randomGuid = Guid.NewGuid();
            var budgetDto = new PutBudgetDto
            {
                Name = "aaatest",
                DateStart = DateTime.Parse("01.01.2024"),
                DateEnd = DateTime.Parse("31.01.2024")
            };

            //Act
            var result = await budgetBusinessService
                .UpdateBudgetAsync(
                    randomGuid,
                    budgetDto);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task UpdateBudgetAsync_ReturnsTrue()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            Guid febBudgetGuid = DbSeed.Budget.FebGuid;
            var budgetDto = new PutBudgetDto
            {
                Name = "aaatest",
                DateStart = DateTime.Parse("01.02.2025"),
                DateEnd = DateTime.Parse("28.02.2025")
            };

            //Act
            var result = await budgetBusinessService
                .UpdateBudgetAsync(
                    febBudgetGuid,
                    budgetDto);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task DeleteBudget_ReturnsNull()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await budgetBusinessService
                .DeleteBudgetAsync(randomGuid);

            //Assert
            result.Should().BeNull();
        }

        //[Fact]
        //public async Task GetBudgetPagesAsync_Returns2PagesWhenPageSizeIs1()
        //{
        //    //Arrange
        //    var dbContext = await new InMemoryContext()
        //        .GetDatabaseContextAsync();
        //    var budgetBusinessService = new BudgetBusinessService(
        //        _mapper,
        //        new BudgetDbService(dbContext),
        //        new IncomeDbService(dbContext),
        //        new PaymentDbService(dbContext));
        //    int pageSize = 1;

        //    //Act
        //    var result = await budgetBusinessService
        //        .GetBudgetPages(pageSize);

        //    //Assert
        //    result.Should().NotBeNull();
        //    result.Pages.Should().Be(2);
        //}

        //[Fact]
        //public async Task GetBudgetPagesAsync_Returns1PageWhenPageSizeIs5()
        //{
        //    //Arrange
        //    var dbContext = await new InMemoryContext()
        //        .GetDatabaseContextAsync();
        //    var budgetBusinessService = new BudgetBusinessService(
        //        _mapper,
        //        new BudgetDbService(dbContext),
        //        new IncomeDbService(dbContext),
        //        new PaymentDbService(dbContext));
        //    int pageSize = 5;

        //    //Act
        //    var result = await budgetBusinessService
        //        .GetBudgetPages(pageSize);

        //    //Assert
        //    result.Should().NotBeNull();
        //    result.Pages.Should().Be(1);
        //}

        [Fact]
        public async Task GetBudgetPaymentPagesAsync_ReturnsTotalZeroPages()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            Guid randomGuid = Guid.NewGuid();
            int pageSize = 1;

            //Act
            var result = await budgetBusinessService
                .GetBudgetPaymentPagesAsync(randomGuid, pageSize, null, null);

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
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            int pageSize = 3;

            //Act
            var result = await budgetBusinessService
                .GetBudgetPaymentPagesAsync(janBudgetGuid, pageSize, null, null);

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
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            int pageSize = 1;

            //Act
            var result = await budgetBusinessService
                .GetBudgetPaymentPagesAsync(janBudgetGuid, pageSize, null, null);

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
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            Guid randomGuid = Guid.NewGuid();
            int pageSize = 1;

            //Act
            var result = await budgetBusinessService
                .GetBudgetIncomesPagesAsync(randomGuid, pageSize, null, null);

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
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            int pageSize = 3;

            //Act
            var result = await budgetBusinessService
                .GetBudgetIncomesPagesAsync(janBudgetGuid, pageSize, null, null);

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
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            int pageSize = 2;

            //Act
            var result = await budgetBusinessService
                .GetBudgetIncomesPagesAsync(janBudgetGuid, pageSize, null, null);

            //Assert
            result.Should().NotBeNull();
            result.Pages.Should().Be(2);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentsAsync_ReturnsPlannedPayments()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            int page = 1;
            int pageSize = 5;

            //Act
            var result = await budgetBusinessService
                .GetBudgetPlannedPaymentsAsync(janBudgetGuid, page, pageSize, null, null);

            //Assert
            result.Should().NotBeNull();
            result?.Count().Should().Be(3);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentsAsync_ReturnsEmptyList()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var budgetBusinessService = new BudgetBusinessService(
                _mapper,
                new BudgetDbService(dbContext),
                new IncomeDbService(dbContext),
                new PaymentDbService(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            int page = 100;
            int pageSize = 5;

            //Act
            var result = await budgetBusinessService
                .GetBudgetPlannedPaymentsAsync(janBudgetGuid, page, pageSize, null, null);

            //Assert
            result.Should().BeNullOrEmpty();
        }
    }
}
