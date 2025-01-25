namespace BudgetTracker.Configurations.RequestConfig
{
    public static class ApiRoutesConfig
    {
        public const string GuidPath = "{" + ParamNamesConfig.GuidParamName + "}";
        public const string BudgetPaymentsPath = "{" + ParamNamesConfig.GuidParamName + "}/payments";
        public const string BudgetPaymentPath = "{" + ParamNamesConfig.GuidParamName + "}/payment";
        public const string BudgetIncomesPath = "{" + ParamNamesConfig.GuidParamName + "}/incomes";
        public const string BudgetIncomePath = "{" + ParamNamesConfig.GuidParamName + "}/income";
        public const string BudgetPath = "budgets";
        public const string PaymentStatusPath = "{" + ParamNamesConfig.GuidParamName + "}/payment-status";
    }
}
