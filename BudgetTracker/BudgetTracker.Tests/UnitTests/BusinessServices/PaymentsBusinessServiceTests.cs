using AutoMapper;
using BudgetTracker.Infrastructure.Mappers;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Services.BusinessServices;
using BudgetTracker.Services.DatabaseServices;
using BudgetTracker.Tests.DbContexts;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Seed.DatabaseModelSeed;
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
                    cfg.AddProfile(new PaymentMapperProfile());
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
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService);
            Guid firstPaymentGuid = SeedStaticValues.PaymentsGuid
                .GetValueOrDefault(PaymentSeed.Row.FIRST);

            //Act
            var result = await paymentBusinessService
               .GetPaymentAsync(firstPaymentGuid);

            //Assert
            result.Should().NotBeNull();
            result?.Name.Should().NotBeNullOrEmpty();
            result?.Price.Should().BeGreaterThanOrEqualTo(0);
            result?.Refund.Should().BeGreaterThanOrEqualTo(0);
            result?.DateUpdated.Should().NotBe(null);
        }

        [Fact]
        public async Task GetPaymentAsync_ReturnNull()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService);
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await paymentBusinessService
               .GetPaymentAsync(randomGuid);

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
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService);
            Guid firstPaymentGuid = SeedStaticValues.PaymentsGuid
                .GetValueOrDefault(PaymentSeed.Row.FIRST);
            var incomeDto = new PutPaymentDto
            {
                Name = "testrest",
                Price = 1,
                Refund = 0,
                IsPaid = false,
                Comment = ""
            };

            //Act
            var result = await paymentBusinessService
                .UpdatePaymentAsync(firstPaymentGuid, incomeDto);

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
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService);
            Guid randomGuid = Guid.NewGuid();
            var incomeDto = new PutPaymentDto
            {
                Name = "testrest",
                Price = 1,
                Refund = 0,
                IsPaid = false,
                Comment = ""
            };

            //Act
            var result = await paymentBusinessService
                .UpdatePaymentAsync(randomGuid, incomeDto);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task DeletePaymentAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService);
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await paymentBusinessService
                .DeletePaymentAsync(randomGuid);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task DeletePaymentAsync_ReturnsTrue()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService);
            Guid secondPaymentGuid = SeedStaticValues.PaymentsGuid
                .GetValueOrDefault(PaymentSeed.Row.SECOND);

            //Act
            var result = await paymentBusinessService
                .DeletePaymentAsync(secondPaymentGuid);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task PatchPaymentAsync_ReturnsTrue()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService);
            Guid secondPaymentGuid = SeedStaticValues.PaymentsGuid
                .GetValueOrDefault(PaymentSeed.Row.SECOND);
            var paymentDto = new PatchPaymentDto
            {
                IsPaid = false
            };

            //Act
            var result = await paymentBusinessService
                .PatchPaymentAsync(secondPaymentGuid, paymentDto);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task PatchPaymentAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var paymentBusinessService = new PaymentBusinessService(
                _mapper,
                paymentDbService);
            Guid randomGuid = Guid.NewGuid();
            var paymentDto = new PatchPaymentDto
            {
                IsPaid = false
            };

            //Act
            var result = await paymentBusinessService
                .PatchPaymentAsync(randomGuid, paymentDto);

            //Assert
            result.Should().BeNull();
        }
    }
}
