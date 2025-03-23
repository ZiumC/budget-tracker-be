namespace BudgetTracker.Configurations.RequestConfig
{
    public static class ApiRoutesConfig
    {
        public const string GuidPath = "{" + ParamNamesConfig.GuidParamName + "}";
        public const string BudgetPaymentsPath = $"{GuidPath}/payments";
        public const string BudgetPaymentPath = $"{GuidPath}/payment";
        public const string BudgetPlannedPaymentsPath = $"{GuidPath}/payments/planned";
        public const string BudgetIncomesPath = $"{GuidPath}/incomes";
        public const string BudgetIncomePath = $"{GuidPath}/income";
        public const string PlannedPaymentsPath = $"{GuidPath}/planned";
        public const string BudgetsPath = "budgets";
        public const string StatusPath = $"{GuidPath}/status";
        public const string PaginateBudgetPaymentsPath = $"budget/{GuidPath}/payments";
        public const string PaginateBudgetIncomesPath = $"budget/{GuidPath}/incomes";
    }
}
