using BudgetTracker.DbContexts;
using BudgetTracker.Tests.Utils.Seed;
using BudgetTracker.Tests.Utils.Seed.DatabaseModelSeed;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
namespace BudgetTracker.Tests.FunctionalTests.Abstractions
{
    public abstract class IntegrationTestBase : IClassFixture<WebApplicationFactory<Program>>, IDisposable
    {
        protected readonly HttpClient Client;
        protected readonly MainDbContext DbContext;
        private readonly IServiceScope _scope;
        private readonly string _dbName;

        protected IntegrationTestBase(WebApplicationFactory<Program> factory)
        {
            _dbName = Guid.NewGuid().ToString();

            var webFactory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // Remove existing DbContext registration
                    var descriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(DbContextOptions<MainDbContext>));

                    if (descriptor != null)
                    {
                        services.Remove(descriptor);
                    }

                    // Add in-memory database
                    services.AddDbContext<MainDbContext>(options =>
                    {
                        options.UseInMemoryDatabase(_dbName);
                    });
                });
            });

            var serviceProvider = webFactory.Services;
            _scope = serviceProvider.CreateScope();
            DbContext = _scope.ServiceProvider.GetRequiredService<MainDbContext>();

            DbContext.Database.EnsureCreated();
            //SeedDatabase();

            Client = webFactory.CreateClient();
        }

        private void SeedDatabase()
        {
            var budgets = new BudgetSeed().Budgets;
            DbContext.Budget.AddRange(budgets);
            DbContext.SaveChanges();

            var payments = new PaymentSeed().Payments;
            DbContext.Payment.AddRange(payments);
            DbContext.SaveChanges();

            var plannedPayments = new PlannedPaymentSeed().PlannedPayments;
            DbContext.PlannedPayment.AddRange(plannedPayments);
            DbContext.SaveChanges();

            var incomes = new IncomeSeed().Incomes;
            DbContext.Income.AddRange(incomes);
            DbContext.SaveChanges();
        }

        public void Dispose()
        {
            DbContext.Database.EnsureDeleted();
            _scope.Dispose();
        }
    }
}
