namespace BudgetTracker.Configurations.RequestConfig
{
    public static class ApiRoutesConfig
    {
        public const string GuidPath = "{" + ParamNamesConfig.GuidParamName + "}";
        public const string PaymentsPath = $"{GuidPath}/payments";
        public const string PaymentPath = $"{GuidPath}/payment";
        public const string IncomesPath = $"{GuidPath}/incomes";
        public const string IncomePath = $"{GuidPath}/income";
        public const string PlannedPath = $"{GuidPath}/planned";
        public const string PlannedPaymentsPath = $"{GuidPath}/payments/planned";
        public const string BudgetsPath = "budgets";
        public const string PaymentStatusPath = $"{GuidPath}/status";
        public const string PlannedPaymentStatusPath = $"{GuidPath}/planned/status";
        public const string PaginateBudgetPaymentsPath = $"budget/{GuidPath}/payments";
        public const string PaginateBudgetPlannedPaymentsPath = $"budget/{GuidPath}/payments/planned";
        public const string PaginateBudgetIncomesPath = $"budget/{GuidPath}/incomes";
    }
}
