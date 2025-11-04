using AutoMapper;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.DatabaseModels.MainDb.Income;
using BudgetTracker.Models.DatabaseModels.MainDb.Payment;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Repositories.Interfaces;
using BudgetTracker.Services.AppServices.Interfaces;

namespace BudgetTracker.Services.AppServices
{
    public class CategoryAppService : ICategoryAppService
    {
        private readonly IMapper _mapper;
        private readonly ICategoryRepository _categoryRepository;
        private readonly string _needsCategory;
        private readonly string _wantsCategory;
        private readonly string _savingsCategory;

        public CategoryAppService(
            IMapper mapper,
            IConfiguration config,
            ICategoryRepository categoryRepository)
        {
            _mapper = mapper;
            _categoryRepository = categoryRepository;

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
                paymentCategoryEntities = await _categoryRepository
                    .GetNeedsCategoryEntitiesAsync(
                        page,
                        pageSize,
                        orderBy,
                        order);
            }
            else if (type.ToLower().Equals(_wantsCategory))
            {
                paymentCategoryEntities = await _categoryRepository
                    .GetWantsCategoryEntitiesAsync(
                        page,
                        pageSize,
                        orderBy,
                        order);
            }
            else if (type.ToLower().Equals(_savingsCategory))
            {
                paymentCategoryEntities = await _categoryRepository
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
                    Status = Status.NOT_FOUND,
                    Result = null
                };
            }

            return new ServiceStatus<IEnumerable<GetPaymentCategoryDto>>
            {
                Status = Status.SUCCESS,
                Result = _mapper.Map<GetPaymentCategoryDto[]>(paymentCategoryEntities)
            };
        }

        public async Task<ServiceStatus<Guid>> CreatePaymentCategoryAsync(
            PostPaymentCategoryDto postPaymentCategoryDto,
            string? userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return new ServiceStatus<Guid>
                {
                    Status = Status.INVALID_PARAMS
                };
            }

            PaymentCategoryModel mappedCategory = _mapper.Map<PaymentCategoryModel>(postPaymentCategoryDto);
            if (!IsSingleFlag(mappedCategory))
            {
                return new ServiceStatus<Guid>
                {
                    Status = Status.VALIDATION_FAILURE,
                    Message = " (exactly one true can be)"
                };
            }

            _mapper.Map(Guid.Parse(userId), mappedCategory);

            return new ServiceStatus<Guid>
            {
                Status = Status.SUCCESS,
                Result = await _categoryRepository
                    .CreateCategoryBaseEntityAsync(
                        mappedCategory)
            };
        }

        public async Task<ServiceStatus<bool>> UpdatePaymentCategoryAsync(
            Guid guid,
            PutPaymentCategoryDto putPaymentCategoryDto)
        {
            var categoryEntity = await _categoryRepository
                .GetCategoryBaseEntityAsync(guid);
            if (categoryEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND
                };
            }

            _mapper.Map(putPaymentCategoryDto, categoryEntity);

            if (!IsSingleFlag(categoryEntity))
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.VALIDATION_FAILURE,
                    Message = " (exactly one true can be)"
                };
            }

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = await _categoryRepository
                .UpdateCategoryBaseEntityDataAsync(
                    categoryEntity)
            };
        }

        public async Task<ServiceStatus<bool>> DeletePaymentCategoryAsync(Guid guid)
        {
            var paymentCategoryEntity = await _categoryRepository
                .GetCategoryBaseEntityAsync(guid);

            if (paymentCategoryEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Result = false
                };
            }

            var isSuccessfullyDeleted = await _categoryRepository
                .DeletePaymentCategoryAsync(
                    paymentCategoryEntity);

            if (!isSuccessfullyDeleted)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.FAILURE,
                    Result = false,
                    Message = "Repository error"
                };
            }

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = true
            };
        }

        public async Task<ServiceStatus<IEnumerable<GetIncomeCategoryDto>>> GetIncomeCategoriesAsync(
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            var incomeCategoryEntities = await _categoryRepository
                .GetIncomeCategoryEntitiesAsync(
                    page,
                    pageSize,
                    orderBy,
                    order);

            if (incomeCategoryEntities == null || incomeCategoryEntities.Count() == 0)
            {
                return new ServiceStatus<IEnumerable<GetIncomeCategoryDto>>
                {
                    Status = Status.NOT_FOUND,
                    Result = null
                };
            }

            return new ServiceStatus<IEnumerable<GetIncomeCategoryDto>>
            {
                Status = Status.SUCCESS,
                Result = _mapper.Map<GetIncomeCategoryDto[]>(incomeCategoryEntities)
            };
        }

        public async Task<ServiceStatus<Guid>> CreateIncomeCategoryAsync(
            PostIncomeCategoryDto postIncomeCategoryDto,
            string? userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return new ServiceStatus<Guid>
                {
                    Status = Status.INVALID_PARAMS
                };
            }

            IncomeCategoryModel mappedObject = _mapper.Map<IncomeCategoryModel>(postIncomeCategoryDto);
            _mapper.Map(Guid.Parse(userId), mappedObject);

            return new ServiceStatus<Guid>
            {
                Status = Status.SUCCESS,
                Result = await _categoryRepository
                    .CreateCategoryBaseEntityAsync(
                        mappedObject)
            };
        }

        public async Task<ServiceStatus<bool>> UpdateIncomeCategoryAsync(
            Guid guid,
            PutIncomeCategoryDto putIncomeCategoryDto)
        {
            var categoryEntity = await _categoryRepository
                .GetIncomeCategoryEntityAsync(guid);
            if (categoryEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                };
            }

            _mapper.Map(putIncomeCategoryDto, categoryEntity);

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = await _categoryRepository
                .UpdateCategoryBaseEntityDataAsync(
                    categoryEntity)
            };
        }

        public async Task<ServiceStatus<bool>> DeleteIncomeCategoryAsync(Guid guid)
        {
            var incomeCategoryEntity = await _categoryRepository
                .GetIncomeCategoryEntityAsync(guid);

            if (incomeCategoryEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Result = false
                };
            }

            var isSuccessfullyDeleted = await _categoryRepository
                .DeleteIncomeCategoryAsync(incomeCategoryEntity);

            if (!isSuccessfullyDeleted)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.FAILURE,
                    Result = false,
                    Message = "Repository error"
                };
            }

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = true
            };
        }
    }
}
