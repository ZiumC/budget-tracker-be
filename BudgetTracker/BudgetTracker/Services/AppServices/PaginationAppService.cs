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
        private readonly string _needsCategory;
        private readonly string _wantsCategory;
        private readonly string _savingsCategory;

        public PaginationAppService(
            IMapper mapper,
            IConfiguration config,
            IPaginationRepository paginationRepository)
        {
            _mapper = mapper;
            _paginationRepository = paginationRepository;

            string[]? categoryTypes = config
                .GetSection("Application:Request:AllowedPaymentCategoryQuery:Types")
                .Get<string[]>();

            if (categoryTypes == null || categoryTypes.Count() == 0)
            {
                throw new Exception("Appsettings.json is missconfigured");
            }

            _needsCategory = categoryTypes[0].ToLower();
            _wantsCategory = categoryTypes[1].ToLower();
            _savingsCategory = categoryTypes[2].ToLower();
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

        public async Task<ServiceStatus<ReturnPageDto>> GetCategoryPagesAsync(
            string type,
            int pageSize)
        {
            int categoriesCount = 0;

            if (type.ToLower().Equals(_needsCategory))
            {
                categoriesCount = await _paginationRepository
                .GetNeedsCategoriesCountAsync();
            }
            else if (type.ToLower().Equals(_wantsCategory))
            {
                categoriesCount = await _paginationRepository
                .GetWantsCategoriesCountAsync();
            }
            else if (type.ToLower().Equals(_savingsCategory))
            {
                categoriesCount = await _paginationRepository
                    .GetSavingsCategoriesCountAsync();
            }

            int pages = (int)Math.Ceiling((double)categoriesCount / pageSize);

            return new ServiceStatus<ReturnPageDto>
            {
                Status = Status.SUCCESS,
                Result = _mapper.Map<ReturnPageDto>(pages)
            };
        }

        public async Task<ServiceStatus<ReturnPageDto>> GetIncomeCategoryPagesAsync(int pageSize)
        {
            int categoriesCount = await _paginationRepository
                    .GetIncomeCategoriesCountAsync();

            int pages = (int)Math.Ceiling((double)categoriesCount / pageSize);

            return new ServiceStatus<ReturnPageDto>
            {
                Status = Status.SUCCESS,
                Result = _mapper.Map<ReturnPageDto>(pages)
            };
        }
    }
}
