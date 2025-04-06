using AutoMapper;
using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Models.DatabaseModels;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Services.DatabaseServices;
using System.Globalization;

namespace BudgetTracker.Services.BusinessServices
{
    public class BudgetBusinessService : IBudgetBusinessService
    {
        private readonly IMapper _mapper;
        private readonly IBudgetDbService _budgetDbService;
        private readonly IIncomeDbService _incomeDbService;
        private readonly IPaymentDbService _paymentDbService;

        public BudgetBusinessService(
            IMapper mapper,
            IBudgetDbService budgetDbService,
            IIncomeDbService incomeDbService,
            IPaymentDbService paymentDbService)
        {
            _mapper = mapper;
            _incomeDbService = incomeDbService;
            _budgetDbService = budgetDbService;
            _paymentDbService = paymentDbService;
        }

        public async Task<GetBudgetDto?> GetBudgetAsync(Guid guid)
        {
            var budgetEntity = await _budgetDbService
                .GetBudgetEntityAsync(guid);

            return _mapper.Map<GetBudgetDto?>(budgetEntity);
        }

        public async Task<IEnumerable<GetBudgetDto>?> GetBudgetsAsync(
            int page,
            int pageSize,
            string? fromDate,
            string? toDate,
            string? orderBy,
            string? order)
        {
            DateTime? from = ParameterUtils.ParseDate(fromDate);
            DateTime? to = ParameterUtils.ParseDate(toDate);

            var budgetEntities = await _budgetDbService
                .GetBudgetEntitiesAsync(
                    page,
                    pageSize,
                    from,
                    to,
                    orderBy,
                    order);

            return _mapper.Map<GetBudgetDto[]?>(budgetEntities);
        }

        public async Task<Guid?> CreateBudgetAsync(DateTime budgetDate)
        {
            var firstDayOfMonth = new DateTime(budgetDate.Year, budgetDate.Month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            string newBudgetName = budgetDate.ToString("MMMM", CultureInfo.InvariantCulture);

            var budgetsRange = await _budgetDbService
                .GetBudgetEntitiesAsync(
                    firstDayOfMonth,
                    lastDayOfMonth,
                    null,
                    null);

            var existingBudget = budgetsRange?
                .Where(bir => bir.Name == newBudgetName)
                .FirstOrDefault();

            if (existingBudget != null)
            {
                return null;
            }

            return await _budgetDbService
                .CreateBudgetEntityAsync(new Budget
                {
                    Name = newBudgetName,
                    DateStart = firstDayOfMonth,
                    DateEnd = lastDayOfMonth
                });
        }

        public async Task<IEnumerable<GetIncomeDto>?> GetBudgetIncomesAsync(
            Guid guid,
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            var budgetIncomeEntities = await _incomeDbService
                .GetBudgetIncomeEntitiesAsync(
                    guid,
                    page,
                    pageSize,
                    orderBy,
                    order);

            return _mapper.Map<GetIncomeDto[]?>(budgetIncomeEntities);
        }

        public async Task<Guid?> CreateBudgetIncomeAsync(
            Guid guid,
            PostIncomeDto postIncomeDto)
        {
            var budgetEntity = await _budgetDbService
                .GetBudgetEntityAsync(guid);
            if (budgetEntity == null)
            {
                return null;
            }

            Income mappedIncome = _mapper.Map<Income>(postIncomeDto);
            mappedIncome.DateUpdated = DateTime.Now;
            mappedIncome.Budget = budgetEntity;

            return await _incomeDbService
                .CreateBudgetIncomeEntityAsync(mappedIncome);
        }

        public async Task<IEnumerable<GetPaymentDto>?> GetBudgetPaymentsAsync(
            Guid guid,
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            var budgetPaymentEntities = await _paymentDbService
                .GetBudgetPaymentEntitiesAsync(
                    guid,
                    page,
                    pageSize,
                    orderBy,
                    order);

            return _mapper.Map<GetPaymentDto[]?>(budgetPaymentEntities);
        }

        public async Task<Guid?> CreateBudgetPaymentAsync(
            Guid guid,
            PostPaymentDto newPaymentDto)
        {
            var budgetEntity = await _budgetDbService
                .GetBudgetEntityAsync(guid);
            if (budgetEntity == null)
            {
                return null;
            }

            Payment mappedPayment = _mapper.Map<Payment>(newPaymentDto);
            mappedPayment.DateUpdated = DateTime.Now;
            mappedPayment.Budget = budgetEntity;

            return await _paymentDbService
                .CreateBudgetPaymentEntityAsync(mappedPayment);
        }

        public async Task<Guid?> CreateBudgetPlannedPaymentAsync(
            Guid guid,
            PostPlannedPaymentDto newPlannedPaymentDto)
        {
            var budgetEntity = await _budgetDbService
                .GetBudgetEntityAsync(guid);
            if (budgetEntity == null)
            {
                return null;
            }

            PlannedPayment mappedPayment = _mapper.Map<PlannedPayment>(newPlannedPaymentDto);
            mappedPayment.DateUpdated = DateTime.Now;
            mappedPayment.Budget = budgetEntity;

            return await _paymentDbService
                .CreateBudgetPlannedPaymentEntityAsync(mappedPayment);
        }

        public async Task<IEnumerable<GetPlannedPaymentDto>?> GetBudgetPlannedPaymentsAsync(
            Guid guid,
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            var budgetPlannedPaymentEntities = await _paymentDbService
                .GetBudgetPlannedPaymentEntitiesAsync(
                    guid,
                    page,
                    pageSize,
                    orderBy,
                    order);

            return _mapper.Map<GetPlannedPaymentDto[]?>(budgetPlannedPaymentEntities);
        }

        public async Task<bool?> UpdateBudgetAsync(Guid guid, PutBudgetDto budgetDto)
        {
            if (budgetDto.DateStart >= budgetDto.DateEnd)
            {
                return false;
            }

            var dateStartMonth = budgetDto.DateStart.Month;
            var dateEndMonth = budgetDto.DateEnd.Month;
            if (dateStartMonth != dateEndMonth)
            {
                return false;
            }

            var budgetEntity = await _budgetDbService
                .GetBudgetEntityAsync(guid);
            if (budgetEntity == null)
            {
                return null;
            }

            Budget mappedBudget = _mapper.Map<Budget>(budgetDto);
            budgetEntity.DateStart = mappedBudget.DateStart;
            budgetEntity.DateEnd = mappedBudget.DateEnd;
            budgetEntity.Name = budgetDto.Name;

            return await _budgetDbService
                .UpdateBudgetEntityDataAsync(budgetEntity);
        }

        public async Task<bool?> DeleteBudgetAsync(Guid guid)
        {
            var budgetEntity = await _budgetDbService
                .GetBudgetEntityAsync(guid);

            if (budgetEntity == null)
            {
                return null;
            }

            return await _budgetDbService
                .DeleteBudgetEntityAsync(budgetEntity);
        }

        public async Task<ReturnPageDto> GetBudgetPages(int pageSize)
        {
            int budgetCount = await _budgetDbService.GetBudgetsCountAsync();
            int pages = (int)Math.Ceiling((double)budgetCount / pageSize);

            return _mapper.Map<ReturnPageDto>(pages);
        }

        //public async Task<ReturnPageDto> GetBudgetPaymentPagesAsync(
        //    Guid guid,
        //    int pageSize,
        //    string? fromDate,
        //    string? toDate)
        //{
        //    DateTime? from = ParameterUtils.ParseDate(fromDate);
        //    DateTime? to = ParameterUtils.ParseDate(toDate);

        //    int budgetPaymentsCount = await _paymentDbService
        //        .GetBudgetPaymentsCountAsync(guid, from, to);
        //    int pages = (int)Math.Ceiling((double)budgetPaymentsCount / pageSize);

        //    return _mapper.Map<ReturnPageDto>(pages);
        //}

        //public async Task<ReturnPageDto> GetBudgetIncomesPagesAsync(
        //    Guid guid,
        //    int pageSize,
        //    string? fromDate,
        //    string? toDate)
        //{
        //    DateTime? from = ParameterUtils.ParseDate(fromDate);
        //    DateTime? to = ParameterUtils.ParseDate(toDate);

        //    int budgetPaymentsCount = await _incomeDbService
        //        .GetBudgetIncomesCountAsync(guid, from, to);
        //    int pages = (int)Math.Ceiling((double)budgetPaymentsCount / pageSize);

        //    return _mapper.Map<ReturnPageDto>(pages);
        //}
    }
}
