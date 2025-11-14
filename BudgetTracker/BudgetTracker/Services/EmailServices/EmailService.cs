using BudgetTracker.Infrastructure.EmailTemplates;
using BudgetTracker.Infrastructure.Handlers;
using BudgetTracker.Models.DatabaseModels.AuthorizationDb;
using BudgetTracker.Models.DatabaseModels.MainDb;
using BudgetTracker.Services.EmailServices.Interfaces;
using MimeKit;
using RazorLight;

namespace BudgetTracker.Services.EmailServices
{
    public class EmailService : IEmailService
    {
        private readonly RazorLightEngine _razorEngine = null;
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            char separator = Path.DirectorySeparatorChar;
            string emailTempaltePath = $"Infrastructure{separator}EmailTemplates{separator}";

            bool useSmtp = config.GetValue<bool>("Application:Smtp:UseSmtp");
            if (useSmtp)
            {
                _razorEngine = new RazorLightEngineBuilder()
                    .UseFileSystemProject(Path.Combine(Directory.GetCurrentDirectory(), emailTempaltePath))
                    .Build();
            }

            _config = config;
        }

        public async Task ChangeEmailAsync(UserModel user, ChallangeEmailModel challange)
        {
            await using var emailHandler = new EmailHandler(_config);
            await emailHandler.InitializeAsync();

            var emailModel = new ChangeEmailModel
            {
                Login = user.Login,
                Code = challange.ChallangeCode,
                Expiriation = challange.ExpiriationDate.ToString(),
                Link = _config["Frontend:Links:ConfirmEmail"]
            };

            var emailTemplate = await _razorEngine
                .CompileRenderAsync("ChangeEmail.cshtml", emailModel);

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(
                _config["Application:Name"],
                _config["Application:Smtp:Username"]));
            message.To.Add(MailboxAddress.Parse(user.Email));
            message.Subject = "Email change requested";
            message.Body = new TextPart("html")
            {
                Text = emailTemplate
            };

            await emailHandler.SendEmailAsync(message);
        }

        public async Task ResendChallangeEmailAsync(UserModel user, ChallangeEmailModel challange)
        {
            await using var emailHandler = new EmailHandler(_config);
            await emailHandler.InitializeAsync();

            var emailModel = new ExpiredChallangeCodeModel
            {
                Login = user.Login,
                Code = challange.ChallangeCode,
                Expiriation = challange.ExpiriationDate.ToString(),
            };

            var emailTemplate = await _razorEngine
                .CompileRenderAsync("ExpiredChallangeCode.cshtml", emailModel);

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(
                _config["Application:Name"],
                _config["Application:Smtp:Username"]));
            message.To.Add(MailboxAddress.Parse(user.Email));
            message.Subject = "Code expired";
            message.Body = new TextPart("html")
            {
                Text = emailTemplate
            };

            await emailHandler.SendEmailAsync(message);
        }

        public async Task ResendChallangePasswordAsync(
            UserModel user,
            ChallangePasswordModel challange)
        {
            await using var emailHandler = new EmailHandler(_config);
            await emailHandler.InitializeAsync();

            var emailModel = new ExpiredChallangePasswordModel
            {
                Login = user.Login,
                Password = challange.ChallangePassword,
                Expiriation = challange.ExpiriationDate.ToString(),
            };

            var emailTemplate = await _razorEngine
                .CompileRenderAsync("ExpiredChallangePassword.cshtml", emailModel);

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(
                _config["Application:Name"],
                _config["Application:Smtp:Username"]));
            message.To.Add(MailboxAddress.Parse(user.Email));
            message.Subject = "Temporary password expired";
            message.Body = new TextPart("html")
            {
                Text = emailTemplate
            };

            await emailHandler.SendEmailAsync(message);
        }

        public async Task SendChallangeEmailAsync(
            UserModel user,
            ChallangeEmailModel challange)
        {
            await using var emailHandler = new EmailHandler(_config);
            await emailHandler.InitializeAsync();

            var emailModel = new ConfirmEmailModel
            {
                Login = user.Login,
                Code = challange.ChallangeCode,
                Expiriation = challange.ExpiriationDate.ToString(),
                Link = _config["Frontend:Links:ConfirmEmail"]
            };

            var emailTemplate = await _razorEngine
                .CompileRenderAsync("ConfirmEmail.cshtml", emailModel);

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(
                _config["Application:Name"],
                _config["Application:Smtp:Username"]));
            message.To.Add(MailboxAddress.Parse(user.Email));
            message.Subject = "Welcome - confirm registration";
            message.Body = new TextPart("html")
            {
                Text = emailTemplate
            };

            await emailHandler.SendEmailAsync(message);
        }

        public async Task SendChallangePasswordAsync(
            UserModel user,
            ChallangePasswordModel challange,
            bool otpWasPresent)
        {
            await using var emailHandler = new EmailHandler(_config);
            await emailHandler.InitializeAsync();

            var emailModel = new ResetPasswordModel
            {
                Login = user.Login,
                Password = challange.ChallangePassword,
                Expiriation = challange.ExpiriationDate.ToString(),
                Link = _config["Frontend:Links:SetPassword"],
                OtpWasPresent = otpWasPresent
            };

            var emailTemplate = await _razorEngine
                .CompileRenderAsync("ResetPassword.cshtml", emailModel);

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(
                _config["Application:Name"],
                _config["Application:Smtp:Username"]));
            message.To.Add(MailboxAddress.Parse(user.Email));
            message.Subject = "Password reset";
            message.Body = new TextPart("html")
            {
                Text = emailTemplate
            };

            await emailHandler.SendEmailAsync(message);
        }
    }
}
