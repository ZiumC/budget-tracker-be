namespace BudgetTracker.Configurations.RequestConfig
{
    public static class ApiRoutesConfig
    {
        public const string GuidPath = "{" + ParamNamesConfig.GuidParamName + "}";

        public static class Auth
        {
            public const string Me = "me";
            public const string Login = $"login";
            public const string Logout = $"logout";
            public const string Refresh = $"jwt/refresh";
            public const string VerifyOtp = "2fa/verify-otp";
            public const string Entroll2Fa = "2fa/enroll";
            public const string Enable2Fa = "2fa/enable";
            public const string Disable2Fa = "2fa/disable";
        }

        public static class User
        {
            public const string RegistrationInitialize = "register/initialize";
            public const string RegistrationConfirm = "register/complete";
            public const string EmailCodeResend = "email/resend";
            public const string EmailChangeInitialize = "email/change/initialize";
            public const string EmailChangeConfirm = "email/change/complete";
            public const string PasswordResetInitialize = $"password/reset/initialize";
            public const string PasswordResetComplete = $"password/reset/complete";
            public const string PasswordChange = $"password/change";
            public const string Profile = $"profile";
        }

        public static class Budget
        {
            public const string Payment = $"{GuidPath}/payment";
            public const string Payments = $"{GuidPath}/payments";
            public const string PlannedPayments = $"{Payments}/planned";
            public const string Income = $"{GuidPath}/income";
            public const string Incomes = $"{GuidPath}/incomes";
        }

        public static class Category
        {
            public const string Payment = "payment";
            public const string PaymentGuid = $"payment/{GuidPath}";
            public const string Income = "income";
            public const string IncomeGuid = $"income/{GuidPath}";
        }

        public static class Income
        {
            public const string Assignment = $"{GuidPath}/assignment";
        }


        public class Pagination
        {
            public const string BudgetPayments = $"budget/{GuidPath}/payments";
            public const string BudgetIncomes = $"budget/{GuidPath}/incomes";
            public const string BudgetPlannedPayments = $"{BudgetPayments}/planned";
            public const string CategoryPayment = "categories/payment";
            public const string CategoryIncome = "categories/income";
        }

        public static class Payment
        {
            public const string Status = $"{GuidPath}/status";
            public const string Planned = $"{GuidPath}/planned";
            public const string PlannedStatus = $"{Planned}/status";
            public const string Assignment = $"{GuidPath}/assignment";
            public const string PlannedAssignment = $"{GuidPath}/planned/assignment";
        }

        public static class Statistics
        {
            public const string Budget = $"budget";
            public const string BudgetGuid = $"budget/{GuidPath}";
            public const string BudgetIncomes = $"{BudgetGuid}/incomes";
            public const string BudgetPayments = $"{BudgetGuid}/payments";
            public const string BudgetPlannedPayments = $"{BudgetPayments}/planned";
            public const string BudgetGuidCategories = $"{BudgetGuid}/categories";
            public const string Incomes = "incomes";
            public const string Payments = "payments";
            public const string BudgetCategories = "budget/categories";
            public const string PlannedPayments = $"{Payments}/planned";
        }
    }
}
