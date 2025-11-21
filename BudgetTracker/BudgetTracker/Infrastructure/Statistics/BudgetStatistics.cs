using BudgetTracker.Models.DatabaseModels.MainDb.Income;
using BudgetTracker.Models.DatabaseModels.MainDb.Payment;
using BudgetTracker.Models.Dtos.Statistics;
using BudgetTracker.Models.Records;

namespace BudgetTracker.Infrastructure.Statistics
{
    public class BudgetStatistics
    {
        public GetStatisticsSumDto.PlannedSum SumPlannedPayments(
            IEnumerable<PaymentBase>? payments)
        {
            if (payments == null)
            {
                return new GetStatisticsSumDto.PlannedSum
                {
                    Estimated = 0,
                    RealPrice = 0,
                    Paid = 0
                };
            }

            decimal estimatedSum = payments
                .OfType<PlannedPaymentModel>()
                .Select(x => x.Estimated)
                .Sum();

            decimal realPriceSum = payments
                .OfType<PlannedPaymentModel>()
                .Select(x => x.RealPrice)
                .Sum();

            decimal paidSum = payments
                .OfType<PlannedPaymentModel>()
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

        public GetStatisticsSumDto.RegularSum SumRegularPayments(
            IEnumerable<PaymentBase>? payments)
        {
            if (payments == null)
            {
                return new GetStatisticsSumDto.RegularSum
                {
                    Price = 0,
                    Refund = 0,
                    Paid = 0,
                    PaidRefundSurplus = 0
                };
            }

            decimal priceSum = payments
                .OfType<RegularPaymentModel>()
                .Select(x => x.Price)
                .Sum();

            decimal refundSum = payments
                .OfType<RegularPaymentModel>()
                .Select(x => x.Refund)
                .Sum();

            decimal paidSum = payments
                .OfType<RegularPaymentModel>()
                .Where(x => x.IsPaid)
                .Select(x => x.Price - x.Refund)
                .Sum();

            decimal paidRefundSurplus = 0;
            if (paidSum < 0)
            {
                paidRefundSurplus = Math.Abs(paidSum);
                paidSum = payments
                    .OfType<RegularPaymentModel>()
                    .Where(x => x.IsPaid)
                    .Select(x => x.Price)
                    .Sum();
            }

            return new GetStatisticsSumDto.RegularSum
            {
                Price = priceSum,
                Refund = refundSum,
                Paid = paidSum,
                PaidRefundSurplus = paidRefundSurplus
            };
        }

        public GetStatisticsSumDto.IncomeSum SumIncomes(
            IEnumerable<IncomeModel>? incomes)
        {
            if (incomes == null)
            {
                return new GetStatisticsSumDto.IncomeSum
                {
                    Wage = 0,
                    Savings = 0,
                    BudgetSurplus = 0,
                    SavingsSurplus = 0,
                };
            }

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

        public decimal SumPlannedPayments(IEnumerable<PaymentsAssignmentsCategories>? payments)
        {
            if (payments == null)
            {
                return 0;
            }

            return payments
                .Select(x => x.Payment)
                .OfType<PlannedPaymentModel>()
                .Select(x => x.RealPrice)
                .Sum();
        }

        public decimal SumRegularPayments(IEnumerable<PaymentsAssignmentsCategories>? payments)
        {
            if (payments == null)
            {
                return 0;
            }
            var regularPayments = payments
               .Select(x => x.Payment)
               .OfType<RegularPaymentModel>();

            decimal reguralPriceSum = regularPayments
                .Select(x => x.Price).Sum();
            decimal reguralRefundSum = regularPayments
                .Select(x => x.Refund).Sum();

            decimal result = reguralPriceSum - reguralRefundSum;

            return reguralPriceSum < reguralRefundSum ? reguralPriceSum : result;
        }
    }
}
