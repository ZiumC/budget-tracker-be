using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.Auth;

namespace BudgetTracker.Services.AuthServices.Interfaces
{
    public interface ITotpService
    {
        public Task<ServiceStatus<OtpAuthDto>> Entroll2FaAsync(HttpContext context);
        public Task<ServiceStatus<bool>> Enable2FaAsync(
            HttpContext context,
            string code);
        public Task<ServiceStatus<bool>> Disable2FaAsync(
            HttpContext context,
            string code);

    }
}
