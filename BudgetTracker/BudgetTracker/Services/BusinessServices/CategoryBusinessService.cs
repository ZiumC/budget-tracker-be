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

        public CategoryBusinessService(
            IMapper mapper,
            ICategoryDbService categoryDbService)
        {
            _mapper = mapper;
            _categoryDbService = categoryDbService;
        }

        public async Task<IEnumerable<GetPaymentCategoryDto>?> GetPaymentCategoriesAsync(
            string type,
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            IEnumerable<PaymentCategory>? paymentCategoryEntities = null;

            switch (type)
            {
                case "isNeeds":
                    paymentCategoryEntities = await _categoryDbService
                        .GetNeedsCategoryEntitiesAsync(
                            page,
                            pageSize,
                            orderBy,
                            order);
                    break;
                case "isWants":
                    paymentCategoryEntities = await _categoryDbService
                        .GetWantsCategoryEntitiesAsync(
                            page,
                            pageSize,
                            orderBy,
                            order);
                    break;
                case "isSavings":
                    paymentCategoryEntities = await _categoryDbService
                        .GetSavingCategoryEntitiesAsync(
                            page,
                            pageSize,
                            orderBy,
                            order);
                    break;
            }

            return _mapper.Map<GetPaymentCategoryDto[]?>(paymentCategoryEntities);
        }
    }
}
