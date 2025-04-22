using AutoMapper;
using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Repositories.Interfaces;
using BudgetTracker.Services.AppServices.Interfaces;

namespace BudgetTracker.Services.AppServices
{
    public class PaginationAppService : IPaginationAppService
    {
        private readonly IMapper _mapper;
        private readonly IPaginationRepository _paginationDbService;

        public PaginationAppService(
            IMapper mapper,
            IPaginationRepository paginationDbService)
        {
            _mapper = mapper;
            _paginationDbService = paginationDbService;
        }

        public async Task<ReturnPageDto> GetBudgetIncomesPagesAsync(
            Guid guid,
            int pageSize,
            string? fromDate,
            string? toDate)
        {
            DateTime? from = ParameterUtils.ParseDate(fromDate);
            DateTime? to = ParameterUtils.ParseDate(toDate);

            int budgetPaymentsCount = await _paginationDbService
                .GetBudgetIncomesCountAsync(guid, from, to);
            int pages = (int)Math.Ceiling((double)budgetPaymentsCount / pageSize);

            return _mapper.Map<ReturnPageDto>(pages);
        }

        public async Task<ReturnPageDto> GetBudgetPaymentsPagesAsync(
            Guid guid,
            int pageSize,
            string? fromDate,
            string? toDate)
        {
            DateTime? from = ParameterUtils.ParseDate(fromDate);
            DateTime? to = ParameterUtils.ParseDate(toDate);

            int budgetPaymentsCount = await _paginationDbService
                .GetBudgetPaymentsCountAsync(guid, from, to);
            int pages = (int)Math.Ceiling((double)budgetPaymentsCount / pageSize);

            return _mapper.Map<ReturnPageDto>(pages);
        }

        public async Task<ReturnPageDto> GetBudgetPlannedPaymentsPagesAsync(
            Guid guid,
            int pageSize,
            string? fromDate,
            string? toDate)
        {
            DateTime? from = ParameterUtils.ParseDate(fromDate);
            DateTime? to = ParameterUtils.ParseDate(toDate);

            int budgetPaymentsCount = await _paginationDbService
                .GetBudgetPlannedPaymentsCountAsync(guid, from, to);
            int pages = (int)Math.Ceiling((double)budgetPaymentsCount / pageSize);

            return _mapper.Map<ReturnPageDto>(pages);
        }
    }
}
