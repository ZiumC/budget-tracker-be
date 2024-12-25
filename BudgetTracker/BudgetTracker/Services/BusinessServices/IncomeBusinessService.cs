using AutoMapper;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Services.DatabaseServices;

namespace BudgetTracker.Services.BusinessServices
{
    public class IncomeBusinessService : IIncomeBusinessService
    {
        private readonly IIncomeDbService _incomeDbService;
        private readonly IMapper _mapper;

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
    }
}
