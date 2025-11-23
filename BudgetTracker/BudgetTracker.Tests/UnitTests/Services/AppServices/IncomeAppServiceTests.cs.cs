using AutoMapper;
using BudgetTracker.Configurations;
using BudgetTracker.Infrastructure.MapperProfiles.Categories;
using BudgetTracker.Infrastructure.MapperProfiles.Incomes;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Repositories;
using BudgetTracker.Services.AppServices;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;

namespace BudgetTracker.Tests.UnitTests.Services.AppServices
{
    public class IncomeAppServiceTests
    {
        private readonly IMapper _mapper;

        public IncomeAppServiceTests()
        {
            if (_mapper == null)
            {
                var mappingConfig = new MapperConfiguration(cfg =>
                {
                    cfg.AddProfile(new IncomeMapperProfile());
                    cfg.AddProfile(new IncomeAssignmentProfile());
                    cfg.AddProfile(new IncomeCategoryMapperProfile());
                });
                IMapper mapper = mappingConfig.CreateMapper();
                _mapper = mapper;
            }
        }

        [Fact]
        public async Task GetIncomeAsync_ReturnSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var incomeAppService = new IncomeAppService(
                _mapper,
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid surplusIncomeGuid = DbSeed.Income.Surplus;

            //Act
            var result = await incomeAppService
                .GetIncomeAsync(surplusIncomeGuid);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.Name.Should().NotBeNullOrEmpty();
            result.Result!.Earnings.Should().Be(121.22m);
            result.Result!.DateUpdated.Should().NotBe(null);
            result.Result!.IsSurplus.Should().BeTrue();
        }

        [Fact]
        public async Task GetIncomeAsync_ReturnsNotFoundStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var incomeAppService = new IncomeAppService(
                _mapper,
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await incomeAppService
                .GetIncomeAsync(randomGuid);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task UpdateIncomeAsync_ReturnsNotFoundStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var incomeAppService = new IncomeAppService(
                _mapper,
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();
            var incomeDto = new PutIncomeDto
            {
                Name = "testrest",
                Earnings = 2,
                IsSurplus = true,
                ForSavings = false
            };

            //Act
            var result = await incomeAppService
                .UpdateIncomeAsync(randomGuid, incomeDto);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
            result.Result.Should().BeFalse();
        }

        [Fact]
        public async Task UpdateIncomeAsync_ReturnsSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var incomeAppService = new IncomeAppService(
                _mapper,
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid surplusIncomeGuid = DbSeed.Income.Surplus;
            var incomeDto = new PutIncomeDto
            {
                Name = "testrest",
                Earnings = 2,
                IsSurplus = true,
                ForSavings = true,
                IdIncomeCategory = DbSeed.IncomeCategory.Savings,
                AssignmentComment = ""
            };

            //Act
            var result = await incomeAppService
                .UpdateIncomeAsync(surplusIncomeGuid, incomeDto);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result.Should().BeTrue();
        }

        [Fact]
        public async Task UpdateIncomeAsync_ReturnsValidationFailureStatus_WhenSavingsIsGtWage()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var incomeAppService = new IncomeAppService(
                _mapper,
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid surplusIncomeGuid = DbSeed.Income.Surplus;
            var incomeDto = new PutIncomeDto
            {
                Name = "testrest",
                Earnings = 2,
                Savings = 3,
                IsSurplus = false,
                ForSavings = false,
                IdIncomeCategory = DbSeed.IncomeCategory.Savings,
                AssignmentComment = ""
            };

            //Act
            var result = await incomeAppService
                .UpdateIncomeAsync(surplusIncomeGuid, incomeDto);

            //Assert
            result.Status.Should().Be(Status.VALIDATION_FAILURE);
        }

        [Fact]
        public async Task UpdateIncomeAsync_ReturnsValidationFailureStatus_WhenForSavingsIsTrue()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var incomeAppService = new IncomeAppService(
                _mapper,
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid surplusIncomeGuid = DbSeed.Income.Surplus;
            var incomeDto = new PutIncomeDto
            {
                Name = "testrest",
                Earnings = 2,
                Savings = 3,
                IsSurplus = false,
                ForSavings = true,
                IdIncomeCategory = DbSeed.IncomeCategory.Savings,
                AssignmentComment = ""
            };

            //Act
            var result = await incomeAppService
                .UpdateIncomeAsync(surplusIncomeGuid, incomeDto);

            //Assert
            result.Status.Should().Be(Status.VALIDATION_FAILURE);
        }


        [Fact]
        public async Task UpdateIncomeAsync_ReturnsNotFoundWhenCategoryNotExist()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var incomeAppService = new IncomeAppService(
                _mapper,
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid surplusIncomeGuid = DbSeed.Income.Surplus;
            var incomeDto = new PutIncomeDto
            {
                Name = "testrest",
                Earnings = 2,
                IsSurplus = true,
                IdIncomeCategory = DbSeed.PaymentCategory.Savings,
                AssignmentComment = ""
            };

            //Act
            var result = await incomeAppService
                .UpdateIncomeAsync(surplusIncomeGuid, incomeDto);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
            result.Result.Should().BeFalse();
        }

        [Fact]
        public async Task DeleteIncomeWithAssignmentAsync_ReturnsNotFound()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var incomeAppService = new IncomeAppService(
                _mapper,
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await incomeAppService
                .DeleteIncomeWithAssignmentAsync(randomGuid);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
            result.Result.Should().BeFalse();
        }

        [Fact]
        public async Task DeleteIncomeWithAssignmentAsync_ReturnsSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var incomeAppService = new IncomeAppService(
                _mapper,
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid savingIncomeGuid = DbSeed.Income.Savings;

            //Act
            var result = await incomeAppService
                .DeleteIncomeWithAssignmentAsync(savingIncomeGuid);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result.Should().BeTrue();
        }

        [Fact]
        public async Task GetIncomeCategoryAssignmentAsync_ReturnsSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var incomeAppService = new IncomeAppService(
                _mapper,
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid savingIncomeGuid = DbSeed.Income.Paycheck;

            //Act
            var result = await incomeAppService
                .GetIncomeCategoryAssignmentAsync(savingIncomeGuid);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.Id.Should().Be(DbSeed.IncomeCategoryAssignment.Paycheck);
        }

        [Fact]
        public async Task GetIncomeCategoryAssignmentAsync_ReturnsNotFoundStatus_WhenIncomeNotExist()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var incomeAppService = new IncomeAppService(
                _mapper,
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid savingIncomeGuid = Guid.NewGuid();

            //Act
            var result = await incomeAppService
                .GetIncomeCategoryAssignmentAsync(savingIncomeGuid);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task GetIncomeCategoryAssignmentAsync_ReturnsNotFoundStatus_WhenIncomeAssignmentNotExist()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var incomeAppService = new IncomeAppService(
                _mapper,
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid savingIncomeGuid = DbSeed.Income.Surplus;

            //Act
            var result = await incomeAppService
                .GetIncomeCategoryAssignmentAsync(savingIncomeGuid);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }
    }
}
