using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Infrastructure.Type;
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

        public StatisticsAppService(
            IIncomeRepository incomeRepository,
            IPaymentRepository paymentRepository)
        {
            _incomeRepository = incomeRepository;
            _paymentRepository = paymentRepository;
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
                    throw new Exception($"Repository type '{paymentType}' is unknown");
            }

            return result;
        }

        private decimal SumPaymentResource(
            IEnumerable<PaymentsAssignmentsCategories> payments,
            ResourceEnum type)
        {
            decimal result = 0;
            switch (type)
            {
                case ResourceEnum.PLANNED_PAYMENTS:
                    result = payments
                        .Select(x => x.Payment)
                        .OfType<PlannedPayment>()
                        .Select(x => x.RealPrice)
                        .Sum();
                    break;
                case ResourceEnum.REGULAR_PAYMENTS:
                    var regularPayments = payments
                       .Select(x => x.Payment)
                       .OfType<PaymentModel>();

                    decimal reguralPriceSum = regularPayments
                        .Select(x => x.Price).Sum();
                    decimal reguralRefundSum = regularPayments
                        .Select(x => x.Refund).Sum();

                    result = reguralPriceSum - reguralRefundSum;
                    break;
                default:
                    throw new Exception($"Resource type '{type}' is not supported");
            }

            return result;
        }

        public async Task<ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>> GetBudgetIncomeStatisticsAsync(
            Guid guid)
        {
            var incomeAssignmentEntities = await _incomeRepository
                .GetBudgetIncomeCategoryEntitiesAsync(guid);

            if (incomeAssignmentEntities == null || incomeAssignmentEntities.Count() == 0)
            {
                return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
                {
                    Status = Status.NOT_FOUND,

                };
            }

            var result = incomeAssignmentEntities
                .GroupBy(x => x.Category?.Name)
                .Select(x => new IncomeStatisticsSum
                {
                    CategoryName = x.Key,
                    IncomeSum = x.Sum(x => x.Income.Wage),
                    SavingsSum = x.Sum(x => x.Income.Savings)
                })
                .OrderByDescending(x => x.IncomeSum)
                .ToList();

            var dictionaryResult = TransformToDictionary(result, ResourceEnum.INCOMES);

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
                .GetBudgetIncomeCategoryEntitiesInRangeAsync(
                    from.Value,
                    to.Value);

            if (incomeAssignmentEntities == null || incomeAssignmentEntities.Count() == 0)
            {
                return new ServiceStatus<Dictionary<string, Dictionary<string, decimal>>>
                {
                    Status = Status.NOT_FOUND,

                };
            }

            var result = incomeAssignmentEntities
                .GroupBy(x => x.Category?.Name)
                .Select(x => new IncomeStatisticsSum
                {
                    CategoryName = x.Key,
                    IncomeSum = x.Sum(x => x.Income.Wage),
                    SavingsSum = x.Sum(x => x.Income.Savings)
                })
                .OrderByDescending(x => x.IncomeSum)
                .ToList();

            var dictionaryResult = TransformToDictionary(result, ResourceEnum.INCOMES);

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
                .GetBudgetPaymentCategoryEntitiesInRangeAsync(
                    from.Value,
                    to.Value);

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
                .GetBudgetPaymentCategoryEntitiesInRangeAsync(
                    from.Value,
                    to.Value);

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

        public async Task<ServiceStatus<GetStatsBaseSumDto>> GetBudgetSumAsync(Guid guid)
        {
            var budgetPayments = await _paymentRepository
                .GetBudgetPaymentsBaseAsync(guid);

            var budgetIncomes = await _incomeRepository
                .GetBudgetIncomesAsync(guid);

            if ((budgetIncomes == null || budgetIncomes.Count() == 0)
                && (budgetPayments == null || budgetPayments.Count() == 0))
            {
                return new ServiceStatus<GetStatsBaseSumDto>
                {
                    Status = Status.NOT_FOUND,
                    Result = null
                };
            }

            decimal estimatedSum = budgetPayments
                .OfType<PlannedPayment>()
                .Select(x => x.Estimated)
                .Sum();

            decimal realPriceSum = budgetPayments
                .OfType<PlannedPayment>()
                .Select(x => x.RealPrice)
                .Sum();

            decimal plannedPaidSum = budgetPayments
                .OfType<PlannedPayment>()
                .Where(x => x.IsPaid)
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

            var regularPaidSum = budgetPayments
                .OfType<PaymentModel>()
                .Where(x => x.IsPaid)
                .Select(x => x.Price - x.Refund)
                .Sum();

            decimal wageSum = budgetIncomes
                .Where(x => !x.IsSurplus)
                .Select(x => x.Wage)
                .Sum();

            decimal savingsSum = budgetIncomes
                .Where(x => !x.IsSurplus)
                .Select(x => x.Savings)
                .Sum();

            savingsSum = savingsSum + budgetIncomes
                .Where(x => x.IsSurplus && !x.ForSavings)
                .Select(x => x.Savings)
                .Sum();

            decimal budgetSurplusSum = budgetIncomes
                .Where(x => x.IsSurplus && !x.ForSavings)
                .Select(x => x.Wage)
                .Sum();

            decimal savingsSurplusSum = budgetIncomes
                .Where(x => x.IsSurplus && x.ForSavings)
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
                        RealPrice = realPriceSum,
                        Paid = plannedPaidSum
                    },

                    RegularPayment = new GetStatsBaseSumDto.RegularSum
                    {
                        Price = priceSum,
                        Refund = refundSum,
                        Paid = regularPaidSum
                    },

                    Income = new GetStatsBaseSumDto.IncomeSum
                    {
                        Wage = wageSum,
                        Savings = savingsSum,
                        BudgetSurplus = budgetSurplusSum,
                        SavingsSurplus = savingsSurplusSum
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

            if ((needsPaymentsInBudget == null || needsPaymentsInBudget.Count() == 0)
                && (wantsPaymentsInBudget == null || wantsPaymentsInBudget.Count() == 0)
                && (savingsPaymentsInBudget == null || savingsPaymentsInBudget.Count() == 0)
                && (incomesWithSavingsInBudget == null || incomesWithSavingsInBudget.Count() == 0))
            {
                return new ServiceStatus<GetCategoryStatsSumDto>
                {
                    Status = Status.NOT_FOUND,
                    Result = null
                };
            }

            decimal incomeSavings = incomesWithSavingsInBudget
                .Select(x => x.Savings)
                .Sum();

            needsResult =
                SumPaymentResource(needsPaymentsInBudget!, ResourceEnum.REGULAR_PAYMENTS)
                + SumPaymentResource(needsPaymentsInBudget!, ResourceEnum.PLANNED_PAYMENTS);

            wantsResult = SumPaymentResource(wantsPaymentsInBudget!, ResourceEnum.REGULAR_PAYMENTS)
                + SumPaymentResource(wantsPaymentsInBudget!, ResourceEnum.PLANNED_PAYMENTS);

            savingsResult = SumPaymentResource(savingsPaymentsInBudget!, ResourceEnum.REGULAR_PAYMENTS)
                + SumPaymentResource(savingsPaymentsInBudget!, ResourceEnum.PLANNED_PAYMENTS)
                + incomeSavings;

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

            needsResult =
                SumPaymentResource(needsPaymentsInRange, ResourceEnum.REGULAR_PAYMENTS)
                + SumPaymentResource(needsPaymentsInRange, ResourceEnum.PLANNED_PAYMENTS);

            wantsResult = SumPaymentResource(wantsPaymentsInRange, ResourceEnum.REGULAR_PAYMENTS)
                + SumPaymentResource(wantsPaymentsInRange, ResourceEnum.PLANNED_PAYMENTS);

            savingsResult = SumPaymentResource(savingsPaymentsInRange, ResourceEnum.REGULAR_PAYMENTS)
                + SumPaymentResource(savingsPaymentsInRange, ResourceEnum.PLANNED_PAYMENTS)
                + incomeSavings;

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
