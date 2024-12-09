using BudgetTracker.Models.DatabaseModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BudgetTracker.Tests.Utils.Seed.DatabaseModelSeed
{
    public class PaymentSeed
    {
        public enum Row { FIRST, SECOND }
        public readonly List<Payment> Payments = new List<Payment>();

        public PaymentSeed()
        {
            Payments.Add(new Payment
            {
                Id = SeedStaticValues.PaymentsGuid.GetValueOrDefault(Row.FIRST),
                Name = "Nelka",
                Price = 180.00m,
                Refund = 95.00m,
                DateUpdated = DateTime.Parse("12/01/2024"),
                IsPaid = false,
                IdBudget = SeedStaticValues.BudgetsGuid.GetValueOrDefault(BudgetSeed.Month.JAN)
            });

            Payments.Add(new Payment
            {
                Id = SeedStaticValues.PaymentsGuid.GetValueOrDefault(Row.SECOND),
                Name = "Jedzenie",
                Price = 210.00m,
                Refund = 0.00m,
                DateUpdated = DateTime.Parse("13/01/2024"),
                IsPaid = true,
                IdBudget = SeedStaticValues.BudgetsGuid.GetValueOrDefault(BudgetSeed.Month.JAN)
            });
        }
    }
}
