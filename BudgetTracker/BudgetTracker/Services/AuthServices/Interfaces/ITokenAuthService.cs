using BudgetTracker.Models.Dtos.User;
using System.Security.Claims;

namespace BudgetTracker.Services.AuthServices.Interfaces
{
    public interface ITokenAuthService
    {
        public string CreateRefreshToken();
        public string CreateAccessToken(UserDto user);
        public ClaimsPrincipal GetTokenPrincipal(JwtDto jwt);
    }
}
