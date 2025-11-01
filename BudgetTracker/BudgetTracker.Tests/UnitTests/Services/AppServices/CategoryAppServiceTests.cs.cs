using AutoMapper;
using BudgetTracker.Configurations;
using BudgetTracker.Infrastructure.MapperProfiles.Categories;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Repositories;
using BudgetTracker.Services.AppServices;
using BudgetTracker.Tests.DbContexts;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using FluentAssertions;
using Microsoft.Extensions.Configuration;

namespace BudgetTracker.Tests.UnitTests.Services.AppServices
{
    public class CategoryAppServiceTests
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly FakeCurrentUserService _currentUser;

        public CategoryAppServiceTests()
        {
            if (_mapper == null)
            {
                var mappingConfig = new MapperConfiguration(cfg =>
                {
                    cfg.AddProfile(new PaymentCategoryMapperProfile());
                    cfg.AddProfile(new IncomeCategoryMapperProfile());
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

            if (_currentUser == null)
            {
                _currentUser = new FakeCurrentUserService();
            }
        }

        [Fact]
        public async Task GetPaymentCategoriesAsync_ReturnsNotFoundStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryAppService = new CategoryAppService(
                _mapper,
                _config,
                new CategoryRepository(dbContext));
            string category = "aaaa";
            int page = 1;
            int pageSize = 10;

            //Act
            var result = await categoryAppService.
                GetPaymentCategoriesAsync(
                    category,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task GetPaymentCategoriesAsync_ReturnsSuccessStatus_NeedsPaymentCategories()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryAppService = new CategoryAppService(
                _mapper,
                _config,
                new CategoryRepository(dbContext));
            string category = "needs";
            int page = 1;
            int pageSize = 10;

            //Act
            var result = await categoryAppService.
                GetPaymentCategoriesAsync(
                    category,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.ElementAt(0).IsNeeds.Should().BeTrue();
            result.Result!.ElementAt(0).IsWants.Should().BeFalse();
            result.Result!.ElementAt(0).IsSavings.Should().BeFalse();

            result.Result!.ElementAt(1).IsNeeds.Should().BeTrue();
            result.Result!.ElementAt(1).IsWants.Should().BeFalse();
            result.Result!.ElementAt(1).IsSavings.Should().BeFalse();

            result.Result!.ElementAt(2).IsNeeds.Should().BeTrue();
            result.Result!.ElementAt(2).IsWants.Should().BeFalse();
            result.Result!.ElementAt(2).IsSavings.Should().BeFalse();
        }

        [Fact]
        public async Task GetPaymentCategoriesAsync_ReturnsSuccessStatus_WantsPaymentCategories()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryAppService = new CategoryAppService(
                _mapper,
                _config,
                new CategoryRepository(dbContext));
            string category = "wants";
            int page = 1;
            int pageSize = 10;

            //Act
            var result = await categoryAppService.
                GetPaymentCategoriesAsync(
                    category,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.ElementAt(0).IsNeeds.Should().BeFalse();
            result.Result!.ElementAt(0).IsWants.Should().BeTrue();
            result.Result!.ElementAt(0).IsSavings.Should().BeFalse();
        }

        [Fact]
        public async Task GetPaymentCategoriesAsync_ReturnsSuccessStatus_SavingsPaymentCategories()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryAppService = new CategoryAppService(
                _mapper,
                _config,
                new CategoryRepository(dbContext));
            string category = "savings";
            int page = 1;
            int pageSize = 10;

            //Act
            var result = await categoryAppService.
                GetPaymentCategoriesAsync(
                    category,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.ElementAt(0).IsNeeds.Should().BeFalse();
            result.Result!.ElementAt(0).IsWants.Should().BeFalse();
            result.Result!.ElementAt(0).IsSavings.Should().BeTrue();
        }

        [Fact]
        public async Task CreatePaymentCategoryAsync_ReturnsValidationFailureStatus_WhenThreeTrueFlag()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryAppService = new CategoryAppService(
                _mapper,
                _config,
                new CategoryRepository(dbContext));
            var postPaymentCategoryDto = new PostPaymentCategoryDto
            {
                Name = "Test",
                Description = "Test",
                IsNeeds = true,
                IsSavings = true,
                IsWants = true
            };

            //Act
            var result = await categoryAppService
                .CreatePaymentCategoryAsync(
                    postPaymentCategoryDto,
                    _currentUser.UserId);

            //Assert
            result.Status!.Should().Be(Status.VALIDATION_FAILURE);
            result.Message!.Should().Be(" (exactly one true can be)");
        }

        [Fact]
        public async Task CreatePaymentCategoryAsync_ReturnsValidationFailureStatus_WhenTwoTrueFlag()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryAppService = new CategoryAppService(
               _mapper,
               _config,
               new CategoryRepository(dbContext));
            var postPaymentCategoryDto = new PostPaymentCategoryDto
            {
                Name = "Test",
                Description = "Test",
                IsNeeds = true,
                IsSavings = false,
                IsWants = true
            };

            //Act
            var result = await categoryAppService
                .CreatePaymentCategoryAsync(
                    postPaymentCategoryDto,
                    _currentUser.UserId);

            //Assert
            result.Status!.Should().Be(Status.VALIDATION_FAILURE);
            result.Message!.Should().Be(" (exactly one true can be)");
        }

        [Fact]
        public async Task CreatePaymentCategoryAsync_ReturnsValidationFailureStatus_WhenThereFalseFlag()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryAppService = new CategoryAppService(
                _mapper,
                _config,
                new CategoryRepository(dbContext));
            var postPaymentCategoryDto = new PostPaymentCategoryDto
            {
                Name = "Test",
                Description = "Test",
                IsNeeds = false,
                IsSavings = false,
                IsWants = false
            };

            //Act
            var result = await categoryAppService
                .CreatePaymentCategoryAsync(
                    postPaymentCategoryDto,
                    _currentUser.UserId);

            //Assert
            result.Status!.Should().Be(Status.VALIDATION_FAILURE);
            result.Message!.Should().Be(" (exactly one true can be)");
        }

        [Fact]
        public async Task CreatePaymentCategoryAsync_ReturnsSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryAppService = new CategoryAppService(
                _mapper,
                _config,
                new CategoryRepository(dbContext));
            var postPaymentCategoryDto = new PostPaymentCategoryDto
            {
                Name = "Test",
                Description = "Test",
                IsNeeds = true,
                IsSavings = false,
                IsWants = false
            };

            //Act
            var result = await categoryAppService
                .CreatePaymentCategoryAsync(
                    postPaymentCategoryDto,
                    _currentUser.UserId);

            //Assert
            result.Status!.Should().Be(Status.SUCCESS);
            result.Result!.Should().NotBeEmpty();
        }

        [Fact]
        public async Task UpdatePaymentCategoryAsync_ReturnsNotFoundStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryAppService = new CategoryAppService(
                _mapper,
                _config,
                new CategoryRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();
            var paymentCategoryDto = new PutPaymentCategoryDto
            {
                Name = "Test",
                Description = "Test",
                IsNeeds = true,
                IsSavings = false,
                IsWants = false
            };

            //Act
            var result = await categoryAppService
                .UpdatePaymentCategoryAsync(
                    randomGuid,
                    paymentCategoryDto);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task UpdatePaymentCategoryAsync_ReturnsSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryAppService = new CategoryAppService(
                _mapper,
                _config,
                new CategoryRepository(dbContext));
            Guid categoryGuid = DbSeed.PaymentCategory.Savings;
            var paymentCategoryDto = new PutPaymentCategoryDto
            {
                Name = "Test",
                Description = "Test",
                IsNeeds = true,
                IsSavings = false,
                IsWants = false
            };

            //Act
            var result = await categoryAppService
                .UpdatePaymentCategoryAsync(
                    categoryGuid,
                    paymentCategoryDto);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
        }

        [Fact]
        public async Task UpdatePaymentCategoryAsync_ReturnsValidationFailureStatus_WhenThreeTrueFlags()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryAppService = new CategoryAppService(
                _mapper,
                _config,
                new CategoryRepository(dbContext));
            Guid categoryGuid = DbSeed.PaymentCategory.Savings;
            var paymentCategoryDto = new PutPaymentCategoryDto
            {
                Name = "Test",
                Description = "Test",
                IsNeeds = true,
                IsSavings = true,
                IsWants = true
            };

            //Act
            var result = await categoryAppService
                .UpdatePaymentCategoryAsync(
                    categoryGuid,
                    paymentCategoryDto);

            //Assert
            result.Status.Should().Be(Status.VALIDATION_FAILURE);
            result.Message.Should().Be(" (exactly one true can be)");
        }

        [Fact]
        public async Task DeletePaymentCategoryAsync_ReturnNotFoundStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryAppService = new CategoryAppService(
                _mapper,
                _config,
                new CategoryRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await categoryAppService
                .DeletePaymentCategoryAsync(randomGuid);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
            result.Result.Should().BeFalse();
        }

        [Fact]
        public async Task DeletePaymentCategoryAsync_ReturnSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryAppService = new CategoryAppService(
                _mapper,
                _config,
                new CategoryRepository(dbContext));
            Guid categoryGuid = DbSeed.PaymentCategory.Savings;

            //Act
            var result = await categoryAppService
                .DeletePaymentCategoryAsync(categoryGuid);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result.Should().BeTrue();
        }

        [Fact]
        public async Task DeletePaymentCategoryAsync_ReturnSuccessStatus_AndCheckIfPaymentExist()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryAppService = new CategoryAppService(
                _mapper,
                _config,
                new CategoryRepository(dbContext));
            var paymentRepository = new PaymentRepository(dbContext);

            Guid categoryGuid = DbSeed.PaymentCategory.Vet;
            Guid paymentGuid = DbSeed.Payment.DogsFood;

            //Act
            var deleteResult = await categoryAppService
                .DeletePaymentCategoryAsync(categoryGuid);
            var paymentResult = await paymentRepository
                .GetPaymentEntityAsync(paymentGuid);

            //Assert
            deleteResult.Status.Should().Be(Status.SUCCESS);
            deleteResult.Result.Should().BeTrue();

            paymentResult.Should().NotBeNull();
            paymentResult!.Id.Should().Be(paymentGuid);
        }

        [Fact]
        public async Task DeletePaymentCategoryAsync_ReturnSuccessStatus_AndCheckIfPlannedPaymentExist()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryAppService = new CategoryAppService(
                _mapper,
                _config,
                new CategoryRepository(dbContext));
            var paymentRepository = new PaymentRepository(dbContext);

            Guid categoryGuid = DbSeed.PaymentCategory.Vet;
            Guid paymentGuid = DbSeed.PlannedPayment.Vet;

            //Act
            var deleteResult = await categoryAppService
                .DeletePaymentCategoryAsync(categoryGuid);
            var paymentResult = await paymentRepository
                .GetPlannedPaymentEntityAsync(paymentGuid);

            //Assert
            deleteResult.Status.Should().Be(Status.SUCCESS);
            deleteResult.Result.Should().BeTrue();

            paymentResult.Should().NotBeNull();
            paymentResult!.Id.Should().Be(paymentGuid);
        }

        [Fact]
        public async Task GetIncomeCategoriesAsync_ReturnsSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryAppService = new CategoryAppService(
                _mapper,
                _config,
                new CategoryRepository(dbContext));
            int page = 1;
            int pageSize = 10;

            //Act
            var result = await categoryAppService.
                GetIncomeCategoriesAsync(
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.ElementAt(0).Id.Should().Be(DbSeed.IncomeCategory.Savings);
            result.Result!.ElementAt(1).Id.Should().Be(DbSeed.IncomeCategory.Paycheck);
        }

        [Fact]
        public async Task GetIncomeCategoriesAsync__ReturnNotFoundStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryAppService = new CategoryAppService(
                _mapper,
                _config,
                new CategoryRepository(dbContext));
            int page = 100;
            int pageSize = 1;

            //Act
            var result = await categoryAppService.
                GetIncomeCategoriesAsync(
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
            result.Result.Should().BeNullOrEmpty();
        }

        [Fact]
        public async Task CreateIncomeCategoryAsync_ReturnSuccess()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryAppService = new CategoryAppService(
                _mapper,
                _config,
                new CategoryRepository(dbContext));
            var postIncomeCategoryDto = new PostIncomeCategoryDto
            {
                Name = "Test",
                Description = ""
            };

            //Act
            var result = await categoryAppService
                .CreateIncomeCategoryAsync(
                    postIncomeCategoryDto,
                    _currentUser.UserId);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result.Should().NotBeEmpty();
        }

        [Fact]
        public async Task UpdateIncomeCategoryAsync_ReturnNotFoundStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryAppService = new CategoryAppService(
                _mapper,
                _config,
                new CategoryRepository(dbContext));
            Guid guid = Guid.NewGuid();
            var incomeCategoryDto = new PutIncomeCategoryDto
            {
                Name = "test",
                Description = "test"
            };

            //Act
            var result = await categoryAppService
                .UpdateIncomeCategoryAsync(guid, incomeCategoryDto);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task UpdateIncomeCategoryAsync_ReturnSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryAppService = new CategoryAppService(
                _mapper,
                _config,
                new CategoryRepository(dbContext));
            Guid guid = DbSeed.IncomeCategory.Savings;
            var incomeCategoryDto = new PutIncomeCategoryDto
            {
                Name = "test",
                Description = "test"
            };

            //Act
            var result = await categoryAppService
                .UpdateIncomeCategoryAsync(guid, incomeCategoryDto);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
        }

        [Fact]
        public async Task DeleteIncomeCategoryAsync_ReturnsSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryAppService = new CategoryAppService(
                _mapper,
                _config,
                new CategoryRepository(dbContext));
            Guid guid = DbSeed.IncomeCategory.Savings;

            //Act
            var result = await categoryAppService
                .DeleteIncomeCategoryAsync(guid);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
        }

        [Fact]
        public async Task DeleteIncomeCategoryAsync_ReturnsNotFound()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryAppService = new CategoryAppService(
                _mapper,
                _config,
                new CategoryRepository(dbContext));
            Guid guid = DbSeed.PaymentCategory.Vet;

            //Act
            var result = await categoryAppService
                .DeleteIncomeCategoryAsync(guid);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task DeleteIncomeCategoryAsync_ReturnSuccessStatus_AndCheckIfCategoryExist()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryAppService = new CategoryAppService(
                _mapper,
                _config,
                new CategoryRepository(dbContext));
            var incomeRepository = new CategoryRepository(dbContext);

            Guid incomeCategoryGuid = DbSeed.IncomeCategory.Paycheck;

            //Act
            var deleteResult = await categoryAppService
                .DeleteIncomeCategoryAsync(incomeCategoryGuid);
            var getDataResult = await incomeRepository
                .GetIncomeCategoryEntityAsync(incomeCategoryGuid);

            //Assert
            deleteResult.Status.Should().Be(Status.SUCCESS);
            deleteResult.Result.Should().BeTrue();

            getDataResult.Should().BeNull();
        }
    }
}
