using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Services.AppServices.Interfaces
{
    public interface IIncomeAppService
    {
        public Task<ServiceStatus<GetIncomeDto>> GetIncomeAsync(Guid guid);
        public Task<bool?> UpdateIncomeAsync(
            Guid guid,
            PutIncomeDto incomeDto);
        public Task<bool?> DeleteIncomeAsync(Guid guid);
    }
}
