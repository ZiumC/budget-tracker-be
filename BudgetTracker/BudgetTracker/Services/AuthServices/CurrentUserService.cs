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


        //private readonly IHttpContextAccessor _httpContextAccessor;
        //public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        //{
        //    _httpContextAccessor = httpContextAccessor;
        //}

        //public string? UserId => _httpContextAccessor.HttpContext?.User?.FindFirst("sub")?.Value
        //                         ?? _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        //public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated == true;

    }
}
