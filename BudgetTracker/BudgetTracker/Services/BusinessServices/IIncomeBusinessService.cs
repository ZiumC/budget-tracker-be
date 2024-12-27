using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Services.BusinessServices
{
    public interface IIncomeBusinessService
    {
        public Task<GetIncomeDto?> GetIncomeAsync(Guid guid);
        public Task<bool?> UpdateIncomeAsync(
            Guid guid, 
            PutIncomeDto incomeDto);
        public Task<bool?> DeleteIncomeAsync(Guid guid);
    }
}
