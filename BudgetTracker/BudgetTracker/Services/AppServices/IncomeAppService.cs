using AutoMapper;
using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Repositories.Interfaces;
using BudgetTracker.Services.AppServices.Interfaces;

namespace BudgetTracker.Services.AppServices
{
    public class IncomeAppService : IIncomeAppService
    {
        private readonly IMapper _mapper;
        private readonly IIncomeRepository _incomeDbService;

        public IncomeAppService(
            IMapper mapper,
            IIncomeRepository incomeDbService)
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

            IncomeModel mappedIncome = _mapper.Map<IncomeModel>(incomeDto);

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
