using AutoMapper;
using BudgetTracker.Infrastructure.Requests.Utils;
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

        public async Task<GetBudgetDto?> GetBudgetAsync(Guid guid)
        {
            var budgetEntity = await _budgetDbService
                .GetBudgetEntityAsync(guid);

            return _mapper.Map<GetBudgetDto?>(budgetEntity);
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
            string? fromDate,
            string? toDate,
            string? orderBy)
        {
            DateTime? from = ParameterUtils.ParseDate(fromDate);
            DateTime? to = ParameterUtils.ParseDate(toDate);

            var budgetEntities = await _budgetDbService
                .GetBudgetEntitiesAsync(
                    page,
                    pageSize,
                    from,
                    to,
                    orderBy);

            return _mapper.Map<GetBudgetDto[]?>(budgetEntities);
        }
    }
}
