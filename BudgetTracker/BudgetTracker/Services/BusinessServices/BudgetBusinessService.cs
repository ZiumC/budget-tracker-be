using AutoMapper;
using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Services.DatabaseServices.BudgetService;
using System.Globalization;

namespace BudgetTracker.Services.BusinessServices
{
    public class BudgetBusinessService : IBudgetBusinessService
    {
        private readonly IBudgetDbService _budgetDbService;
        private readonly IMapper _mapper;

        public BudgetBusinessService(
             IMapper mapper,
             IBudgetDbService budgetDbService)
        {
            _mapper = mapper;
            _budgetDbService = budgetDbService;
        }

        public async Task<Guid?> CreateBudgetAsync(DateTime budgetDate)
        {
            var firstDayOfMonth = new DateTime(budgetDate.Year, budgetDate.Month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            string newBudgetName = budgetDate.ToString("MMMM", CultureInfo.InvariantCulture);

            var budgetsRange = await _budgetDbService
                .GetBudgetEntitiesAsync(
                    firstDayOfMonth,
                    lastDayOfMonth,
                    null);

            var existingBudget = budgetsRange?
                .Where(bir => bir.Name == newBudgetName)
                .FirstOrDefault();

            if (existingBudget != null)
            {
                return null;
            }

            return await _budgetDbService
                .CreateBudgetEntityAsync(new Budget
                {
                    Name = newBudgetName,
                    DateStart = firstDayOfMonth,
                    DateEnd = lastDayOfMonth
                });
        }

        public async Task<IEnumerable<GetBudgetDto>?> GetBudgetsAsync(
            int page,
            int pageSize,
            DateTime? fromDate,
            DateTime? toDate,
            string? orderBy)
        {
            var budgetEntities = await _budgetDbService
                .GetBudgetEntitiesAsync(
                    page,
                    pageSize,
                    fromDate,
                    toDate,
                    orderBy);

            return _mapper.Map<GetBudgetDto[]>(budgetEntities);
        }
    }
}
