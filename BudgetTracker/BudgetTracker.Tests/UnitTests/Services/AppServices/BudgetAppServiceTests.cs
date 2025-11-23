using AutoMapper;
using BudgetTracker.Configurations;
using BudgetTracker.Infrastructure.MapperProfiles;
using BudgetTracker.Infrastructure.MapperProfiles.Incomes;
using BudgetTracker.Infrastructure.MapperProfiles.Payments;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Repositories;
using BudgetTracker.Services.AppServices;
using BudgetTracker.Tests.DbContexts;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using FluentAssertions;

namespace BudgetTracker.Tests.UnitTests.Services.AppServices
{
    public class BudgetAppServiceTests
    {
        private readonly IMapper _mapper;
        private readonly FakeCurrentUserService _currentUser;

        public BudgetAppServiceTests()
        {
            if (_mapper == null)
            {
                var mappingConfig = new MapperConfiguration(cfg =>
                {
                    cfg.AddProfile(new BudgetMapperProfile());
                    cfg.AddProfile(new IncomeMapperProfile());
                    cfg.AddProfile(new PaymentStatusProfile());
                    cfg.AddProfile(new ReguralPaymentProfile());
                    cfg.AddProfile(new PlannedPaymentProfile());
                    cfg.AddProfile(new PageMapperProfile());
                });
                IMapper mapper = mappingConfig.CreateMapper();
                _mapper = mapper;
            }

            if (_currentUser == null)
            {
                _currentUser = new FakeCurrentUserService();
            }
        }

        [Fact]
        public async Task GetBudgetAsync_ReturnsNotFoundStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await budgetAppService
                .GetBudgetAsync(randomGuid);

            //Assert
            result.Should().NotBeNull();
            result!.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task GetBudgetAsync_ReturnsSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.Jan;

            //Act
            var result = await budgetAppService
                .GetBudgetAsync(janBudgetGuid);

            //Assert
            result.Should().NotBeNull();
            result!.Status.Should().Be(Status.SUCCESS);
            result.Result!.Id.Should().Be(janBudgetGuid);
        }

        [Fact]
        public async Task GetBudgetsAsync_ReturnsNotFoundStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));

            //Act
            var result = await budgetAppService
                .GetBudgetsAsync(
                    0,
                    0,
                    null,
                    null,
                    null,
                    null);

            //Assert
            result.Status!.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task GetBudgetsAsync_ReturnsSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            int page = 1;
            int pageSize = 50;

            //Act
            var result = await budgetAppService
                .GetBudgetsAsync(
                    page,
                    pageSize,
                    null,
                    null,
                    null,
                    null);

            //Assert
            result.Status!.Should().Be(Status.SUCCESS);
            result.Result!.Count().Should().Be(2);
        }

        [Fact]
        public async Task GetBudgetIncomesAsync_ReturnsSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 50;

            //Act
            var result = await budgetAppService
                .GetBudgetIncomesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Status!.Should().Be(Status.SUCCESS);
            result.Result!.Count().Should().Be(3);
        }

        [Fact]
        public async Task GetBudgetIncomesAsync_ReturnsNotFoundStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();
            int page = 1;
            int pageSize = 50;

            //Act
            var result = await budgetAppService
                .GetBudgetIncomesAsync(
                    randomGuid,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task CreateBudgetEntityAsync_ReturnsConflictStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            var budgetDate = DateTime.Parse("01.01.2025");

            //Act
            var result = await budgetAppService
                .CreateBudgetAsync(
                    budgetDate,
                    _currentUser.UserId);

            //Assert
            result.Status!.Should().Be(Status.CONFLICT);
        }

        [Fact]
        public async Task CreateBudgetIncomeAsync_ReturnsValidationFailureStatus_WhenSavingsGtWage()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid febBudgetGuid = DbSeed.Budget.Feb;
            var incomeDto = new PostIncomeDto
            {
                Name = "aaatest",
                Earnings = 1,
                Savings = 3,
                IsSurplus = false,
                ForSavings = false,
                IdIncomeCategory = DbSeed.IncomeCategory.Savings,
                AssignmentComment = ""
            };

            //Act
            var result = await budgetAppService
                .CreateBudgetIncomeAsync(
                    febBudgetGuid,
                    incomeDto,
                    _currentUser.UserId);

            //Assert
            result.Status!.Should().Be(Status.VALIDATION_FAILURE);
        }

        [Fact]
        public async Task CreateBudgetIncomeAsync_ReturnsValidationFailureStatus_WhenForSavingsIsTrue()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid febBudgetGuid = DbSeed.Budget.Feb;
            var incomeDto = new PostIncomeDto
            {
                Name = "aaatest",
                Earnings = 1,
                Savings = 0,
                IsSurplus = false,
                ForSavings = true,
                IdIncomeCategory = DbSeed.IncomeCategory.Savings,
                AssignmentComment = ""
            };

            //Act
            var result = await budgetAppService
                .CreateBudgetIncomeAsync(
                    febBudgetGuid,
                    incomeDto,
                    _currentUser.UserId);

            //Assert
            result.Status!.Should().Be(Status.VALIDATION_FAILURE);
        }

        [Fact]
        public async Task CreateBudgetIncomeAsync_ReturnsSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid febBudgetGuid = DbSeed.Budget.Feb;
            var incomeDto = new PostIncomeDto
            {
                Name = "aaatest",
                Earnings = 1,
                IsSurplus = true,
                ForSavings = true,
                IdIncomeCategory = DbSeed.IncomeCategory.Savings,
                AssignmentComment = ""
            };

            //Act
            var result = await budgetAppService
                .CreateBudgetIncomeAsync(
                    febBudgetGuid,
                    incomeDto,
                    _currentUser.UserId);

            //Assert
            result.Status!.Should().Be(Status.SUCCESS);
            result.Result!.Should().NotBeEmpty();
        }

        [Fact]
        public async Task CreateBudgetIncomeAsync_ReturnsNotFoundStatusWhenCategoryNotExist()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid febBudgetGuid = DbSeed.Budget.Feb;
            var incomeDto = new PostIncomeDto
            {
                Name = "aaatest",
                Earnings = 1,
                IsSurplus = false,
                IdIncomeCategory = Guid.NewGuid(),
                AssignmentComment = ""
            };

            //Act
            var result = await budgetAppService
                .CreateBudgetIncomeAsync(
                    febBudgetGuid,
                    incomeDto,
                    _currentUser.UserId);

            //Assert
            result.Status!.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task CreateBudgetIncomeAsync_ReturnsNotFoundStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();
            var incomeDto = new PostIncomeDto
            {
                Name = "aaatest",
                Earnings = 1,
                IsSurplus = false
            };

            //Act
            var result = await budgetAppService
                .CreateBudgetIncomeAsync(
                    randomGuid,
                    incomeDto,
                    _currentUser.UserId);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsNotFoundStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();
            int page = 1;
            int pageSize = 100;

            //Act
            var result = await budgetAppService
                .GetBudgetPaymentsAsync(
                    randomGuid,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 100;

            //Act
            var result = await budgetAppService
                .GetBudgetPaymentsAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.Count().Should().Be(3);
        }

        [Fact]
        public async Task CreateBudgetPaymentAsync_ReturnsNotFoundStatus_WhenBudgetGuidNotExist()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();
            var paymentDto = new PostReguralPaymentDto
            {
                Name = "aaatest",
                Price = 1,
                Split = 1,
                IsPaid = false,
                AssignmentComment = "aaa",
                IdPaymentCategory = DbSeed.PaymentCategory.Savings
            };

            //Act
            var result = await budgetAppService
                .CreateBudgetPaymentAsync(
                    randomGuid,
                    paymentDto,
                    _currentUser.UserId);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task CreateBudgetPaymentAsync_ReturnsNotFoundStatus_WhenCategoryGuidNotExist()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            var paymentDto = new PostReguralPaymentDto
            {
                Name = "aaatest",
                Price = 1,
                Split = 1,
                IsPaid = false,
                AssignmentComment = "aaa",
                IdPaymentCategory = Guid.NewGuid()
            };

            //Act
            var result = await budgetAppService
                .CreateBudgetPaymentAsync(
                    janBudgetGuid,
                    paymentDto,
                    _currentUser.UserId);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }


        [Fact]
        public async Task CreateBudgetPlannedPaymentsAsync_ReturnsSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            var plannedPaymentDto = new PostPlannedPaymentDto
            {
                Name = "Test",
                Estimated = 10m,
                Actual = 10m,
                IsPaid = false,
                AssignmentComment = "",
                IdPaymentCategory = DbSeed.PaymentCategory.Vet
            };

            //Act
            var result = await budgetAppService
                .CreateBudgetPlannedPaymentAsync(
                    janBudgetGuid,
                    plannedPaymentDto,
                    _currentUser.UserId);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result.Should().NotBeEmpty();
        }

        [Fact]
        public async Task CreateBudgetPlannedPaymentsAsync_ReturnsNotFound_WhenBudgetGuidNotExist()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();
            var plannedPaymentDto = new PostPlannedPaymentDto
            {
                Name = "Test",
                Estimated = 10m,
                Actual = 10m,
                IsPaid = false,
                AssignmentComment = "",
                IdPaymentCategory = DbSeed.PaymentCategoryAssignment.DogsFood
            };

            //Act
            var result = await budgetAppService
                .CreateBudgetPlannedPaymentAsync(
                    randomGuid,
                    plannedPaymentDto,
                    _currentUser.UserId);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task CreateBudgetPlannedPaymentsAsync_ReturnsNotFoundStatus_WhenCategoryGuidNotExist()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            var plannedPaymentDto = new PostPlannedPaymentDto
            {
                Name = "Test",
                Estimated = 10m,
                Actual = 10m,
                IsPaid = false,
                AssignmentComment = "",
                IdPaymentCategory = Guid.NewGuid()
            };

            //Act
            var result = await budgetAppService
                .CreateBudgetPlannedPaymentAsync(
                    janBudgetGuid,
                    plannedPaymentDto,
                    _currentUser.UserId);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task CreateBudgetPaymentAsync_ReturnsSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            var paymentDto = new PostReguralPaymentDto
            {
                Name = "aaatest",
                Price = 1,
                Split = 1,
                IsPaid = false,
                AssignmentComment = "aaa",
                IdPaymentCategory = DbSeed.PaymentCategory.Food
            };

            //Act
            var result = await budgetAppService
                .CreateBudgetPaymentAsync(
                    janBudgetGuid,
                    paymentDto,
                    _currentUser.UserId);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result.Should().NotBeEmpty();
        }

        [Fact]
        public async Task UpdateBudgetAsync_ReturnsValidationFailureStatus_WhenDatesAreInvalid()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid febBudgetGuid = DbSeed.Budget.Feb;
            var budgetDto = new PutBudgetDto
            {
                Name = "aaatest",
                DateStart = DateTime.Parse("31.01.2024"),
                DateEnd = DateTime.Parse("01.01.2024")
            };

            //Act
            var result = await budgetAppService
                .UpdateBudgetAsync(
                    febBudgetGuid,
                    budgetDto);

            //Assert
            result.Status.Should().Be(Status.VALIDATION_FAILURE);
        }

        [Fact]
        public async Task UpdateBudgetAsync_ReturnsValidationFailureStatus_WhenMonthsAreInvalid()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid febBudgetGuid = DbSeed.Budget.Feb;
            var budgetDto = new PutBudgetDto
            {
                Name = "aaatest",
                DateStart = DateTime.Parse("01.01.2024"),
                DateEnd = DateTime.Parse("01.02.2024")
            };

            //Act
            var result = await budgetAppService
                .UpdateBudgetAsync(
                    febBudgetGuid,
                    budgetDto);

            //Assert
            result.Status.Should().Be(Status.VALIDATION_FAILURE);
        }


        [Fact]
        public async Task UpdateBudgetAsync_ReturnsNotFoundStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();
            var budgetDto = new PutBudgetDto
            {
                Name = "aaatest",
                DateStart = DateTime.Parse("01.01.2024"),
                DateEnd = DateTime.Parse("31.01.2024")
            };

            //Act
            var result = await budgetAppService
                .UpdateBudgetAsync(
                    randomGuid,
                    budgetDto);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task UpdateBudgetAsync_ReturnsSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid febBudgetGuid = DbSeed.Budget.Feb;
            var budgetDto = new PutBudgetDto
            {
                Name = "aaatest",
                DateStart = DateTime.Parse("01.02.2025"),
                DateEnd = DateTime.Parse("28.02.2025")
            };

            //Act
            var result = await budgetAppService
                .UpdateBudgetAsync(
                    febBudgetGuid,
                    budgetDto);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
        }

        [Fact]
        public async Task DeleteBudget_ReturnsNotFoundStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await budgetAppService
                .DeleteBudgetAsync(randomGuid);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task DeleteBudget_ReturnsSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid janGuid = DbSeed.Budget.Jan;

            //Act
            var result = await budgetAppService
                .DeleteBudgetAsync(janGuid);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentsAsync_ReturnsSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 5;

            //Act
            var result = await budgetAppService
                .GetBudgetPlannedPaymentsAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.Count().Should().Be(4);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentsAsync_ReturnsNotFoundStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var budgetAppService = new BudgetAppService(
                _mapper,
                new BudgetRepository(dbContext),
                new IncomeRepository(dbContext),
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 100;
            int pageSize = 5;

            //Act
            var result = await budgetAppService
                .GetBudgetPlannedPaymentsAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }
    }
}
