using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.DatabaseModels;
using BudgetTracker.Models.DatabaseModels.Income;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Repositories.Interfaces;
using BudgetTracker.Services.AppServices.Interfaces;

namespace BudgetTracker.Services.AppServices
{
    public class StatisticsAppService : IStatisticsAppService
    {
        private readonly IIncomeRepository _incomeRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly ICategoryRepository _categoryRepository;

        public StatisticsAppService(
            IIncomeRepository incomeRepository,
            ICategoryRepository categoryRepository,
            IPaymentRepository paymentRepository)
        {
            _incomeRepository = incomeRepository;
            _categoryRepository = categoryRepository;
            _paymentRepository = paymentRepository;
        }

        private async Task<List<CategoryModel>> GetUniqueIncomeCategories(List<Guid?> values)
        {
            var categoryIds = values
                .Distinct()
                .ToList();

            List<CategoryModel> categories = new List<CategoryModel>();
            foreach (var categoryId in categoryIds)
            {
                if (categoryId.HasValue)
                {

                    var category = await _categoryRepository
                        .GetIncomeCategoryEntityAsync(categoryId.Value);

                    if (category != null)
                    {
                        categories.Add(category);
                    }
                }
            }
            return categories;
        }

        private async Task<List<CategoryModel>> GetUniquePaymentCategories(List<Guid?> values)
        {
            var categoryIds = values
                .Distinct()
                .ToList();

            List<CategoryModel> categories = new List<CategoryModel>();
            foreach (var categoryId in categoryIds)
            {
                if (categoryId.HasValue)
                {

                    var category = await _categoryRepository
                        .GetPaymentCategoryEntityAsync(categoryId.Value);

                    if (category != null)
                    {
                        categories.Add(category);
                    }
                }
            }
            return categories;
        }

        private async Task<List<IncomeStatisticsDto>> GroupIncomeSumByCategories(
            Dictionary<IncomeModel, IncomeCategoryAssignmentModel?> incomeDictionary)
        {
            List<Guid?> categoryIds = incomeDictionary.Values
                .Select(v => v?.IdCategory)
                .ToList();
            List<CategoryModel> incomeCategories = await GetUniqueIncomeCategories(categoryIds);

            return incomeDictionary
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
                 .Select(x => new IncomeStatisticsDto
                 {
                     CategoryName = x.Key.Name,
                     IncomeSum = x.Sum(x => x.Income.Wage),
                     SavingsSum = x.Sum(x => x.Income.Savings)

                 })
                 .OrderByDescending(x => x.IncomeSum)
                 .ToList();
        }

        private Dictionary<string, Dictionary<string, decimal>> TransformToDictionary(
            List<IncomeStatisticsDto> groupedIncomes,
            Dictionary<IncomeModel, IncomeCategoryAssignmentModel?> incomeDictionary)
        {
            var result = new Dictionary<string, Dictionary<string, decimal>>();
            foreach (var sumByCategory in groupedIncomes)
            {
                result.Add(sumByCategory.CategoryName, new Dictionary<string, decimal>()
                {
                    { "IncomeSum", sumByCategory.IncomeSum },
                    { "SavingsSum", sumByCategory.SavingsSum }
                });
            }

            var uncategorisedIncomes = incomeDictionary
                .Where(i => i.Value == null);

            if (uncategorisedIncomes.Count() > 0)
            {
                decimal incomeSum = uncategorisedIncomes.Sum(x => x.Key.Wage);
                decimal savingsSum = uncategorisedIncomes.Sum(x => x.Key.Savings);
                result.Add("Not assigned",
                    new Dictionary<string, decimal>()
                    {
                        { "IncomeSum", incomeSum },
                        { "SavingsSum", savingsSum }
                    });
            }

            return result;
        }

        public async Task<ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>> GetBudgetIncomeStatisticsAsync(
            Guid guid)
        {
            var incomeAssignmentEntities = await _incomeRepository
                .GetBudgetIncomeWithAssignmentEntitiesAsync(guid);

            if (incomeAssignmentEntities == null)
            {
                return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
                {
                    Status = Status.NOT_FOUND,

                };
            }

            //List<Guid?> categoryIds = incomeAssignmentEntities.Values
            //    .Select(v => v?.IdCategory)
            //    .ToList();
            //List<CategoryModel> incomeCategories = await GetUniqueIncomeCategories(categoryIds);

            //var sumByCategories = incomeAssignmentEntities
            //    .Where(x => x.Value != null)
            //    .Join(incomeCategories,
            //    iae => iae.Value!.IdCategory,
            //    ic => ic.Id,
            //    (assignment, category) => new
            //    {
            //        Category = category,
            //        Income = assignment.Key
            //    })
            //    .ToList()
            //    .GroupBy(x => x.Category)
            //    .Select(x => new
            //    {
            //        CategoryName = x.Key.Name,
            //        IncomeSum = x.Sum(x => x.Income.Wage),
            //        SavingsSum = x.Sum(x => x.Income.Savings)

            //    })
            //    .OrderByDescending(x => x.IncomeSum)
            //    .ToList();

            //var uncategorizedIncomess = incomeAssignmentEntities
            //    .Where(iae => iae.Value == null);

            //var result = new Dictionary<string, Dictionary<string, decimal>>();
            //foreach (var sumByCategory in sumByCategories)
            //{
            //    result.Add(sumByCategory.CategoryName, new Dictionary<string, decimal>()
            //    {
            //        { "IncomeSum", sumByCategory.IncomeSum },
            //        { "SavingsSum", sumByCategory.SavingsSum }
            //    });
            //}

            //if (uncategorizedIncomess.Count() > 0)
            //{
            //    decimal incomeSum = uncategorizedIncomess.Sum(x => x.Key.Wage);
            //    decimal savingsSum = uncategorizedIncomess.Sum(x => x.Key.Savings);
            //    result.Add("Not assigned",
            //        new Dictionary<string, decimal>()
            //        {
            //            { "IncomeSum", incomeSum },
            //            { "SavingsSum", savingsSum }
            //        });
            //}

            var groupedIncomeByCategories = await GroupIncomeSumByCategories(incomeAssignmentEntities);

            var result = TransformToDictionary(
                groupedIncomeByCategories,
                incomeAssignmentEntities);

            if (result.Count() == 0)
            {
                return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
                {
                    Status = Status.NOT_FOUND,
                };
            }

            return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
            {
                Status = Status.SUCCESS,
                Result = result
            };
        }

        public async Task<ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>> GetBudgetReguralPaymentStatisticsAsync(
            Guid guid)
        {
            var paymentAssignmentEntities = await _paymentRepository
                .GetBudgetReguralPaymentWithAssignmentEntitiesAsync(guid);

            if (paymentAssignmentEntities == null)
            {
                return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
                {
                    Status = Status.NOT_FOUND,

                };
            }

            List<Guid?> categoryIds = paymentAssignmentEntities.Values
                .Select(v => v?.IdCategory)
                .ToList();
            List<CategoryModel> paymentCategories = await GetUniquePaymentCategories(categoryIds);

            var sumByCategories = paymentAssignmentEntities
                .Where(x => x.Value != null)
                .Join(paymentCategories,
                iae => iae.Value!.IdCategory,
                ic => ic.Id,
                (assignment, category) => new
                {
                    Category = category,
                    Payment = assignment.Key
                })
                .GroupBy(x => x.Category)
                .Select(x => new
                {
                    CategoryName = x.Key.Name,
                    PriceSum = x.Sum(x => x.Payment.Price),
                    RefundSum = x.Sum(x => x.Payment.Refund),
                })
                .OrderByDescending(x => x.PriceSum)
                .ToList();

            var result = new Dictionary<string, Dictionary<string, decimal>>();
            foreach (var sumByCategory in sumByCategories)
            {
                result.Add(sumByCategory.CategoryName,
                    new Dictionary<string, decimal>()
                    {
                        { "PriceSum", sumByCategory.PriceSum },
                        { "RefundSum", sumByCategory.RefundSum }
                    });
            }

            var uncategorizedPayments = paymentAssignmentEntities
                .Where(iae => iae.Value == null);

            if (uncategorizedPayments.Count() > 0)
            {
                decimal priceSum = uncategorizedPayments.Sum(x => x.Key.Price);
                decimal refundSum = uncategorizedPayments.Sum(x => x.Key.Refund);
                result.Add("Not assigned",
                    new Dictionary<string, decimal>()
                    {
                        { "PriceSum", priceSum },
                        { "RefundSum", refundSum }
                    });
            }

            if (result.Count() == 0)
            {
                return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
                {
                    Status = Status.NOT_FOUND,
                };
            }

            return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
            {
                Status = Status.SUCCESS,
                Result = result
            };
        }

        public async Task<ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>> GetBudgetPlannedPaymentStatisticsAsync(
            Guid guid)
        {
            var paymentAssignmentEntities = await _paymentRepository
             .GetBudgetPlannedPaymentWithAssignmentEntitiesAsync(guid);

            if (paymentAssignmentEntities == null)
            {
                return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
                {
                    Status = Status.NOT_FOUND,

                };
            }

            List<Guid?> categoryIds = paymentAssignmentEntities.Values
                .Select(v => v?.IdCategory)
                .ToList();
            List<CategoryModel> paymentCategories = await GetUniquePaymentCategories(categoryIds);

            var sumByCategories = paymentAssignmentEntities
                .Where(x => x.Value != null)
                .Join(paymentCategories,
                iae => iae.Value!.IdCategory,
                ic => ic.Id,
                (assignment, category) => new
                {
                    Category = category,
                    Payment = assignment.Key
                })
                .GroupBy(x => x.Category)
                .Select(x => new
                {
                    CategoryName = x.Key.Name,
                    PriceSum = x.Sum(x => x.Payment.RealPrice),
                    EstimatedSum = x.Sum(x => x.Payment.Estimated),
                })
                .OrderByDescending(x => x.PriceSum)
                .ToList();

            var result = new Dictionary<string, Dictionary<string, decimal>>();
            foreach (var sumByCategory in sumByCategories)
            {
                result.Add(sumByCategory.CategoryName,
                    new Dictionary<string, decimal>()
                    {
                        { "PriceSum", sumByCategory.PriceSum },
                        { "EstimatedSum", sumByCategory.EstimatedSum }
                    });
            }

            var uncategorizedPayments = paymentAssignmentEntities
                .Where(iae => iae.Value == null);

            if (uncategorizedPayments.Count() > 0)
            {
                decimal priceSum = uncategorizedPayments.Sum(x => x.Key.RealPrice);
                decimal EstimatedSum = uncategorizedPayments.Sum(x => x.Key.Estimated);
                result.Add("Not assigned",
                    new Dictionary<string, decimal>()
                    {
                        { "PriceSum", priceSum },
                        { "EstimatedSum", EstimatedSum }
                    });
            }

            if (result.Count() == 0)
            {
                return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
                {
                    Status = Status.NOT_FOUND,

                };
            }

            return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
            {
                Status = Status.SUCCESS,
                Result = result
            };
        }

        public async Task<ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>> GetIncomeStatsInRangeAsync(
            string fromDate,
            string toDate)
        {
            DateTime? from = ParameterUtils.ParseDate(fromDate);
            DateTime? to = ParameterUtils.ParseDate(toDate);

            if (!from.HasValue || !to.HasValue)
            {
                return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
                {
                    Status = Status.VALIDATION_FAILURE,
                    Message = "Date error"
                };
            }

            var incomeAssignmentEntities = await _incomeRepository
                .GetIncomeWithAssignmentEntitiesInRangeAsync(
                    from.Value,
                    to.Value);

            if (incomeAssignmentEntities == null || incomeAssignmentEntities.Count() == 0)
            {
                return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
                {
                    Status = Status.NOT_FOUND,
                };
            }

            var groupedIncomeByCategories = await GroupIncomeSumByCategories(incomeAssignmentEntities);

            var result = TransformToDictionary(
                groupedIncomeByCategories,
                incomeAssignmentEntities);

            if (result.Count() == 0)
            {
                return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
                {
                    Status = Status.NOT_FOUND,
                };
            }

            return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
            {
                Status = Status.SUCCESS,
                Result = result
            };
        }
    }
}
