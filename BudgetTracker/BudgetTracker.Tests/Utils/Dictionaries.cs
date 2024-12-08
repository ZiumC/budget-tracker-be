namespace BudgetTracker.Tests.Utils
{
    public enum Budgets { JAN, FEB }
    public enum Payments { FIRST, SECOND }
    public enum Incomes { SURPLUS, PAYCHECK, SAVINGS }
    public static class Dictionaries
    {
        public static readonly Guid DatabaseGuid = Guid.NewGuid();

        public static string Host = "https://localhost:7139";

        public static readonly Dictionary<Budgets, Guid> BudgetsGuid =
            new Dictionary<Budgets, Guid>
            {
                { Budgets.JAN, Guid.NewGuid() },
                { Budgets.FEB, Guid.NewGuid() }
            };

        public static readonly Dictionary<Payments, Guid> PaymentsGuid =
            new Dictionary<Payments, Guid>
            {
                { Payments.FIRST, Guid.NewGuid() },
                { Payments.SECOND, Guid.NewGuid() }
            };

        public static readonly Dictionary<Incomes, Guid> IncomesGuid =
            new Dictionary<Incomes, Guid>
            {
                { Incomes.SURPLUS, Guid.NewGuid() },
                { Incomes.PAYCHECK, Guid.NewGuid() },
                { Incomes.SAVINGS, Guid.NewGuid() }
            };
    }
}
