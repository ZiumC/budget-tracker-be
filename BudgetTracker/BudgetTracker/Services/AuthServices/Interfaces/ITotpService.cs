using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.Auth;

namespace BudgetTracker.Services.AuthServices.Interfaces
{
    public interface ITotpService
    {
        public Task<ServiceStatus<OtpAuthDto>> Entroll2FaAsync(HttpContext context);
    }
}
