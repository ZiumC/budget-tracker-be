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
        private readonly RazorLightEngine _razorEngine;
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            char separator = Path.DirectorySeparatorChar;
            string emailTempaltePath = $"Infrastructure{separator}EmailTemplates{separator}";

            _razorEngine = new RazorLightEngineBuilder()
                .UseFileSystemProject(Path.Combine(System.IO.Directory.GetCurrentDirectory(), emailTempaltePath))
                .Build();

            _config = config;
        }

        public async Task SendEmailChallangeCodeAsync(
            UserModel user,
            ChallangeEmailModel challange)
        {
            await using var emailHandler = new EmailHandler(_config);
            await emailHandler.InitializeAsync();

            var emailModel = new WelcomeEmailModel
            {
                Login = user.Login,
                Code = challange.ChallangeCode,
                Expiriation = challange.ExpiriationDate.ToString(),
                Link = Path.Combine(_config["Frontend:https"]!, _config["Frontend:Links:Confirm"]!)
            };

            var emailTemplate = await _razorEngine
                .CompileRenderAsync("WelcomeEmail.cshtml", emailModel);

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
    }
}
