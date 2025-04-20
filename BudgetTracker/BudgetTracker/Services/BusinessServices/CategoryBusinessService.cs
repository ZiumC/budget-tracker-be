using AutoMapper;
using BudgetTracker.Models.DatabaseModels.Payment;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Services.DatabaseServices;

namespace BudgetTracker.Services.BusinessServices
{
    public class CategoryBusinessService : ICategoryBusinessService
    {
        private readonly IMapper _mapper;
        private readonly ICategoryDbService _categoryDbService;
        private readonly string _needsCategory;
        private readonly string _wantsCategory;
        private readonly string _savingsCategory;

        public CategoryBusinessService(
            IMapper mapper,
            IConfiguration config,
            ICategoryDbService categoryDbService)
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

        public async Task<IEnumerable<GetPaymentCategoryDto>?> GetPaymentCategoriesAsync(
            string type,
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            IEnumerable<PaymentCategory>? paymentCategoryEntities = null;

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

            return _mapper.Map<GetPaymentCategoryDto[]?>(paymentCategoryEntities);
        }

        public async Task<Guid?> CreatePaymentCategoryAsync(PostPaymentCategoryDto paymentCategoryDto)
        {
            PaymentCategory mappedCategory = _mapper.Map<PaymentCategory>(paymentCategoryDto);

            bool[] flags ={
                mappedCategory.IsNeeds,
                mappedCategory.IsWants,
                mappedCategory.IsSavings
            };

            Guid? createdCategoryGuid = null;

            if (flags.Count(f => f) == 1)
            {
                mappedCategory.DateUpdated = DateTime.Now;
                createdCategoryGuid = await _categoryDbService
                    .CreateCategoryBaseEntityAsync(
                        mappedCategory);
            }

            return createdCategoryGuid;
        }
    }
}
