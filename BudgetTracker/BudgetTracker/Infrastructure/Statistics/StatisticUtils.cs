using BudgetTracker.Models.Records;

namespace BudgetTracker.Infrastructure.Statistics
{
    public static class StatisticUtils
    {
        public static Dictionary<string, Dictionary<string, decimal>> IncomesToDictionary(
             IEnumerable<IncomeStatisticsSum> incomes)
        {
            var result = new Dictionary<string, Dictionary<string, decimal>>();
            foreach (var income in incomes)
            {
                result.Add(
                    string.IsNullOrEmpty(income.CategoryName) ? "Not assigned" : income.CategoryName,
                    new Dictionary<string, decimal>()
                    {
                        { "IncomeSum", income.IncomeSum },
                        { "SavingsSum", income.SavingsSum }
                    });
            }
            return result;
        }

        public static Dictionary<string, Dictionary<string, decimal>> PlannedPaymentsToDictionary(
            IEnumerable<PlannedPaymentStatisticsSum> payments)
        {
            var result = new Dictionary<string, Dictionary<string, decimal>>();
            foreach (var payment in payments)
            {
                result.Add(
                    string.IsNullOrEmpty(payment.CategoryName) ? "Not assigned" : payment.CategoryName,
                    new Dictionary<string, decimal>()
                    {
                         { "PriceSum", payment.PriceSum },
                         { "EstimatedSum", payment.EstimatedSum }
                    });
            }
            return result;
        }

        public static Dictionary<string, Dictionary<string, decimal>> RegularPaymentsToDictionary(
            IEnumerable<RegularPaymentStatisticsSum> payments)
        {
            var result = new Dictionary<string, Dictionary<string, decimal>>();
            foreach (var payment in payments)
            {
                result.Add(
                    string.IsNullOrEmpty(payment.CategoryName) ? "Not assigned" : payment.CategoryName,
                    new Dictionary<string, decimal>()
                    {
                        { "PriceSum", payment.PriceSum },
                        { "RefundSum", payment.RefundSum }
                    });
            }
            return result;
        }
    }
}
