using AutoMapper;
using BudgetTracker.Configurations;
using BudgetTracker.Infrastructure.MapperProfiles.Categories;
using BudgetTracker.Infrastructure.MapperProfiles.Payments;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Repositories;
using BudgetTracker.Services.AppServices;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;
namespace BudgetTracker.Tests.UnitTests.Services.AppServices
{
    public class PaymentsAppServiceTests
    {
        private readonly IMapper _mapper;

        public PaymentsAppServiceTests()
        {
            if (_mapper == null)
            {
                var mappingConfig = new MapperConfiguration(cfg =>
                {
                    cfg.AddProfile(new PaymentStatusProfile());
                    cfg.AddProfile(new PlannedPaymentProfile());
                    cfg.AddProfile(new ReguralPaymentProfile());
                    cfg.AddProfile(new PaymentCategoryMapperProfile());
                    cfg.AddProfile(new PaymentAssignmentProfile());
                });
                IMapper mapper = mappingConfig.CreateMapper();
                _mapper = mapper;
            }
        }

        [Fact]
        public async Task GetPaymentAsync_ReturnSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid dogPaymentGuid = DbSeed.Payment.DogsFood;

            //Act
            var result = await paymentAppService
               .GetRegularPaymentAsync(dogPaymentGuid);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.Name.Should().NotBeNullOrEmpty();
            result.Result!.Price.Should().Be(180.00m);
            result.Result!.Refund.Should().Be(95.00m);
            result.Result!.DateUpdated.Should().NotBe(null);
        }

        [Fact]
        public async Task GetPaymentAsync_ReturnNotFoundStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await paymentAppService
               .GetRegularPaymentAsync(randomGuid);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
            result.Result.Should().Be(null);
        }

        [Fact]
        public async Task GetPaymentAsync_ReturnNotFound_WhenIsPlannedPaymentGuid()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid plannedPaymentGuid = DbSeed.PlannedPayment.Vet;

            //Act
            var result = await paymentAppService
               .GetRegularPaymentAsync(plannedPaymentGuid);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
            result.Result.Should().Be(null);
        }

        [Fact]
        public async Task UpdatePaymentAsync_ReturnsSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid dogPaymentGuid = DbSeed.Payment.DogsFood;
            var paymentDto = new PutReguralPaymentDto
            {
                Name = "testrest",
                Price = 1,
                Refund = 0,
                IsPaid = false,
                Comment = "",
                IdPaymentCategory = DbSeed.PaymentCategory.Vet,
                AssignmentComment = ""
            };

            //Act
            var result = await paymentAppService
                .UpdateRegularPaymentAsync(
                    dogPaymentGuid,
                    paymentDto);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result.Should().BeTrue();
        }

        [Fact]
        public async Task UpdatePaymentAsync_ReturnsNotFoundStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();
            var paymentDto = new PutReguralPaymentDto
            {
                Name = "testrest",
                Price = 1,
                Refund = 0,
                IsPaid = false,
                Comment = ""
            };

            //Act
            var result = await paymentAppService
                .UpdateRegularPaymentAsync(
                    randomGuid,
                    paymentDto);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
            result.Result.Should().BeFalse();
        }

        [Fact]
        public async Task DeletePaymentBaseAsync_ReturnsNotFoundStatus_WhenIsReguralPayment()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await paymentAppService
                .DeletePaymentBaseWithAssignmentAsync(
                    randomGuid,
                    false);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
            result.Result.Should().BeFalse();
        }

        [Fact]
        public async Task DeletePaymentBaseAsync_ReturnsNotFoundStatus_WhenIsPlannedPayment()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await paymentAppService
                .DeletePaymentBaseWithAssignmentAsync(
                    randomGuid,
                    true);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
            result.Result.Should().BeFalse();
        }

        [Fact]
        public async Task DeletePaymentBaseAsync_ReturnsNotFoundStatus_WhenGuidPlannedPayment()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid plannedPaymentGuid = DbSeed.PlannedPayment.Vet;

            //Act
            var result = await paymentAppService
                .DeletePaymentBaseWithAssignmentAsync(
                    plannedPaymentGuid,
                    false);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
            result.Result.Should().BeFalse();
        }

        [Fact]
        public async Task DeletePaymentBaseAsync_ReturnsNotFoundStatus_WhenGuidReguralPayment()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid paymentGuid = DbSeed.Payment.Food;

            //Act
            var result = await paymentAppService
                .DeletePaymentBaseWithAssignmentAsync(
                    paymentGuid,
                    true);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
            result.Result.Should().BeFalse();
        }

        [Fact]
        public async Task DeletePaymentBaseAsync_ReturnsSuccessStatus_WhenIsReguralPayment()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid foodPaymentGuid = DbSeed.Payment.Food;

            //Act
            var result = await paymentAppService
                .DeletePaymentBaseWithAssignmentAsync(
                    foodPaymentGuid,
                    false);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result.Should().BeTrue();
        }

        [Fact]
        public async Task DeletePaymentBaseAsync_ReturnsSuccessStatus_WhenIsPlannedPayment()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid motobikePlannedPaymentGuid = DbSeed.PlannedPayment.Motobike;

            //Act
            var result = await paymentAppService
                .DeletePaymentBaseWithAssignmentAsync(
                    motobikePlannedPaymentGuid,
                    true);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result.Should().BeTrue();
        }

        [Fact]
        public async Task PatchPaymentBaseStatusAsync_ReturnsSuccessStatus_WhenIsReguralPayment()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid foodPaymentGuid = DbSeed.Payment.Food;
            var paymentDto = new PaymentStatusDto
            {
                IsPaid = false
            };

            //Act
            var result = await paymentAppService
                .PatchPaymentBaseStatusAsync(
                    foodPaymentGuid,
                    paymentDto,
                    false);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result.Should().BeTrue();
        }

        [Fact]
        public async Task PatchPaymentBaseStatusAsync_ReturnsNotFoundStatus_WhenIsPlannedPayment()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();
            var paymentDto = new PaymentStatusDto
            {
                IsPaid = false
            };

            //Act
            var result = await paymentAppService
                .PatchPaymentBaseStatusAsync(
                randomGuid,
                paymentDto,
                true);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
            result.Result.Should().BeFalse();
        }

        [Fact]
        public async Task DeletePaymentBase_ReturnsSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid healthPlannedPaymentGuid = DbSeed.PlannedPayment.Health;

            //Act
            var result = await paymentAppService
                .DeletePaymentBaseWithAssignmentAsync(
                    healthPlannedPaymentGuid,
                    true);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result.Should().BeTrue();
        }

        [Fact]
        public async Task PatchPaymentBaseStatusAsync_ReturnsSuccessStatus_WhenIsPlannedPayment()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid vetPlannedPaymentGuid = DbSeed.PlannedPayment.Vet;
            var paymentDto = new PaymentStatusDto
            {
                IsPaid = false
            };

            //Act
            var result = await paymentAppService
                .PatchPaymentBaseStatusAsync(
                    vetPlannedPaymentGuid,
                    paymentDto,
                    true);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result.Should().BeTrue();
        }

        [Fact]
        public async Task PatchPaymentBaseStatusAsync_ReturnsNotFoundStatus_WhenIsReguralPayment()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();
            var paymentDto = new PaymentStatusDto
            {
                IsPaid = false
            };

            //Act
            var result = await paymentAppService
                .PatchPaymentBaseStatusAsync(
                    randomGuid,
                    paymentDto,
                    false);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
            result.Result.Should().BeFalse();
        }

        [Fact]
        public async Task UpdatePlannedPaymentAsync_ReturnsNotFoundStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();
            var plannedPaymentDto = new PutPlannedPaymentDto
            {
                Name = "testrest",
                Estimated = 1,
                RealPrice = 0,
                IsPaid = false,
                Comment = ""
            };

            //Act
            var result = await paymentAppService
                .UpdatePlannedPaymentAsync(
                    randomGuid,
                    plannedPaymentDto);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
            result.Result.Should().BeFalse();
        }

        [Fact]
        public async Task UpdatePlannedPaymentAsync_ReturnsSuccessStatus()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid vetPlannedPaymentGuid = DbSeed.PlannedPayment.Health;
            var plannedPaymentDto = new PutPlannedPaymentDto
            {
                Name = "testrest",
                Estimated = 1,
                RealPrice = 0,
                IsPaid = false,
                Comment = "",
                IdPaymentCategory = DbSeed.PaymentCategory.Savings,
                AssignmentComment = "AAAAAAAAAA"
            };

            //Act
            var result = await paymentAppService
                .UpdatePlannedPaymentAsync(
                    vetPlannedPaymentGuid,
                    plannedPaymentDto);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result.Should().BeTrue();
        }

        [Fact]
        public async Task UpdatePaymentAsync_ReturnsSuccessStatus_WhenPaymentDataUpdateAndCreateAssignment()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid pillsPaymentGuid = DbSeed.Payment.Pills;
            var paymentDto = new PutReguralPaymentDto
            {
                Name = "testrest",
                Price = 1,
                Refund = 0,
                IsPaid = false,
                Comment = "",
                IdPaymentCategory = DbSeed.PaymentCategory.Health,
                AssignmentComment = "AAAAAAAAAA"
            };

            //Act
            var result = await paymentAppService
                .UpdateRegularPaymentAsync(
                    pillsPaymentGuid,
                    paymentDto);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result.Should().BeTrue();
        }

        [Fact]
        public async Task UpdatePlannedPaymentAsync_ReturnsSuccessStatus_WhenPlannedPaymentDataUpdateAndCreateAssignment()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid electronicPaymentGuid = DbSeed.PlannedPayment.Electronic;
            var plannedPaymentDto = new PutPlannedPaymentDto
            {
                Name = "testrest",
                Estimated = 1,
                RealPrice = 1,
                IsPaid = false,
                Comment = "",
                IdPaymentCategory = DbSeed.PaymentCategory.Motorization,
                AssignmentComment = "AAAAAAAAAA"
            };

            //Act
            var result = await paymentAppService
                .UpdatePlannedPaymentAsync(
                    electronicPaymentGuid,
                    plannedPaymentDto);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result.Should().BeTrue();
        }

        [Fact]
        public async Task DeletePaymentBaseAsync_ReturnSuccessStatus_AndCheckIfCategoryExist()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            var categoryRepository = new CategoryRepository(dbContext);

            Guid categoryGuid = DbSeed.PaymentCategory.Vet;
            Guid paymentGuid = DbSeed.Payment.DogsFood;

            //Act
            var deleteResult = await paymentAppService
                .DeletePaymentBaseWithAssignmentAsync(
                    paymentGuid,
                    false);
            var categoryResult = await categoryRepository
                .GetCategoryBaseEntityAsync(categoryGuid);
            var getAssignmentResult = await paymentAppService
                .GetPaymentBaseAssignmentAsync(paymentGuid, false);


            //Assert
            deleteResult.Status.Should().Be(Status.SUCCESS);
            deleteResult.Result.Should().BeTrue();

            categoryResult.Should().NotBeNull();
            categoryResult!.Id.Should().Be(categoryGuid);

            getAssignmentResult.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task GetPaymentBaseAssignmentAsync_ReturnSuccessStatus_WhenPayment()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid paymentGuid = DbSeed.Payment.DogsFood;

            //Act
            var result = await paymentAppService
                .GetPaymentBaseAssignmentAsync(paymentGuid, false);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.Category.Should().NotBeNull();
        }

        [Fact]
        public async Task GetPaymentBaseAssignmentAsync_ReturnNotFoundStatus_WhenAssignmentNotExist()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid paymentGuid = DbSeed.Payment.Pills;

            //Act
            var result = await paymentAppService
                .GetPaymentBaseAssignmentAsync(paymentGuid, false);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task GetPaymentBaseAssignmentAsync_ReturnNotFoundStatus_WhenIsPlannedPaymentInsteadOfPayment()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid paymentGuid = DbSeed.PlannedPayment.Electronic;

            //Act
            var result = await paymentAppService
                .GetPaymentBaseAssignmentAsync(paymentGuid, false);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task GetPaymentBaseAssignmentAsync_ReturnSuccessStatus_WhenPlannedPayment()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid paymentGuid = DbSeed.PlannedPayment.Vet;

            //Act
            var result = await paymentAppService
                .GetPaymentBaseAssignmentAsync(paymentGuid, true);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result!.Category.Should().NotBeNull();
        }

        [Fact]
        public async Task GetPaymentBaseAssignmentAsync_ReturnNotFoundStatus_WhenIsPaymentInsteadOfPlannedPayment()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var paymentAppService = new PaymentAppService(
                _mapper,
                new PaymentRepository(dbContext),
                new CategoryRepository(dbContext));
            Guid paymentGuid = DbSeed.Payment.DogsFood;

            //Act
            var result = await paymentAppService
                .GetPaymentBaseAssignmentAsync(paymentGuid, true);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }
    }
}
