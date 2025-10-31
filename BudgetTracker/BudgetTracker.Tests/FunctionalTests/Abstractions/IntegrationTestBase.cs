using BudgetTracker.Configurations;
using BudgetTracker.DbContexts;
using BudgetTracker.Models.Dtos.Auth;
using BudgetTracker.Tests.Utils.Extensions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;
using System.Net.Http.Json;
namespace BudgetTracker.Tests.FunctionalTests.Abstractions
{
    public abstract class IntegrationTestBase : IClassFixture<WebApplicationFactory<Program>>, IDisposable
    {
        protected readonly HttpClient _client;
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
                        options.ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning));
                    });
                });
            });

            var serviceProvider = webFactory.Services;
            _scope = serviceProvider.CreateScope();
            DbContext = _scope.ServiceProvider.GetRequiredService<MainDbContext>();

            DbContext.Database.EnsureCreated();

            _client = webFactory.CreateClient();

            string loginUri = "/api/Auth/login";
            var loginRequest = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User1.Login,
                Password = DbSeed.User.User1.Password
            };

            var loginResponse = _client.PostAsJsonAsync(loginUri, loginRequest).Result;
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Bearer",
                loginResponse.GetTokenAsync().Result!.AccessToken);
        }

        public void Dispose()
        {
            DbContext.Database.EnsureDeleted();
            _scope.Dispose();
        }
    }
}
