using BudgetTracker.Configurations;
using BudgetTracker.Services.AuthServices.Interfaces;

namespace BudgetTracker.Tests.FunctionalTests.Abstractions
{
    public class FakeCurrentUserService : ICurrentUserService
    {
        public string UserId { get; set; } = DbSeed.User.User1.Id.ToString();
        public bool IsAuthenticated => true;
    }
}
