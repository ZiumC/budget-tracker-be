using AutoMapper;
using BudgetTracker.Configurations;
using BudgetTracker.Infrastructure.MapperProfiles.Categories;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Services.BusinessServices.CategoryBusiness;
using BudgetTracker.Services.DatabaseServices;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;
using Microsoft.Extensions.Configuration;

namespace BudgetTracker.Tests.UnitTests.BusinessServices
{
    public class CategoryBusinessServiceTests
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;

        public CategoryBusinessServiceTests()
        {
            if (_mapper == null)
            {
                var mappingConfig = new MapperConfiguration(cfg =>
                {
                    cfg.AddProfile(new PaymentCategoryMapperProfile());
                });
                IMapper mapper = mappingConfig.CreateMapper();
                _mapper = mapper;
            }

            if (_config == null)
            {
                var inMemorySettings = new Dictionary<string, string> {
                    {"Application:Request:AllowedCategoryQuery:Types:0", "Needs"},
                    {"Application:Request:AllowedCategoryQuery:Types:1", "Wants"},
                    {"Application:Request:AllowedCategoryQuery:Types:2", "Savings"}
                };

                _config = new ConfigurationBuilder()
                    .AddInMemoryCollection(inMemorySettings)
                    .Build();
            }
        }

        [Fact]
        public async Task GetPaymentCategoriesAsync_ReturnsNotFoundStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var categoryBusinessService = new CategoryBusinessService(
                _mapper,
                _config,
                new CategoryDbService(dbContext));
            string category = "aaaa";
            int page = 1;
            int pageSize = 10;

            //Act
            var result = await categoryBusinessService.
                GetPaymentCategoriesAsync(
                    category,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Result.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task GetPaymentCategoriesAsync_ReturnsSuccessStatus_NeedsPaymentCategories()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var categoryBusinessService = new CategoryBusinessService(
                _mapper,
                _config,
                new CategoryDbService(dbContext));
            string category = "needs";
            int page = 1;
            int pageSize = 10;

            //Act
            var result = await categoryBusinessService.
                GetPaymentCategoriesAsync(
                    category,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Result.Should().Be(Status.SUCCESS);
            result.ResultValue!.ElementAt(0).IsNeeds.Should().BeTrue();
            result.ResultValue!.ElementAt(0).IsWants.Should().BeFalse();
            result.ResultValue!.ElementAt(0).IsSavings.Should().BeFalse();

            result.ResultValue!.ElementAt(1).IsNeeds.Should().BeTrue();
            result.ResultValue!.ElementAt(1).IsWants.Should().BeFalse();
            result.ResultValue!.ElementAt(1).IsSavings.Should().BeFalse();

            result.ResultValue!.ElementAt(2).IsNeeds.Should().BeTrue();
            result.ResultValue!.ElementAt(2).IsWants.Should().BeFalse();
            result.ResultValue!.ElementAt(2).IsSavings.Should().BeFalse();
        }

        [Fact]
        public async Task GetPaymentCategoriesAsync_ReturnsSuccessStatus_WantsPaymentCategories()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var categoryBusinessService = new CategoryBusinessService(
                _mapper,
                _config,
                new CategoryDbService(dbContext));
            string category = "wants";
            int page = 1;
            int pageSize = 10;

            //Act
            var result = await categoryBusinessService.
                GetPaymentCategoriesAsync(
                    category,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Result.Should().Be(Status.SUCCESS);
            result.ResultValue!.ElementAt(0).IsNeeds.Should().BeFalse();
            result.ResultValue!.ElementAt(0).IsWants.Should().BeTrue();
            result.ResultValue!.ElementAt(0).IsSavings.Should().BeFalse();
        }

        [Fact]
        public async Task GetPaymentCategoriesAsync_ReturnsSuccessStatus_SavingsPaymentCategories()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var categoryBusinessService = new CategoryBusinessService(
                _mapper,
                _config,
                new CategoryDbService(dbContext));
            string category = "savings";
            int page = 1;
            int pageSize = 10;

            //Act
            var result = await categoryBusinessService.
                GetPaymentCategoriesAsync(
                    category,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Result.Should().Be(Status.SUCCESS);
            result.ResultValue!.ElementAt(0).IsNeeds.Should().BeFalse();
            result.ResultValue!.ElementAt(0).IsWants.Should().BeFalse();
            result.ResultValue!.ElementAt(0).IsSavings.Should().BeTrue();
        }

        [Fact]
        public async Task CreatePaymentCategoryAsync_ReturnsValidationFailureStatus_WhenThreeTrueFlag()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var categoryBusinessService = new CategoryBusinessService(
                _mapper,
                _config,
                new CategoryDbService(dbContext));
            var postPaymentCategoryDto = new PostPaymentCategoryDto
            {
                Name = "Test",
                Description = "Test",
                IsNeeds = true,
                IsSavings = true,
                IsWants = true
            };

            //Act
            var result = await categoryBusinessService
                .CreatePaymentCategoryAsync(postPaymentCategoryDto);

            //Assert
            result.Result!.Should().Be(Status.VALIDATION_FAILURE);
            result.Message!.Should().Be(" (exactly one true can be)");
        }

        [Fact]
        public async Task CreatePaymentCategoryAsync_ReturnsValidationFailureStatus_WhenTwoTrueFlag()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var categoryBusinessService = new CategoryBusinessService(
                _mapper,
                _config,
                new CategoryDbService(dbContext));
            var postPaymentCategoryDto = new PostPaymentCategoryDto
            {
                Name = "Test",
                Description = "Test",
                IsNeeds = true,
                IsSavings = false,
                IsWants = true
            };

            //Act
            var result = await categoryBusinessService
                .CreatePaymentCategoryAsync(postPaymentCategoryDto);

            //Assert
            result.Result!.Should().Be(Status.VALIDATION_FAILURE);
            result.Message!.Should().Be(" (exactly one true can be)");
        }

        [Fact]
        public async Task CreatePaymentCategoryAsync_ReturnsValidationFailureStatus_WhenThereFalseFlag()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var categoryBusinessService = new CategoryBusinessService(
                _mapper,
                _config,
                new CategoryDbService(dbContext));
            var postPaymentCategoryDto = new PostPaymentCategoryDto
            {
                Name = "Test",
                Description = "Test",
                IsNeeds = false,
                IsSavings = false,
                IsWants = false
            };

            //Act
            var result = await categoryBusinessService
                .CreatePaymentCategoryAsync(postPaymentCategoryDto);

            //Assert
            result.Result!.Should().Be(Status.VALIDATION_FAILURE);
            result.Message!.Should().Be(" (exactly one true can be)");
        }

        [Fact]
        public async Task CreatePaymentCategoryAsync_ReturnsSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var categoryBusinessService = new CategoryBusinessService(
                _mapper,
                _config,
                new CategoryDbService(dbContext));
            var postPaymentCategoryDto = new PostPaymentCategoryDto
            {
                Name = "Test",
                Description = "Test",
                IsNeeds = true,
                IsSavings = false,
                IsWants = false
            };

            //Act
            var result = await categoryBusinessService
                .CreatePaymentCategoryAsync(postPaymentCategoryDto);

            //Assert
            result.Result!.Should().Be(Status.SUCCESS);
            result.ResultValue!.Should().NotBeEmpty();
        }

        [Fact]
        public async Task UpdatePaymentCategoryAsync_ReturnsNotFoundStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var categoryBusinessService = new CategoryBusinessService(
                _mapper,
                _config,
                new CategoryDbService(dbContext));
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
            var result = await categoryBusinessService
                .UpdatePaymentCategoryAsync(
                    randomGuid,
                    paymentCategoryDto);

            //Assert
            result.Result.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task UpdatePaymentCategoryAsync_ReturnsSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var categoryBusinessService = new CategoryBusinessService(
                _mapper,
                _config,
                new CategoryDbService(dbContext));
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
            var result = await categoryBusinessService
                .UpdatePaymentCategoryAsync(
                    categoryGuid,
                    paymentCategoryDto);

            //Assert
            result.Result.Should().Be(Status.SUCCESS);
        }

        [Fact]
        public async Task UpdatePaymentCategoryAsync_ReturnsValidationFailureStatus_WhenThreeTrueFlags()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var categoryBusinessService = new CategoryBusinessService(
                _mapper,
                _config,
                new CategoryDbService(dbContext));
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
            var result = await categoryBusinessService
                .UpdatePaymentCategoryAsync(
                    categoryGuid,
                    paymentCategoryDto);

            //Assert
            result.Result.Should().Be(Status.VALIDATION_FAILURE);
            result.Message.Should().Be(" (exactly one true can be)");
        }
    }
}
