using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Tests.Utils;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BudgetTracker.Tests.FunctionalTests.Abstractions
{
    public class FunctionalTestWebAppFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);

            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll(typeof(DbContextOptions<MainDbContext>));
                services.AddDbContext<MainDbContext>(options =>
                {
                    options.UseInMemoryDatabase(databaseName: "test");
                });


                var sp = services.BuildServiceProvider();

                using (var scope = sp.CreateScope())
                {
                    var scopedServices = scope.ServiceProvider;
                    var db = scopedServices.GetRequiredService<MainDbContext>();

                    db.Database.EnsureCreated();

                    try
                    {
                        db.Payment.Add(new Payment
                        {
                            Id = Dictionaries.PaymentsGuid.GetValueOrDefault(Utils.Payments.FIRST),
                            Name = "Nelka",
                            Price = 180.00m,
                            Refund = 95.00m,
                            DateUpdated = DateTime.Parse("12/01/2024"),
                            IsPaid = false,
                            IdBudget = Dictionaries.BudgetsGuid.GetValueOrDefault(Budgets.JAN)
                        });

                        db.Payment.Add(new Payment
                        {
                            Id = Dictionaries.PaymentsGuid.GetValueOrDefault(Utils.Payments.SECOND),
                            Name = "Jedzenie",
                            Price = 210.00m,
                            Refund = 0.00m,
                            DateUpdated = DateTime.Parse("13/01/2024"),
                            IsPaid = true,
                            IdBudget = Dictionaries.BudgetsGuid.GetValueOrDefault(Budgets.JAN)
                        });
                        db.SaveChanges();

                        db.Income.Add(new BudgetTracker.Models.DatabaseModel.Income
                        {
                            Id = Dictionaries.IncomesGuid.GetValueOrDefault(Incomes.SURPLUS),
                            Name = "Nadwyżka",
                            Wage = 121.22m,
                            DateUpdated = DateTime.Parse("29/12/2023"),
                            IsSurplus = true,
                            IdBudget = Dictionaries.BudgetsGuid.GetValueOrDefault(Budgets.JAN)
                        });

                        db.Income.Add(new BudgetTracker.Models.DatabaseModel.Income
                        {
                            Id = Dictionaries.IncomesGuid.GetValueOrDefault(Incomes.PAYCHECK),
                            Name = "Wypłata",
                            Wage = 2355,
                            DateUpdated = DateTime.Parse("10/01/2024"),
                            IsSurplus = false,
                            IdBudget = Dictionaries.BudgetsGuid.GetValueOrDefault(Budgets.JAN)
                        });

                        db.Income.Add(new BudgetTracker.Models.DatabaseModel.Income
                        {
                            Id = Dictionaries.IncomesGuid.GetValueOrDefault(Incomes.SAVINGS),
                            Name = "Oszczednosci",
                            Wage = 2055,
                            DateUpdated = DateTime.Parse("10/01/2024"),
                            IsSurplus = false,
                            IdBudget = Dictionaries.BudgetsGuid.GetValueOrDefault(Budgets.JAN)
                        });
                        db.SaveChanges();

                        db.Budget.Add(new Budget
                        {
                            Id = Dictionaries.BudgetsGuid.GetValueOrDefault(Budgets.JAN),
                            Name = "Styczeń",
                            DateStart = DateTime.Parse("01/01/2024"),
                            DateEnd = DateTime.Parse("31/01/2024")
                        });

                        db.Budget.Add(new Budget
                        {
                            Id = Dictionaries.BudgetsGuid.GetValueOrDefault(Budgets.FEB),
                            Name = "Luty",
                            DateStart = DateTime.Parse("01/02/2024"),
                            DateEnd = DateTime.Parse("29/02/2024")
                        });

                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.ToString());
                    }
                }
            });


        }
    }
}
