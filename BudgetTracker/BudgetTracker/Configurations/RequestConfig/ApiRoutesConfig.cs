namespace BudgetTracker.Configurations.RequestConfig
{
    public static class ApiRoutesConfig
    {
        public const string GuidPath = "{" + ParamNamesConfig.GuidParamName + "}";

        public static class Budget
        {
            private const string BudgetPath = "budget";

            public const string Budgets = $"budgets";
            public const string Guid = $"{BudgetPath}/{GuidPath}";
            public const string GuidCategories = $"{BudgetPath}/{GuidPath}/categories";
        }


        public const string GuidPayments = $"{GuidPath}/payments";
        public const string GuidPayment = $"{GuidPath}/payment";
        public const string GuidStatus = $"{GuidPath}/status";
        public const string Payment = "payment";
        public const string Payments = "payments";
        public const string PaymentGuid = $"payment/{GuidPath}";
        public const string GuidAssignment = $"{GuidPath}/assignment";
        public const string BudgetGuidReguralPayments = $"budget/{GuidPath}/payments";
        public const string BudgetGuidPlannedPayments = $"budget/{GuidPath}/planned-payments";


        public const string GuidIncomes = $"{GuidPath}/incomes";
        public const string GuidIncome = $"{GuidPath}/income";
        public const string Income = $"income";
        public const string Incomes = $"incomes";
        public const string IncomeGuid = $"income/{GuidPath}";
        public const string BudgetGuidIncomes = $"budget/{GuidPath}/incomes";

        public const string PlannedPayments = "planned-payments";
        public const string GuidPlanned = $"{GuidPath}/planned";
        public const string GuidPaymentsPlanned = $"{GuidPath}/payments/planned";
        public const string GuidPlannedStatus = $"{GuidPath}/planned/status";
        public const string GuidPlannedAssignment = $"{GuidPath}/planned/assignment";


        public const string PaginateBudgetGuidPayments = $"budget/{GuidPath}/payments";
        public const string PaginateBudgetGuidPaymentsPlanned = $"budget/{GuidPath}/payments/planned";
        public const string PaginateBudgetGuidIncomes = $"budget/{GuidPath}/incomes";
        public const string PaginateCategoriesPayment = $"categories/payment";
        public const string PaginateCategoriesIncome = $"categories/income";
    }
}
