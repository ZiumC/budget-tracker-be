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
            PostPaymentCategoryDto paymentCategoryDto,
            string? userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return new ServiceStatus<Guid>
                {
                    Status = Status.INVALID_PARAMS
                };
            }

            PaymentCategoryModel mappedCategory = _mapper.Map<PaymentCategoryModel>(paymentCategoryDto);

            if (!IsSingleFlag(mappedCategory))
            {
                return new ServiceStatus<Guid>
                {
                    Status = Status.VALIDATION_FAILURE,
                    Message = " (exactly one true can be)"
                };
            }

            mappedCategory.DateUpdated = DateTime.Now;
            mappedCategory.OwnerId = Guid.Parse(userId);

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
            PutPaymentCategoryDto paymentCategoryDto)
        {
            var paymentCategoryEntity = await _categoryRepository
                .GetCategoryBaseEntityAsync(guid);

            if (paymentCategoryEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND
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
                    Status = Status.VALIDATION_FAILURE,
                    Message = " (exactly one true can be)"
                };
            }

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = await _categoryRepository
                .UpdateCategoryBaseEntityDataAsync(
                    paymentCategoryEntity)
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

            var assignedPaymentEntities = await _categoryRepository
                .GetPaymentCategoryAssignmentEntitiesAsync(guid);

            var isSuccessfullyDeleted = await _categoryRepository
                .DeletePaymentCategoryAsync(
                    paymentCategoryEntity,
                    assignedPaymentEntities);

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
            PostIncomeCategoryDto incomeCategoryDto,
            string? userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return new ServiceStatus<Guid>
                {
                    Status = Status.INVALID_PARAMS
                };
            }

            IncomeCategoryModel mappedCategory = _mapper.Map<IncomeCategoryModel>(incomeCategoryDto);

            mappedCategory.DateUpdated = DateTime.Now;
            mappedCategory.OwnerId = Guid.Parse(userId);

            return new ServiceStatus<Guid>
            {
                Status = Status.SUCCESS,
                Result = await _categoryRepository
                    .CreateCategoryBaseEntityAsync(
                        mappedCategory)
            };
        }

        public async Task<ServiceStatus<bool>> UpdateIncomeCategoryAsync(
            Guid guid,
            PutIncomeCategoryDto incomeCategoryDto)
        {
            var incomeCategoryEntity = await _categoryRepository
                .GetIncomeCategoryEntityAsync(guid);

            if (incomeCategoryEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                };
            }

            IncomeCategoryModel mappedCategory = _mapper.Map<IncomeCategoryModel>(incomeCategoryDto);
            incomeCategoryEntity.Name = mappedCategory.Name;
            incomeCategoryEntity.Description = mappedCategory.Description;
            incomeCategoryEntity.DateUpdated = DateTime.Now;

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = await _categoryRepository
                .UpdateCategoryBaseEntityDataAsync(
                    incomeCategoryEntity)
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
