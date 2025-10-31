using BudgetTracker.DbContexts;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace BudgetTracker.Tests.FunctionalTests.Abstractions
{
    public class AuthIntegrationTestBase : IClassFixture<WebApplicationFactory<Program>>, IDisposable
    {

        protected readonly MainDbContext MainDbContext;
        protected readonly AuthorizationDbContext AuthorizationDbContext;
        private readonly IServiceScope _scope;
        private readonly string _mainDbName;
        private readonly string _authDbName;

        protected AuthIntegrationTestBase(WebApplicationFactory<Program> factory)
        {
            _mainDbName = Guid.NewGuid().ToString();
            _authDbName = Guid.NewGuid().ToString();

            var webFactory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // Remove existing DbContext registration
                    var mainDbDescriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(DbContextOptions<MainDbContext>));
                    if (mainDbDescriptor != null)
                    {
                        services.Remove(mainDbDescriptor);
                    }

                    var authDbDescriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(DbContextOptions<AuthorizationDbContext>));
                    if (authDbDescriptor != null)
                    {
                        services.Remove(authDbDescriptor);
                    }

                    // Add in-memory database
                    services.AddDbContext<MainDbContext>(options =>
                    {
                        options.UseInMemoryDatabase(_mainDbName);
                        options.ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning));
                    });
                    services.AddDbContext<AuthorizationDbContext>(options =>
                    {
                        options.UseInMemoryDatabase(_authDbName);
                        options.ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning));
                    });
                });
            });

            _scope = webFactory.Services.CreateScope();
            MainDbContext = _scope.ServiceProvider.GetRequiredService<MainDbContext>();
            MainDbContext.Database.EnsureCreated();

            AuthorizationDbContext = _scope.ServiceProvider.GetRequiredService<AuthorizationDbContext>();
            AuthorizationDbContext.Database.EnsureCreated();
        }

        public void Dispose()
        {
            MainDbContext.Database.EnsureDeleted();
            AuthorizationDbContext.Database.EnsureDeleted();
            _scope.Dispose();
        }
    }
}
