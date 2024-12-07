using BudgetTracker.Services.DatabaseServices;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;

namespace BudgetTracker.Tests.DatabaseServices
{
    public class PaymentDbServiceTests
    {
        [Fact]
        public async Task PaymentDbService_GetPaymentAsync_ReturnsPayment()
        {
            //Arrange
            var dbContext = new InMemoryContext().GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid paymentGuid = Dictionaries.PaymentsGuid.GetValueOrDefault(Payments.FIRST);

            //Act
            var paymentResult = await paymentDbService.GetPaymentAsync(paymentGuid);

            //Assert
            paymentResult.Should().NotBeNull();
            paymentResult?.Name.Should().NotBeNullOrEmpty();
            paymentResult?.Price.Should().Be(180.00m);
            paymentResult?.Refund.Should().Be(95.00m);
            paymentResult?.DateUpdated.Should().NotBe(null);
            paymentResult?.IsPaid.Should().BeFalse();
            paymentResult?.IdBudget.Should().NotBeEmpty();
        }

        [Fact]
        public async Task PaymentDbService_GetPaymentAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = new InMemoryContext().GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid paymentGuid = Guid.NewGuid();

            //Act
            var paymentResult = await paymentDbService.GetPaymentAsync(paymentGuid);

            //Assert
            paymentResult.Should().BeNull();
        }
    }
}
