using AutoMapper;
using BudgetTracker.Infrastructure.MapperProfiles.Categories;
using BudgetTracker.Services.BusinessServices;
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
                    {"Application:Request:AllowedCategoryQuery:Types:0", "isNeeds"},
                    {"Application:Request:AllowedCategoryQuery:Types:1", "isWants"},
                    {"Application:Request:AllowedCategoryQuery:Types:2", "isSavings"}
                };

                _config = new ConfigurationBuilder()
                    .AddInMemoryCollection(inMemorySettings)
                    .Build();
            }
        }

        [Fact]
        public async Task GetPaymentCategoriesAsync_ReturnsNull()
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
            result.Should().BeNullOrEmpty();
        }

        [Fact]
        public async Task GetPaymentCategoriesAsync_NeedsPaymentCategories()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var categoryBusinessService = new CategoryBusinessService(
                _mapper,
                _config,
                new CategoryDbService(dbContext));
            string category = "isneeds";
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
            result.Should().NotBeNullOrEmpty();
            result!.ElementAt(0).IsNeeds.Should().BeTrue();
            result!.ElementAt(0).IsWants.Should().BeFalse();
            result!.ElementAt(0).IsSavings.Should().BeFalse();

            result!.ElementAt(1).IsNeeds.Should().BeTrue();
            result!.ElementAt(1).IsWants.Should().BeFalse();
            result!.ElementAt(1).IsSavings.Should().BeFalse();

            result!.ElementAt(2).IsNeeds.Should().BeTrue();
            result!.ElementAt(2).IsWants.Should().BeFalse();
            result!.ElementAt(2).IsSavings.Should().BeFalse();
        }

        [Fact]
        public async Task GetPaymentCategoriesAsync_WantsPaymentCategories()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var categoryBusinessService = new CategoryBusinessService(
                _mapper,
                _config,
                new CategoryDbService(dbContext));
            string category = "iswants";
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
            result.Should().NotBeNullOrEmpty();
            result!.ElementAt(0).IsNeeds.Should().BeFalse();
            result!.ElementAt(0).IsWants.Should().BeTrue();
            result!.ElementAt(0).IsSavings.Should().BeFalse();
        }

        [Fact]
        public async Task GetPaymentCategoriesAsync_SavingsPaymentCategories()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var categoryBusinessService = new CategoryBusinessService(
                _mapper,
                _config,
                new CategoryDbService(dbContext));
            string category = "issavings";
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
            result.Should().NotBeNullOrEmpty();
            result!.ElementAt(0).IsNeeds.Should().BeFalse();
            result!.ElementAt(0).IsWants.Should().BeFalse();
            result!.ElementAt(0).IsSavings.Should().BeTrue();
        }
    }
}
