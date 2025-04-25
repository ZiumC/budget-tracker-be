using AutoMapper;
using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Repositories.Interfaces;
using BudgetTracker.Services.AppServices.Interfaces;

namespace BudgetTracker.Services.AppServices
{
    public class PaginationAppService : IPaginationAppService
    {
        private readonly IMapper _mapper;
        private readonly IPaginationRepository _paginationRepository;

        public PaginationAppService(
            IMapper mapper,
            IPaginationRepository paginationRepository)
        {
            _mapper = mapper;
            _paginationRepository = paginationRepository;
        }

        public async Task<ServiceStatus<ReturnPageDto>> GetBudgetIncomesPagesAsync(
            Guid guid,
            int pageSize,
            string? fromDate,
            string? toDate)
        {
            DateTime? from = ParameterUtils.ParseDate(fromDate);
            DateTime? to = ParameterUtils.ParseDate(toDate);

            int budgetPaymentsCount = await _paginationRepository
                .GetBudgetIncomesCountAsync(guid, from, to);
            int pages = (int)Math.Ceiling((double)budgetPaymentsCount / pageSize);

            return new ServiceStatus<ReturnPageDto>
            {
                Status = Status.SUCCESS,
                Result = _mapper.Map<ReturnPageDto>(pages)
            };
        }

        public async Task<ServiceStatus<ReturnPageDto>> GetBudgetPaymentsPagesAsync(
            Guid guid,
            int pageSize,
            string? fromDate,
            string? toDate)
        {
            DateTime? from = ParameterUtils.ParseDate(fromDate);
            DateTime? to = ParameterUtils.ParseDate(toDate);

            int budgetPaymentsCount = await _paginationRepository
                .GetBudgetPaymentsCountAsync(
                    guid,
                    from,
                    to);

            int pages = (int)Math.Ceiling((double)budgetPaymentsCount / pageSize);

            return new ServiceStatus<ReturnPageDto>
            {
                Status = Status.SUCCESS,
                Result = _mapper.Map<ReturnPageDto>(pages)
            };
        }

        public async Task<ServiceStatus<ReturnPageDto>> GetBudgetPlannedPaymentsPagesAsync(
            Guid guid,
            int pageSize,
            string? fromDate,
            string? toDate)
        {
            DateTime? from = ParameterUtils.ParseDate(fromDate);
            DateTime? to = ParameterUtils.ParseDate(toDate);

            int budgetPaymentsCount = await _paginationRepository
                .GetBudgetPlannedPaymentsCountAsync(guid, from, to);
            int pages = (int)Math.Ceiling((double)budgetPaymentsCount / pageSize);

            return new ServiceStatus<ReturnPageDto>
            {
                Status = Status.SUCCESS,
                Result = _mapper.Map<ReturnPageDto>(pages)
            };
        }
    }
}
