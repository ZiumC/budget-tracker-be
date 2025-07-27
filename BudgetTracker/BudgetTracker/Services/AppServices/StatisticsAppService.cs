using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.DatabaseModels;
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

            var categoryIds = incomeAssignmentEntities.Values
                .Select(v => v?.IdCategory)
                .Distinct()
                .ToList();

            List<CategoryModel> incomeCategories = new List<CategoryModel>();
            foreach (var categoryId in categoryIds)
            {
                if (categoryId.HasValue)
                {
                    var category = await _categoryRepository
                        .GetIncomeCategoryEntityAsync(categoryId.Value);
                    if (category != null)
                    {
                        incomeCategories.Add(category);
                    }
                }
            }

            var sumByCategories = incomeAssignmentEntities
                .Where(x => x.Value != null)
                .Join(incomeCategories,
                iae => iae.Value!.IdCategory,
                ic => ic.Id,
                (assignment, category) => new
                {
                    Category = category,
                    Income = assignment.Key
                })
                .ToList()
                .GroupBy(x => x.Category)
                .Select(x => new
                {
                    CategoryName = x.Key.Name,
                    Sum = x.Sum(x => x.Income.Wage)
                })
                .OrderByDescending(x => x.Sum)
                .ToList();

            decimal sumByNonCategory = incomeAssignmentEntities
                .Where(iae => iae.Value == null)
                .Sum(x => x.Key.Wage);

            var result = new Dictionary<string, decimal>();
            foreach (var sumByCategory in sumByCategories)
            {
                result.Add(sumByCategory.CategoryName, sumByCategory.Sum);
            }

            if (sumByNonCategory > 0)
            {
                result.Add("Not assigned", sumByNonCategory);
            }

            if (result.Count() == 0)
            {
                return new ServiceStatus<Dictionary<string, decimal>>
                {
                    Status = Status.NOT_FOUND,
                };
            }

            return new ServiceStatus<Dictionary<string, decimal>>
            {
                Status = Status.SUCCESS,
                Result = result
            };
        }
    }
}
