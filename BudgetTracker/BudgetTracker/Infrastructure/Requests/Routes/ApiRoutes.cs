namespace BudgetTracker.Infrastructure.Requests.Routes
{
    public static class ApiRoutes
    {
        private static class ParamNames
        {
            public const string _guidParamName = "guid";
            public const string _pageParamName = "page";
            public const string _pageSizeParamName = "pageSize";
            public const string _fromDateParamName = "fromDate";
            public const string _toDateParamName = "toDate";
            public const string _orderByParamName = "orderBy";
            public const string _budgetDateParamName = "budgetDate";
        }

        public const string GuidPath = "{" + ParamNames._guidParamName + "}";
        public const string BudgetPaymentsPath = "{" + ParamNames._guidParamName + "}/payments";
        public const string BudgetPaymentPath = "{" + ParamNames._guidParamName + "}/payment";
        public const string BudgetIncomesPath = "{" + ParamNames._guidParamName + "}/incomes";
        public const string BudgetIncomePath = "{" + ParamNames._guidParamName + "}/income";

        public static readonly string GuidParamName = ParamNames._guidParamName;
        public static readonly string PageParamName = ParamNames._pageParamName;
        public static readonly string PageSizeParamName = ParamNames._pageSizeParamName;
        public static readonly string FromDateParamName = ParamNames._fromDateParamName;
        public static readonly string ToDateParamName = ParamNames._toDateParamName;
        public static readonly string OrderByParamName = ParamNames._orderByParamName;
        public static readonly string BudgetDateParamName = ParamNames._budgetDateParamName;
    }
}
