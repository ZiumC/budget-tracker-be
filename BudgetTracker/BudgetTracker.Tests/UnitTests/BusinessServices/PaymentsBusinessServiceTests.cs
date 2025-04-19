using AutoMapper;
using BudgetTracker.Configurations;
using BudgetTracker.Infrastructure.MapperProfiles.Payments;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Services.BusinessServices;
using BudgetTracker.Services.DatabaseServices;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;
namespace BudgetTracker.Tests.UnitTests.BusinessServices
{
    public class PaymentsBusinessServiceTests
    {
        private readonly IMapper _mapper;

        public PaymentsBusinessServiceTests()
        {
            if (_mapper == null)
            {
                var mappingConfig = new MapperConfiguration(cfg =>
                {
                    cfg.AddProfile(new PaymentStatusProfile());
                    cfg.AddProfile(new PlannedPaymentProfile());
                    cfg.AddProfile(new ReguralPaymentProfile());
                });
                IMapper mapper = mappingConfig.CreateMapper();
                _mapper = mapper;
            }
        }

        [Fact]
        public async Task GetPaymentAsync_ReturnPayment()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var categoryDbService = new CategoryDbService(await dbContext);
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService,
                categoryDbService);
            Guid dogPaymentGuid = DbSeed.Payment.DogsFood;

            //Act
            var result = await paymentBusinessService
               .GetPaymentAsync(dogPaymentGuid);

            //Assert
            result.Should().NotBeNull();
            result?.Name.Should().NotBeNullOrEmpty();
            result?.Price.Should().Be(180.00m);
            result?.Refund.Should().Be(95.00m);
            result?.DateUpdated.Should().NotBe(null);
        }

        [Fact]
        public async Task GetPaymentAsync_ReturnNull()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var categoryDbService = new CategoryDbService(await dbContext);
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService,
                categoryDbService);
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await paymentBusinessService
               .GetPaymentAsync(randomGuid);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetPaymentAsync_ReturnNull_WhenIsPlannedPaymentGuid()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var categoryDbService = new CategoryDbService(await dbContext);
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService,
                categoryDbService);
            Guid plannedPaymentGuid = DbSeed.PlannedPayment.Vet;

            //Act
            var result = await paymentBusinessService
               .GetPaymentAsync(plannedPaymentGuid);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task UpdatePaymentAsync_ReturnsTrue()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var categoryDbService = new CategoryDbService(await dbContext);
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService,
                categoryDbService);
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
            var result = await paymentBusinessService
                .UpdatePaymentAsync(
                    dogPaymentGuid,
                    paymentDto);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task UpdatePaymentAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var categoryDbService = new CategoryDbService(await dbContext);
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService,
                categoryDbService);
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
            var result = await paymentBusinessService
                .UpdatePaymentAsync(
                    randomGuid,
                    paymentDto);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task DeletePaymentBaseAsync_ReturnsNull_WhenIsReguralPayment()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var categoryDbService = new CategoryDbService(await dbContext);
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService,
                categoryDbService);
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await paymentBusinessService
                .DeletePaymentBaseWithAssignmentAsync(
                    randomGuid,
                    false);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task DeletePaymentBaseAsync_ReturnsNull_WhenIsPlannedPayment()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var categoryDbService = new CategoryDbService(await dbContext);
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService,
                categoryDbService);
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await paymentBusinessService
                .DeletePaymentBaseWithAssignmentAsync(
                    randomGuid,
                    true);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task DeletePaymentBaseAsync_ReturnsNull_WhenGuidPlannedPayment()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var categoryDbService = new CategoryDbService(await dbContext);
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService,
                categoryDbService);
            Guid plannedPaymentGuid = DbSeed.PlannedPayment.Vet;

            //Act
            var result = await paymentBusinessService
                .DeletePaymentBaseWithAssignmentAsync(
                    plannedPaymentGuid,
                    false);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task DeletePaymentBaseAsync_ReturnsNull_WhenGuidReguralPayment()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var categoryDbService = new CategoryDbService(await dbContext);
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService,
                categoryDbService);
            Guid paymentGuid = DbSeed.Payment.Food;

            //Act
            var result = await paymentBusinessService
                .DeletePaymentBaseWithAssignmentAsync(
                    paymentGuid,
                    true);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task DeletePaymentBaseAsync_ReturnsTrue_WhenIsReguralPayment()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var categoryDbService = new CategoryDbService(await dbContext);
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService,
                categoryDbService);
            Guid foodPaymentGuid = DbSeed.Payment.Food;

            //Act
            var result = await paymentBusinessService
                .DeletePaymentBaseWithAssignmentAsync(
                    foodPaymentGuid,
                    false);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task DeletePaymentBaseAsync_ReturnsTrue_WhenIsPlannedPayment()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var categoryDbService = new CategoryDbService(await dbContext);
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService,
                categoryDbService);
            Guid motobikePlannedPaymentGuid = DbSeed.PlannedPayment.Motobike;

            //Act
            var result = await paymentBusinessService
                .DeletePaymentBaseWithAssignmentAsync(
                    motobikePlannedPaymentGuid,
                    true);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task PatchPaymentBaseStatusAsync_ReturnsTrue_WhenIsReguralPayment()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var categoryDbService = new CategoryDbService(await dbContext);
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService,
                categoryDbService);
            Guid foodPaymentGuid = DbSeed.Payment.Food;
            var paymentDto = new PaymentStatusDto
            {
                IsPaid = false
            };

            //Act
            var result = await paymentBusinessService
                .PatchPaymentBaseStatusAsync(
                    foodPaymentGuid,
                    paymentDto,
                    false);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task PatchPaymentBaseStatusAsync_ReturnsNull_WhenIsPlannedPayment()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var categoryDbService = new CategoryDbService(await dbContext);
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService,
                categoryDbService);
            Guid randomGuid = Guid.NewGuid();
            var paymentDto = new PaymentStatusDto
            {
                IsPaid = false
            };

            //Act
            var result = await paymentBusinessService
                .PatchPaymentBaseStatusAsync(
                randomGuid,
                paymentDto,
                true);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task DeletePlannedPayment_ReturnsTrue()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var categoryDbService = new CategoryDbService(await dbContext);
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService,
                categoryDbService);
            Guid healthPlannedPaymentGuid = DbSeed.PlannedPayment.Health;

            //Act
            var result = await paymentBusinessService
                .DeletePaymentBaseWithAssignmentAsync(
                    healthPlannedPaymentGuid,
                    true);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task PatchPaymentBaseStatusAsync_ReturnsTrue_WhenIsPlannedPayment()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var categoryDbService = new CategoryDbService(await dbContext);
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService,
                categoryDbService);
            Guid vetPlannedPaymentGuid = DbSeed.PlannedPayment.Vet;
            var paymentDto = new PaymentStatusDto
            {
                IsPaid = false
            };

            //Act
            var result = await paymentBusinessService
                .PatchPaymentBaseStatusAsync(
                    vetPlannedPaymentGuid,
                    paymentDto,
                    true);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task PatchPaymentBaseStatusAsync_ReturnsNull_WhenIsReguralPayment()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var categoryDbService = new CategoryDbService(await dbContext);
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService,
                categoryDbService);
            Guid randomGuid = Guid.NewGuid();
            var paymentDto = new PaymentStatusDto
            {
                IsPaid = false
            };

            //Act
            var result = await paymentBusinessService
                .PatchPaymentBaseStatusAsync(
                    randomGuid,
                    paymentDto,
                    false);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task UpdatePlannedPaymentAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var categoryDbService = new CategoryDbService(await dbContext);
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService,
                categoryDbService); ;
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
            var result = await paymentBusinessService
                .UpdatePlannedPaymentAsync(randomGuid, plannedPaymentDto);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task UpdatePlannedPaymentAsync_ReturnsTrue()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(dbContext);
            var categoryDbService = new CategoryDbService(dbContext);
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService,
                categoryDbService);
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
            var result = await paymentBusinessService
                .UpdatePlannedPaymentAsync(
                    vetPlannedPaymentGuid,
                    plannedPaymentDto);

            //Assert
            result.Should().BeTrue();
        }
    }
}
