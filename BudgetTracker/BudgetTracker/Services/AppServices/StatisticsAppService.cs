using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Infrastructure.Type;
using BudgetTracker.Models.DatabaseModels;
using BudgetTracker.Models.DatabaseModels.Income;
using BudgetTracker.Models.DatabaseModels.Payment;
using BudgetTracker.Models.Dtos.Statistics;
using BudgetTracker.Models.Records;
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

        private async Task<List<IncomeStatisticsSum>> GroupIncomeSumByCategories(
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
                 .Select(x => new IncomeStatisticsSum
                 {
                     CategoryName = x.Key.Name,
                     IncomeSum = x.Sum(x => x.Income.Wage),
                     SavingsSum = x.Sum(x => x.Income.Savings)

                 })
                 .OrderByDescending(x => x.IncomeSum)
                 .ToList();
        }

        private async Task<List<RegularPaymentStatisticsSum>> GroupReguralPaymentSumByCategories(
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
                 .Select(x => new RegularPaymentStatisticsSum
                 {
                     CategoryName = x.Key.Name,
                     PriceSum = x.Sum(x => x.Payment.Price),
                     RefundSum = x.Sum(x => x.Payment.Refund)

                 })
                 .OrderByDescending(x => x.PriceSum)
                 .ToList();
        }

        private async Task<List<PlannedPaymentStatisticsSum>> GroupPlannedPaymentSumByCategories(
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
                .Select(x => new PlannedPaymentStatisticsSum
                {
                    CategoryName = x.Key.Name,
                    PriceSum = x.Sum(x => x.Payment.RealPrice),
                    EstimatedSum = x.Sum(x => x.Payment.Estimated),
                })
                .OrderByDescending(x => x.PriceSum)
                .ToList();
        }

        private Dictionary<string, Dictionary<string, decimal>> TransformIncomesToDictionary(
            List<IncomeStatisticsSum> groupedIncomes,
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
            List<RegularPaymentStatisticsSum> groupedPayments,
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
            List<PlannedPaymentStatisticsSum> groupedPayments,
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

        private Dictionary<string, Dictionary<string, decimal>> TransformToDictionary(
            IEnumerable<Statistics> resourceStatistics, ResourceEnum paymentType)
        {
            var result = new Dictionary<string, Dictionary<string, decimal>>();

            switch (paymentType)
            {
                case ResourceEnum.REGULAR_PAYMENTS:
                    foreach (var resource in resourceStatistics)
                    {
                        var regularPayment = (RegularPaymentStatisticsSum)resource;
                        result.Add(
                            string.IsNullOrEmpty(resource.CategoryName) ? "Not assigned" : resource.CategoryName,
                            new Dictionary<string, decimal>()
                            {
                                { "PriceSum", regularPayment.PriceSum },
                                { "RefundSum", regularPayment.RefundSum }
                            });
                    }
                    break;
                case ResourceEnum.PLANNED_PAYMENTS:
                    foreach (var resource in resourceStatistics)
                    {
                        var plannedPayment = (PlannedPaymentStatisticsSum)resource;
                        result.Add(
                            string.IsNullOrEmpty(resource.CategoryName) ? "Not assigned" : resource.CategoryName,
                            new Dictionary<string, decimal>()
                            {
                                { "PriceSum", plannedPayment.PriceSum },
                                { "EstimatedSum", plannedPayment.EstimatedSum }
                            });
                    }
                    break;
                case ResourceEnum.INCOMES:
                    foreach (var resource in resourceStatistics)
                    {
                        var income = (IncomeStatisticsSum)resource;
                        result.Add(
                            string.IsNullOrEmpty(resource.CategoryName) ? "Not assigned" : resource.CategoryName,
                            new Dictionary<string, decimal>()
                            {
                                { "IncomeSum", income.IncomeSum },
                                { "SavingsSum", income.SavingsSum }
                            });
                    }
                    break;
                default:
                    throw new Exception($"Payment type {paymentType} is unknown");

            }

            return result;
        }

        private decimal SumPayments(IEnumerable<PaymentsAssignmentsCategories> budgetPayments)
        {
            var regularPayments = budgetPayments
               .Select(x => x.Payment)
               .OfType<PaymentModel>();

            decimal reguralPriceSum = regularPayments
                .Select(x => x.Price).Sum();
            decimal reguralRefundSum = regularPayments
                .Select(x => x.Refund).Sum();

            return reguralPriceSum - reguralRefundSum;
        }

        private decimal SumPlannedPayments(IEnumerable<PaymentsAssignmentsCategories> budgetPayments)
        {
            var plannedPayments = budgetPayments
                .Select(x => x.Payment)
                .OfType<PlannedPayment>();

            return plannedPayments.Select(x => x.RealPrice).Sum();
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
                .GetBudgetPaymentCategoryEntitiesAsync(guid);

            if (paymentAssignmentEntities == null || paymentAssignmentEntities.Count() == 0)
            {
                return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
                {
                    Status = Status.NOT_FOUND,

                };
            }

            var result = paymentAssignmentEntities
                .Where(x => x.Payment is PaymentModel)
                .Select(x => new
                {
                    x.Category,
                    Payment = (PaymentModel)x.Payment
                })
                .GroupBy(x => x.Category?.Name)
                .Select(x => new RegularPaymentStatisticsSum
                {
                    CategoryName = x.Key,
                    PriceSum = x.Sum(x => x.Payment.Price),
                    RefundSum = x.Sum(x => x.Payment.Refund)
                })
                .OrderByDescending(x => x.PriceSum)
                .ToList();

            var dictionaryResult = TransformToDictionary(result, ResourceEnum.REGULAR_PAYMENTS);

            if (dictionaryResult.Count() == 0)
            {
                return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
                {
                    Status = Status.NOT_FOUND,
                };
            }

            return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
            {
                Status = Status.SUCCESS,
                Result = dictionaryResult
            };
        }

        public async Task<ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>> GetBudgetPlannedPaymentStatisticsAsync(
            Guid guid)
        {

            var paymentAssignmentEntities = await _paymentRepository
                .GetBudgetPaymentCategoryEntitiesAsync(guid);

            if (paymentAssignmentEntities == null || paymentAssignmentEntities.Count() == 0)
            {
                return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
                {
                    Status = Status.NOT_FOUND,

                };
            }

            var result = paymentAssignmentEntities
                .Where(x => x.Payment is PlannedPayment)
                .Select(x => new
                {
                    x.Category,
                    Payment = (PlannedPayment)x.Payment
                })
                .GroupBy(x => x.Category?.Name)
                .Select(x => new PlannedPaymentStatisticsSum
                {
                    CategoryName = x.Key,
                    PriceSum = x.Sum(x => x.Payment.RealPrice),
                    EstimatedSum = x.Sum(x => x.Payment.Estimated)
                })
                .OrderByDescending(x => x.PriceSum)
                .ToList();

            var dictionaryResult = TransformToDictionary(result, ResourceEnum.PLANNED_PAYMENTS);

            if (dictionaryResult.Count() == 0)
            {
                return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
                {
                    Status = Status.NOT_FOUND,
                };
            }

            return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
            {
                Status = Status.SUCCESS,
                Result = dictionaryResult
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

        public async Task<ServiceStatus<GetStatsBaseSumDto>> GetBudgetSumAsync(Guid guid)
        {
            var budgetPayments = await _paymentRepository
                .GetBudgetPaymentsBaseAsync(guid);

            var budgetIncomes = await _incomeRepository
                .GetBudgetIncomesAsync(guid);

            decimal estimatedSum = budgetPayments
                .OfType<PlannedPayment>()
                .Select(x => x.Estimated)
                .Sum();

            decimal realPriceSum = budgetPayments
                .OfType<PlannedPayment>()
                .Select(x => x.RealPrice)
                .Sum();

            decimal priceSum = budgetPayments
                .OfType<PaymentModel>()
                .Select(x => x.Price)
                .Sum();

            decimal refundSum = budgetPayments
                .OfType<PaymentModel>()
                .Select(x => x.Refund)
                .Sum();

            decimal wageSum = budgetIncomes
                .Select(x => x.Wage)
                .Sum();

            decimal savingsSum = budgetIncomes
                .Select(x => x.Savings)
                .Sum();

            return new ServiceStatus<GetStatsBaseSumDto>
            {
                Status = Status.SUCCESS,
                Result = new GetStatsBaseSumDto
                {
                    PlannedPayment = new GetStatsBaseSumDto.PlannedSum
                    {
                        Estimated = estimatedSum,
                        RealPrice = realPriceSum
                    },

                    RegularPayment = new GetStatsBaseSumDto.RegularSum
                    {
                        Price = priceSum,
                        Refund = refundSum
                    },

                    Income = new GetStatsBaseSumDto.IncomeSum
                    {
                        Wage = wageSum,
                        Savings = savingsSum
                    }
                }
            };
        }

        public async Task<ServiceStatus<GetCategoryStatsSumDto>> GetBudgetCategoryStatisticsAsync(Guid guid)
        {
            decimal needsResult = 0;
            decimal wantsResult = 0;
            decimal savingsResult = 0;

            var needsPaymentsInBudget = await _paymentRepository
                .GetPaidPaymentsInBudgetAsync(
                    guid,
                    PaymentCategoryEnum.NEEDS);

            var wantsPaymentsInBudget = await _paymentRepository
                .GetPaidPaymentsInBudgetAsync(
                    guid,
                    PaymentCategoryEnum.WANTS);

            var savingsPaymentsInBudget = await _paymentRepository
                .GetPaidPaymentsInBudgetAsync(
                    guid,
                    PaymentCategoryEnum.SAVINGS);

            var incomesWithSavingsInBudget = await _incomeRepository
                .GetIncomesWithSavingsInBudgetAsync(guid);

            decimal incomeSavings = incomesWithSavingsInBudget
                .Select(x => x.Savings)
                .Sum();

            needsResult = SumPayments(needsPaymentsInBudget) + SumPlannedPayments(needsPaymentsInBudget);
            wantsResult = SumPayments(wantsPaymentsInBudget) + SumPlannedPayments(wantsPaymentsInBudget);
            savingsResult = SumPayments(savingsPaymentsInBudget) + SumPlannedPayments(savingsPaymentsInBudget) + incomeSavings;

            return new ServiceStatus<GetCategoryStatsSumDto>()
            {
                Status = Status.SUCCESS,
                Result = new GetCategoryStatsSumDto
                {
                    Needs = needsResult,
                    Wants = wantsResult,
                    Savings = savingsResult,
                }
            };
        }

        public async Task<ServiceStatus<GetCategoryStatsSumDto>> GetBudgetCategoryStatisticsAsync(
            string fromDate,
            string toDate)
        {
            DateTime? from = ParameterUtils.ParseDate(fromDate);
            DateTime? to = ParameterUtils.ParseDate(toDate);

            if (!from.HasValue || !to.HasValue)
            {
                return new ServiceStatus<GetCategoryStatsSumDto>
                {
                    Status = Status.VALIDATION_FAILURE,
                    Message = "Dates error"
                };
            }

            decimal needsResult = 0;
            decimal wantsResult = 0;
            decimal savingsResult = 0;

            var needsPaymentsInRange = await _paymentRepository
                .GePaidPaymentsInBudgetRangeAsync(
                    from.Value,
                    to.Value,
                    PaymentCategoryEnum.NEEDS);

            var wantsPaymentsInRange = await _paymentRepository
                .GePaidPaymentsInBudgetRangeAsync(
                    from.Value,
                    to.Value,
                    PaymentCategoryEnum.WANTS);

            var savingsPaymentsInRange = await _paymentRepository
                .GePaidPaymentsInBudgetRangeAsync(
                    from.Value,
                    to.Value,
                    PaymentCategoryEnum.SAVINGS);

            var incomesWithSavingsInRange = await _incomeRepository
                .GetIncomesWithSavingsInRangeAsync(
                    from.Value,
                    to.Value);

            decimal incomeSavings = incomesWithSavingsInRange
                .Select(x => x.Savings)
                .Sum();

            needsResult = SumPayments(needsPaymentsInRange) + SumPlannedPayments(needsPaymentsInRange);
            wantsResult = SumPayments(wantsPaymentsInRange) + SumPlannedPayments(wantsPaymentsInRange);
            savingsResult = SumPayments(savingsPaymentsInRange) + SumPlannedPayments(savingsPaymentsInRange) + incomeSavings;

            return new ServiceStatus<GetCategoryStatsSumDto>()
            {
                Status = Status.SUCCESS,
                Result = new GetCategoryStatsSumDto
                {
                    Needs = needsResult,
                    Wants = wantsResult,
                    Savings = savingsResult,
                }
            };
        }
    }
}
