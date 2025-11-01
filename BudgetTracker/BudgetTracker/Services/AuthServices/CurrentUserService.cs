using BudgetTracker.Services.AuthServices.Interfaces;

namespace BudgetTracker.Services.AuthServices
{
    public class CurrentUserService : ICurrentUserService
    {
        public string? UserId { get; private set; }
        public bool IsAuthenticated { get; private set; }
        public void SetUser(string userId, bool isAuthenticated)
        {
            UserId = userId;
            IsAuthenticated = isAuthenticated;
        }
    }
}
