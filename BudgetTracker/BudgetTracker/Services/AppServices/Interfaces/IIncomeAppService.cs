using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Services.AppServices.Interfaces
{
    public interface IIncomeAppService
    {
        public Task<ServiceStatus<GetIncomeDto>> GetIncomeAsync(Guid guid);
        public Task<ServiceStatus<bool>> UpdateIncomeAsync(
            Guid guid,
            PutIncomeDto incomeDto);
        public Task<ServiceStatus<bool>> DeleteIncomeWithAssignmentAsync(Guid guid);
        public Task<ServiceStatus<GetIncomeAssignmentDto>> GetIncomeCategoryAssignmentAsync(Guid guid);
    }
}
