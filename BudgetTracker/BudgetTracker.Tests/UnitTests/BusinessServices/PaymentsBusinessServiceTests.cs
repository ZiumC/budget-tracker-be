using AutoMapper;
using BudgetTracker.Infrastructure.Mappers;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Services.BusinessServices;
using BudgetTracker.Services.DatabaseServices;
using BudgetTracker.Tests.DbContexts;
using BudgetTracker.Tests.Utils.Seed.DatabaseModelSeed;
using BudgetTracker.Tests.Utils;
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
    }
}
