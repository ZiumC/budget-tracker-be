using BudgetTracker.Services.DatabaseServices;
using BudgetTracker.Tests.DbContexts;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Seed.DatabaseModelSeed;
using FluentAssertions;

namespace BudgetTracker.Tests.UnitTests.DatabaseServices
{
    public class PaymentDbServiceTests
    {
        [Fact]
        public async Task GetPaymentAsync_ReturnsPayment()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid paymentGuid = SeedStaticValues.PaymentsGuid
                .GetValueOrDefault(PaymentSeed.Row.FIRST);

            //Act
            var result = await paymentDbService
                .GetPaymentAsync(paymentGuid);

            //Assert
            result.Should().NotBeNull();
            result?.Name.Should().NotBeNullOrEmpty();
            result?.Price.Should().Be(180.00m);
            result?.Refund.Should().Be(95.00m);
            result?.DateUpdated.Should().NotBe(null);
            result?.IsPaid.Should().BeFalse();
            result?.IdBudget.Should().NotBeEmpty();
        }

        [Fact]
        public async Task GetPaymentAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid paymentGuid = Guid.NewGuid();

            //Act
            var result = await paymentDbService
                .GetPaymentAsync(paymentGuid);

            //Assert
            result.Should().BeNull();
        }
    }
}
