using AutoMapper;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.DatabaseModels.Payment;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Repositories.Interfaces;
using BudgetTracker.Services.AppServices.Interfaces;

namespace BudgetTracker.Services.AppServices
{
    public class CategoryBusinessService : ICategoryAppService
    {
        private readonly IMapper _mapper;
        private readonly ICategoryRepository _categoryDbService;
        private readonly string _needsCategory;
        private readonly string _wantsCategory;
        private readonly string _savingsCategory;

        public CategoryBusinessService(
            IMapper mapper,
            IConfiguration config,
            ICategoryRepository categoryDbService)
        {
            _mapper = mapper;
            _categoryDbService = categoryDbService;

            string[]? categoryTypes = config
                .GetSection("Application:Request:AllowedCategoryQuery:Types")
                .Get<string[]>();

            if (categoryTypes == null || categoryTypes.Count() == 0)
            {
                throw new Exception("Appsettings.json is missconfigured");
            }

            _needsCategory = categoryTypes[0].ToLower();
            _wantsCategory = categoryTypes[1].ToLower();
            _savingsCategory = categoryTypes[2].ToLower();
        }
        private bool IsSingleFlag(PaymentCategoryModel paymentCategory)
        {
            bool[] flags = {
                paymentCategory.IsNeeds,
                paymentCategory.IsWants,
                paymentCategory.IsSavings
            };

            return flags.Count(f => f) == 1;
        }

        public async Task<ServiceStatus<IEnumerable<GetPaymentCategoryDto>>> GetPaymentCategoriesAsync(
            string type,
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            IEnumerable<PaymentCategoryModel>? paymentCategoryEntities = null;

            if (type.ToLower().Equals(_needsCategory))
            {
                paymentCategoryEntities = await _categoryDbService
                    .GetNeedsCategoryEntitiesAsync(
                        page,
                        pageSize,
                        orderBy,
                        order);
            }
            else if (type.ToLower().Equals(_wantsCategory))
            {
                paymentCategoryEntities = await _categoryDbService
                    .GetWantsCategoryEntitiesAsync(
                        page,
                        pageSize,
                        orderBy,
                        order);
            }
            else if (type.ToLower().Equals(_savingsCategory))
            {
                paymentCategoryEntities = await _categoryDbService
                    .GetSavingCategoryEntitiesAsync(
                        page,
                        pageSize,
                        orderBy,
                        order);
            }

            if (paymentCategoryEntities == null || paymentCategoryEntities.Count() == 0)
            {
                return new ServiceStatus<IEnumerable<GetPaymentCategoryDto>>
                {
                    Result = Status.NOT_FOUND,
                    ResultValue = null
                };
            }

            return new ServiceStatus<IEnumerable<GetPaymentCategoryDto>>
            {
                Result = Status.SUCCESS,
                ResultValue = _mapper.Map<GetPaymentCategoryDto[]>(paymentCategoryEntities)
            };
        }

        public async Task<ServiceStatus<Guid>> CreatePaymentCategoryAsync(PostPaymentCategoryDto paymentCategoryDto)
        {
            PaymentCategoryModel mappedCategory = _mapper.Map<PaymentCategoryModel>(paymentCategoryDto);

            if (!IsSingleFlag(mappedCategory))
            {
                return new ServiceStatus<Guid>
                {
                    Result = Status.VALIDATION_FAILURE,
                    Message = " (exactly one true can be)"
                };
            }

            mappedCategory.DateUpdated = DateTime.Now;

            return new ServiceStatus<Guid>
            {
                Result = Status.SUCCESS,
                ResultValue = await _categoryDbService
                    .CreateCategoryBaseEntityAsync(
                        mappedCategory)
            };
        }

        public async Task<ServiceStatus<bool>> UpdatePaymentCategoryAsync(
            Guid guid,
            PutPaymentCategoryDto paymentCategoryDto)
        {
            var paymentCategoryEntity = await _categoryDbService
                .GetPaymentCategoryEntityAsync(guid);

            if (paymentCategoryEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Result = Status.NOT_FOUND
                };
            }

            PaymentCategoryModel mappedCategory = _mapper.Map<PaymentCategoryModel>(paymentCategoryDto);
            paymentCategoryEntity.Name = mappedCategory.Name;
            paymentCategoryEntity.Description = mappedCategory.Description;
            paymentCategoryEntity.IsNeeds = mappedCategory.IsNeeds;
            paymentCategoryEntity.IsSavings = mappedCategory.IsSavings;
            paymentCategoryEntity.IsWants = mappedCategory.IsWants;
            paymentCategoryEntity.DateUpdated = DateTime.Now;

            if (!IsSingleFlag(mappedCategory))
            {
                return new ServiceStatus<bool>
                {
                    Result = Status.VALIDATION_FAILURE,
                    Message = " (exactly one true can be)"
                };
            }

            return new ServiceStatus<bool>
            {
                Result = Status.SUCCESS,
                ResultValue = await _categoryDbService
                .UpdateCategoryBaseEntityDataAsync(
                    paymentCategoryEntity)
            };
        }
    }
}
