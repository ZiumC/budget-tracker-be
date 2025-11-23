using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Infrastructure.Statistics;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Infrastructure.Type;
using BudgetTracker.Models.DatabaseModels.MainDb.Payment;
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
        private readonly IBudgetRepository _budgetRepository;

        public StatisticsAppService(
            IIncomeRepository incomeRepository,
            IPaymentRepository paymentRepository,
            IBudgetRepository budgetRepository)
        {
            _incomeRepository = incomeRepository;
            _paymentRepository = paymentRepository;
            _budgetRepository = budgetRepository;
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
                    IncomeSum = x.Sum(x => x.Income.Earnings),
                    SavingsSum = x.Sum(x => x.Income.Savings)
                })
                .OrderByDescending(x => x.IncomeSum)
                .ToList();

            var dictionaryResult = StatisticUtils.IncomesToDictionary(result);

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
                .Where(x => x.Payment is RegularPaymentModel)
                .Select(x => new
                {
                    x.Category,
                    Payment = (RegularPaymentModel)x.Payment
                })
                .GroupBy(x => x.Category?.Name)
                .Select(x => new RegularPaymentStatisticsSum
                {
                    CategoryName = x.Key,
                    PriceSum = x.Sum(x => x.Payment.Price),
                    RefundSum = x.Sum(x => x.Payment.Split)
                })
                .OrderByDescending(x => x.PriceSum)
                .ToList();

            var dictionaryResult = StatisticUtils.RegularPaymentsToDictionary(result);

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
                .Where(x => x.Payment is PlannedPaymentModel)
                .Select(x => new
                {
                    x.Category,
                    Payment = (PlannedPaymentModel)x.Payment
                })
                .GroupBy(x => x.Category?.Name)
                .Select(x => new PlannedPaymentStatisticsSum
                {
                    CategoryName = x.Key,
                    PriceSum = x.Sum(x => x.Payment.Actual),
                    EstimatedSum = x.Sum(x => x.Payment.Estimated)
                })
                .OrderByDescending(x => x.PriceSum)
                .ToList();

            var dictionaryResult = StatisticUtils.PlannedPaymentsToDictionary(result);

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

        public async Task<ServiceStatus<GetCategoryStatisticsSumDto>> GetBudgetCategoryStatisticsAsync(Guid guid)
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
                return new ServiceStatus<GetCategoryStatisticsSumDto>
                {
                    Status = Status.NOT_FOUND,
                    Result = null
                };
            }

            BudgetStatistics statistics = new BudgetStatistics();

            decimal incomeSavings = incomesWithSavingsInBudget
                .Select(x => x.Savings)
                .Sum();

            needsResult = statistics.SumRegularPayments(needsPaymentsInBudget)
                + statistics.SumPlannedPayments(needsPaymentsInBudget);

            wantsResult = statistics.SumRegularPayments(wantsPaymentsInBudget)
                + statistics.SumPlannedPayments(wantsPaymentsInBudget);

            savingsResult = statistics.SumRegularPayments(savingsPaymentsInBudget)
                + statistics.SumPlannedPayments(savingsPaymentsInBudget)
                + incomeSavings;

            return new ServiceStatus<GetCategoryStatisticsSumDto>()
            {
                Status = Status.SUCCESS,
                Result = new GetCategoryStatisticsSumDto
                {
                    Needs = needsResult,
                    Wants = wantsResult,
                    Savings = savingsResult,
                }
            };
        }

        public async Task<ServiceStatus<GetCategoryStatisticsSumDto>> GetBudgetCategoryStatisticsInRangeAsync(
            string? fromDate,
            string? toDate)
        {
            DateTime? from = ParameterUtils.ParseDate(fromDate);
            DateTime? to = ParameterUtils.ParseDate(toDate);

            if (!from.HasValue || !to.HasValue)
            {
                return new ServiceStatus<GetCategoryStatisticsSumDto>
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

            BudgetStatistics statistics = new BudgetStatistics();

            decimal incomeSavings = incomesWithSavingsInRange
                .Select(x => x.Savings)
                .Sum();

            needsResult = statistics.SumRegularPayments(needsPaymentsInRange)
                + statistics.SumPlannedPayments(needsPaymentsInRange);

            wantsResult = statistics.SumRegularPayments(wantsPaymentsInRange)
                + statistics.SumPlannedPayments(wantsPaymentsInRange);

            savingsResult = statistics.SumRegularPayments(savingsPaymentsInRange)
                + statistics.SumPlannedPayments(savingsPaymentsInRange)
                + incomeSavings;

            return new ServiceStatus<GetCategoryStatisticsSumDto>()
            {
                Status = Status.SUCCESS,
                Result = new GetCategoryStatisticsSumDto
                {
                    Needs = needsResult,
                    Wants = wantsResult,
                    Savings = savingsResult,
                }
            };
        }

        public async Task<ServiceStatus<GetStatisticsSumDto>> GetBudgetSumAsync(Guid guid)
        {
            var budgetPayments = await _paymentRepository
                .GetBudgetPaymentsBaseAsync(guid);

            var budgetIncomes = await _incomeRepository
                .GetBudgetIncomesAsync(guid);

            if (budgetIncomes.Count() == 0 && budgetPayments.Count() == 0)
            {
                return new ServiceStatus<GetStatisticsSumDto>
                {
                    Status = Status.NOT_FOUND,
                    Result = null
                };
            }

            var statistics = new BudgetStatistics();
            return new ServiceStatus<GetStatisticsSumDto>
            {
                Status = Status.SUCCESS,
                Result = new GetStatisticsSumDto
                {
                    PlannedPayment = statistics.SumPlannedPayments(budgetPayments),
                    RegularPayment = statistics.SumRegularPayments(budgetPayments),
                    Income = statistics.SumIncomes(budgetIncomes)
                }
            };
        }

        public async Task<ServiceStatus<IEnumerable<GetBudgetStatisticsSumDto>>> GetBudgetSumInRangeAsync(
            string? fromDate,
            string? toDate)
        {
            DateTime? from = ParameterUtils.ParseDate(fromDate);
            DateTime? to = ParameterUtils.ParseDate(toDate);

            if (!from.HasValue || !to.HasValue)
            {
                return new ServiceStatus<IEnumerable<GetBudgetStatisticsSumDto>>
                {
                    Status = Status.VALIDATION_FAILURE,
                    Message = "Dates error"
                };
            }

            var budgetEntities = await _budgetRepository
                .GetBudgetEntitiesAsync(
                    from.Value,
                    to.Value);

            if (budgetEntities == null || budgetEntities.Count() == 0)
            {
                return new ServiceStatus<IEnumerable<GetBudgetStatisticsSumDto>>
                {
                    Status = Status.NOT_FOUND
                };
            }

            var statistics = new BudgetStatistics();
            var result = new List<GetBudgetStatisticsSumDto>();
            foreach (var budgetEntiy in budgetEntities)
            {
                result.Add(new GetBudgetStatisticsSumDto
                {
                    BudgetName = budgetEntiy.Name,
                    DateStart = budgetEntiy.DateStart,
                    Statistics = new GetStatisticsSumDto
                    {
                        PlannedPayment = statistics.SumPlannedPayments(budgetEntiy.Payments),
                        RegularPayment = statistics.SumRegularPayments(budgetEntiy.Payments),
                        Income = statistics.SumIncomes(budgetEntiy.Incomes)
                    }
                });
            }

            return new ServiceStatus<IEnumerable<GetBudgetStatisticsSumDto>>
            {
                Status = Status.SUCCESS,
                Result = result
            };
        }
    }
}
