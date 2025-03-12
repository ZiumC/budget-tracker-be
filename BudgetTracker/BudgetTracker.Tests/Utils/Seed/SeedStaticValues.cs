using BudgetTracker.Tests.Utils.Seed;
using BudgetTracker.Tests.Utils.Seed.DatabaseModelSeed;

namespace BudgetTracker.Tests.Utils
{
    public static class SeedStaticValues
    {
        public static string Host = "https://localhost:7139";

        public static readonly Dictionary<BudgetSeed.Month, Guid> BudgetsGuid =
            new Dictionary<BudgetSeed.Month, Guid>
            {
                { BudgetSeed.Month.JAN, Guid.NewGuid() },
                { BudgetSeed.Month.FEB, Guid.NewGuid() }
            };

        public static readonly Dictionary<PaymentSeed.Row, Guid> PaymentsGuid =
            new Dictionary<PaymentSeed.Row, Guid>
            {
                { PaymentSeed.Row.FIRST, Guid.NewGuid() },
                { PaymentSeed.Row.SECOND, Guid.NewGuid() }
            };

        public static readonly Dictionary<PlannedPaymentSeed.Type, Guid> PlannedPaymentsGuid =
            new Dictionary<PlannedPaymentSeed.Type, Guid>
            {
                { PlannedPaymentSeed.Type.HEALTH, Guid.NewGuid() },
                { PlannedPaymentSeed.Type.APARTMENT_FEE, Guid.NewGuid() },
                { PlannedPaymentSeed.Type.TUITION, Guid.NewGuid() }
            };

        public static readonly Dictionary<IncomeSeed.Type, Guid> IncomesGuid =
            new Dictionary<IncomeSeed.Type, Guid>
            {
                { IncomeSeed.Type.SURPLUS, Guid.NewGuid() },
                { IncomeSeed.Type.PAYCHECK, Guid.NewGuid() },
                { IncomeSeed.Type.SAVINGS, Guid.NewGuid() }
            };
    }
}
