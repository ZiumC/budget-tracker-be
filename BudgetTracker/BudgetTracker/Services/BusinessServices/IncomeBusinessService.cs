using AutoMapper;
using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Services.DatabaseServices;

namespace BudgetTracker.Services.BusinessServices
{
    public class IncomeBusinessService : IIncomeBusinessService
    {
        private readonly IMapper _mapper;
        private readonly IIncomeDbService _incomeDbService;

        public IncomeBusinessService(
            IMapper mapper, 
            IIncomeDbService incomeDbService)
        {
            _mapper = mapper;
            _incomeDbService = incomeDbService;
        }

        public async Task<GetIncomeDto?> GetIncomeAsync(Guid guid)
        {
            var incomeEntity = await _incomeDbService
                .GetIncomeEntityAsync(guid);

            return _mapper.Map<GetIncomeDto?>(incomeEntity);
        }

        public async Task<bool?> UpdateIncomeAsync(
            Guid guid, 
            PutIncomeDto incomeDto)
        {
            var incomeEntity = await _incomeDbService
                .GetIncomeEntityAsync(guid);
            if (incomeEntity == null)
            {
                return null;
            }

            Income mappedIncome = _mapper.Map<Income>(incomeDto);

            incomeEntity.Name = mappedIncome.Name;
            incomeEntity.IsSurplus = mappedIncome.IsSurplus;
            incomeEntity.Wage = mappedIncome.Wage;
            incomeEntity.DateUpdated = DateTime.Now;

            return await _incomeDbService
                .UpdateIncomeEntityDataAsync(incomeEntity);
        }

        public async Task<bool?> DeleteIncomeAsync(Guid guid)
        {
            var incomeEntity = await _incomeDbService
                .GetIncomeEntityAsync(guid);

            if (incomeEntity == null)
            {
                return null;
            }

            return await _incomeDbService
                .DeleteIncomeEntityAsync(incomeEntity);
        }
    }
}
