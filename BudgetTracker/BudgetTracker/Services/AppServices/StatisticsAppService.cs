using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.DatabaseModels;
using BudgetTracker.Models.DatabaseModels.Income;
using BudgetTracker.Models.DatabaseModels.Payment;
using BudgetTracker.Models.Dtos.Statistics;
using BudgetTracker.Repositories.Interfaces;
using BudgetTracker.Services.AppServices.Interfaces;

namespace BudgetTracker.Services.AppServices
{
    public class StatisticsAppService : IStatisticsAppService
    {
        private readonly IIncomeRepository _incomeRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IBudgetRepository _budgetRepository;

        public StatisticsAppService(
            IIncomeRepository incomeRepository,
            ICategoryRepository categoryRepository,
            IPaymentRepository paymentRepository,
            IBudgetRepository budgetRepository)
        {
            _incomeRepository = incomeRepository;
            _categoryRepository = categoryRepository;
            _paymentRepository = paymentRepository;
            _budgetRepository = budgetRepository;
        }

        private async Task<List<CategoryModel>> UniqueIncomeCategories(List<Guid?> values)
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

        private async Task<List<CategoryModel>> UniquePaymentCategories(List<Guid?> values)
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

        private async Task<List<IncomeStatsDto>> GroupIncomeSumByCategories(
            Dictionary<IncomeModel, IncomeCategoryAssignmentModel?> incomeDictionary)
        {
            List<Guid?> categoryIds = incomeDictionary.Values
                .Select(v => v?.IdCategory)
                .ToList();
            List<CategoryModel> incomeCategories = await UniqueIncomeCategories(categoryIds);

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
                 .Select(x => new IncomeStatsDto
                 {
                     CategoryName = x.Key.Name,
                     IncomeSum = x.Sum(x => x.Income.Wage),
                     SavingsSum = x.Sum(x => x.Income.Savings)

                 })
                 .OrderByDescending(x => x.IncomeSum)
                 .ToList();
        }

        private async Task<List<ReguralPaymentStatsDto>> GroupReguralPaymentSumByCategories(
            Dictionary<PaymentModel, PaymentCategoryAssignmentModel?> paymentDictionary)
        {
            List<Guid?> categoryIds = paymentDictionary.Values
                .Select(v => v?.IdCategory)
                .ToList();
            List<CategoryModel> paymentCategories = await UniquePaymentCategories(categoryIds);

            return paymentDictionary
                 .Where(x => x.Value != null)
                 .Join(paymentCategories,
                 pac => pac.Value!.IdCategory,
                 pc => pc.Id,
                 (assignment, category) => new
                 {
                     Category = category,
                     Payment = assignment.Key
                 })
                 .ToList()
                 .GroupBy(x => x.Category)
                 .Select(x => new ReguralPaymentStatsDto
                 {
                     CategoryName = x.Key.Name,
                     PriceSum = x.Sum(x => x.Payment.Price),
                     RefundSum = x.Sum(x => x.Payment.Refund)

                 })
                 .OrderByDescending(x => x.PriceSum)
                 .ToList();
        }

        private async Task<List<PlannedPaymentStatsDto>> GroupPlannedPaymentSumByCategories(
            Dictionary<PlannedPayment, PaymentCategoryAssignmentModel?> paymentDictionary)
        {
            List<Guid?> categoryIds = paymentDictionary.Values
                .Select(v => v?.IdCategory)
                .ToList();
            List<CategoryModel> paymentCategories = await UniquePaymentCategories(categoryIds);

            return paymentDictionary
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
                .Select(x => new PlannedPaymentStatsDto
                {
                    CategoryName = x.Key.Name,
                    PriceSum = x.Sum(x => x.Payment.RealPrice),
                    EstimatedSum = x.Sum(x => x.Payment.Estimated),
                })
                .OrderByDescending(x => x.PriceSum)
                .ToList();
        }

        private Dictionary<string, Dictionary<string, decimal>> TransformIncomesToDictionary(
            List<IncomeStatsDto> groupedIncomes,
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

        private Dictionary<string, Dictionary<string, decimal>> TransformReguralPaymentsToDictionary(
            List<ReguralPaymentStatsDto> groupedPayments,
            Dictionary<PaymentModel, PaymentCategoryAssignmentModel?> paymentDictionary)
        {
            var result = new Dictionary<string, Dictionary<string, decimal>>();
            foreach (var sumByCategory in groupedPayments)
            {
                result.Add(sumByCategory.CategoryName, new Dictionary<string, decimal>()
                 {
                     { "PriceSum", sumByCategory.PriceSum },
                     { "RefundSum", sumByCategory.RefundSum }
                 });
            }

            var uncategorisedIncomes = paymentDictionary
                .Where(i => i.Value == null);

            if (uncategorisedIncomes.Count() > 0)
            {
                decimal incomeSum = uncategorisedIncomes.Sum(x => x.Key.Price);
                decimal savingsSum = uncategorisedIncomes.Sum(x => x.Key.Refund);
                result.Add("Not assigned",
                    new Dictionary<string, decimal>()
                    {
                        { "PriceSum", incomeSum },
                        { "RefundSum", savingsSum }
                    });
            }

            return result;
        }

        private Dictionary<string, Dictionary<string, decimal>> TransformPlannedPaymentsToDictionary(
            List<PlannedPaymentStatsDto> groupedPayments,
            Dictionary<PlannedPayment, PaymentCategoryAssignmentModel?> paymentDictionary)
        {
            var result = new Dictionary<string, Dictionary<string, decimal>>();
            foreach (var sumByCategory in groupedPayments)
            {
                result.Add(sumByCategory.CategoryName, new Dictionary<string, decimal>()
                 {
                     { "PriceSum", sumByCategory.PriceSum },
                     { "EstimatedSum", sumByCategory.EstimatedSum }
                 });
            }

            var uncategorisedIncomes = paymentDictionary
                .Where(i => i.Value == null);

            if (uncategorisedIncomes.Count() > 0)
            {
                decimal incomeSum = uncategorisedIncomes.Sum(x => x.Key.Estimated);
                decimal savingsSum = uncategorisedIncomes.Sum(x => x.Key.RealPrice);
                result.Add("Not assigned",
                    new Dictionary<string, decimal>()
                    {
                        { "PriceSum", savingsSum },
                        { "EstimatedSum", incomeSum }
                    });
            }

            return result;
        }

        public async Task<ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>> GetBudgetIncomeStatisticsAsync(
            Guid guid)
        {
            var incomeAssignmentEntities = await _incomeRepository
                .GetBudgetIncomeWithAssignmentEntitiesAsync(guid);

            if (incomeAssignmentEntities == null || incomeAssignmentEntities.Count() == 0)
            {
                return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
                {
                    Status = Status.NOT_FOUND,

                };
            }

            var groupedIncomeByCategories = await GroupIncomeSumByCategories(incomeAssignmentEntities);
            var result = TransformIncomesToDictionary(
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

            if (paymentAssignmentEntities == null || paymentAssignmentEntities.Count() == 0)
            {
                return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
                {
                    Status = Status.NOT_FOUND,

                };
            }

            var groupedPaymentsByCategories = await GroupReguralPaymentSumByCategories(paymentAssignmentEntities);
            var result = TransformReguralPaymentsToDictionary(
                groupedPaymentsByCategories,
                paymentAssignmentEntities);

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

            if (paymentAssignmentEntities == null || paymentAssignmentEntities.Count() == 0)
            {
                return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
                {
                    Status = Status.NOT_FOUND,

                };
            }

            var groupedPaymentsByCategories = await GroupPlannedPaymentSumByCategories(paymentAssignmentEntities);
            var result = TransformPlannedPaymentsToDictionary(
                groupedPaymentsByCategories,
                paymentAssignmentEntities);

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

            var result = TransformIncomesToDictionary(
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

        public async Task<ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>> GetReguralPaymentStatsInRangeAsync(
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

            var paymentAssignmentEntities = await _paymentRepository
                .GetReguralPaymentWithAssignmentEntitiesInRangeAsync(
                    from.Value,
                    to.Value);

            if (paymentAssignmentEntities == null || paymentAssignmentEntities.Count() == 0)
            {
                return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
                {
                    Status = Status.NOT_FOUND,
                };
            }

            var groupedPaymentsByCategories = await GroupReguralPaymentSumByCategories(paymentAssignmentEntities);
            var result = TransformReguralPaymentsToDictionary(
                groupedPaymentsByCategories,
                paymentAssignmentEntities);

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

        public async Task<ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>> GetPlannedPaymentStatsInRangeAsync(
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

            var paymentAssignmentEntities = await _paymentRepository
                .GetPlannedPaymentWithAssignmentEntitiesInRangeAsync(
                    from.Value,
                    to.Value);

            if (paymentAssignmentEntities == null || paymentAssignmentEntities.Count() == 0)
            {
                return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
                {
                    Status = Status.NOT_FOUND,
                };
            }

            var groupedPaymentsByCategories = await GroupPlannedPaymentSumByCategories(paymentAssignmentEntities);
            var result = TransformPlannedPaymentsToDictionary(
                groupedPaymentsByCategories,
                paymentAssignmentEntities);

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

        public async Task<ServiceStatus<StatisticsDto>> GetBudgetSumAsync(Guid guid)
        {
            var budgetPlannedPaymentEstimateSum = await _budgetRepository
                .GetBudgetPlannedPaymentEstimatedSumAsync(guid);
            var budgetPlannedPaymentRealPriceSum = await _budgetRepository
                .GetBudgetPlannedPaymentRealPriceSumAsync(guid);

            var budgetRegularPaymentPriceSum = await _budgetRepository
                .GetBudgetRegularPaymentPriceSumAsync(guid);
            var budgetRegularPaymentRefundSum = await _budgetRepository
                .GetBudgetRegularPaymentRefundSumAsync(guid);

            var budgetIncomeWageSum = await _budgetRepository
                .GetBudgetIncomeWageSumAsync(guid);
            var budgetIncomeSavingsSum = await _budgetRepository
                .GetBudgetIncomeSavingsSumAsync(guid);

            return new ServiceStatus<StatisticsDto>
            {
                Status = Status.SUCCESS,
                Result = new StatisticsDto
                {
                    PlannedPayment = new StatisticsDto.PlannedPaymentStats
                    {
                        Estimated = budgetPlannedPaymentEstimateSum,
                        RealPrice = budgetPlannedPaymentRealPriceSum
                    },

                    RegularPayment = new StatisticsDto.RegularPaymentStats
                    {
                        Price = budgetRegularPaymentPriceSum,
                        Refund = budgetRegularPaymentRefundSum
                    },

                    Income = new StatisticsDto.IncomeStats
                    {
                        Wage = budgetIncomeWageSum,
                        Savings = budgetIncomeSavingsSum
                    }
                }
            };
        }

        public async Task<ServiceStatus<CategoryStatisticsDto>> GetBudgetCategoryStatisticsAsync(Guid guid)
        {
            var budgetNeedsPayments = await _budgetRepository
                .GetBudgetNeedsCategorySumAsync(guid);

            throw new NotImplementedException();
        }
    }
}
