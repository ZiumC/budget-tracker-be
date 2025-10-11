using BudgetTracker.Models.DatabaseModels.Income;
using BudgetTracker.Models.DatabaseModels.Payment;
using BudgetTracker.Models.Dtos.Statistics;

namespace BudgetTracker.Infrastructure.Statistics
{
    public class BudgetStatistics
    {
        public GetStatisticsSumDto.PlannedSum SumStatisticsPlannedPayment(
            IEnumerable<PaymentBase> payments)
        {
            decimal estimatedSum = payments
                .OfType<PlannedPayment>()
                .Select(x => x.Estimated)
                .Sum();

            decimal realPriceSum = payments
                .OfType<PlannedPayment>()
                .Select(x => x.RealPrice)
                .Sum();

            decimal paidSum = payments
                .OfType<PlannedPayment>()
                .Where(x => x.IsPaid)
                .Select(x => x.RealPrice)
                .Sum();

            return new GetStatisticsSumDto.PlannedSum
            {
                Estimated = estimatedSum,
                RealPrice = realPriceSum,
                Paid = paidSum
            };
        }

        public GetStatisticsSumDto.RegularSum SumStatisticsRegularPayment(
            IEnumerable<PaymentBase> payments)
        {
            decimal priceSum = payments
                .OfType<PaymentModel>()
                .Select(x => x.Price)
                .Sum();

            decimal refundSum = payments
                .OfType<PaymentModel>()
                .Select(x => x.Refund)
                .Sum();

            var paidSum = payments
                .OfType<PaymentModel>()
                .Where(x => x.IsPaid)
                .Select(x => x.Price - x.Refund)
                .Sum();

            return new GetStatisticsSumDto.RegularSum
            {
                Price = priceSum,
                Refund = refundSum,
                Paid = paidSum
            };
        }

        public GetStatisticsSumDto.IncomeSum SumStatisticsIncome(
            IEnumerable<IncomeModel> incomes)
        {
            decimal wageSum = incomes
                .Where(x => !x.IsSurplus)
                .Select(x => x.Wage)
                .Sum();

            decimal savingsSum = incomes
                .Where(x => !x.IsSurplus)
                .Select(x => x.Savings)
                .Sum();

            savingsSum = savingsSum + incomes
                .Where(x => x.IsSurplus && !x.ForSavings)
                .Select(x => x.Savings)
                .Sum();

            decimal budgetSurplusSum = incomes
                .Where(x => x.IsSurplus && !x.ForSavings)
                .Select(x => x.Wage)
                .Sum();

            decimal savingsSurplusSum = incomes
                .Where(x => x.IsSurplus && x.ForSavings)
                .Select(x => x.Savings)
                .Sum();

            return new GetStatisticsSumDto.IncomeSum
            {
                Wage = wageSum,
                Savings = savingsSum,
                BudgetSurplus = budgetSurplusSum,
                SavingsSurplus = savingsSurplusSum,
            };
        }
    }
}
