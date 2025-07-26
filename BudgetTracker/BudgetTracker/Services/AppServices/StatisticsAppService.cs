using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.DatabaseModels.Income;
using BudgetTracker.Repositories.Interfaces;
using BudgetTracker.Services.AppServices.Interfaces;

namespace BudgetTracker.Services.AppServices
{
    public class StatisticsAppService : IStatisticsAppService
    {
        private readonly IIncomeRepository _incomeRepository;
        private readonly ICategoryRepository _categoryRepository;

        public StatisticsAppService(
            IIncomeRepository incomeRepository,
            ICategoryRepository categoryRepository)
        {
            _incomeRepository = incomeRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<ServiceStatus<Dictionary<string, decimal>>> GetBudgetIncomeStatisticsAsync(
            Guid guid)
        {
            var incomeAssignmentEntities = await _incomeRepository
                .GetBudgetIncomeWithAssignmentEntitiesAsync(guid);
            if (incomeAssignmentEntities == null)
            {
                return new ServiceStatus<Dictionary<string, decimal>>
                {
                    Status = Status.NOT_FOUND,

                };
            }

            List<Guid> categoryIds = incomeAssignmentEntities.Values
                .Select(v => v?.IdCategory)
                .Where(v => v.HasValue)
                .Select(v => v!.Value)
                .Distinct()
                .ToList();

            List<IncomeCategoryModel> incomeCategories = new List<IncomeCategoryModel>();
            foreach (Guid categoryId in categoryIds)
            {
                var category = await _categoryRepository.GetIncomeCategoryEntityAsync(categoryId);
                if (category != null)
                {
                    incomeCategories.Add(category);
                }
            }

            if (incomeCategories.Count() == 0)
            {
                return new ServiceStatus<Dictionary<string, decimal>>
                {
                    Status = Status.NOT_FOUND,

                };
            }



            return new ServiceStatus<Dictionary<string, decimal>>
            {
                Status = Status.SUCCESS,

            };
        }
    }
}
