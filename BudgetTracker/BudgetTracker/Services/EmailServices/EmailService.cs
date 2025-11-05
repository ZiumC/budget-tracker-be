using BudgetTracker.Infrastructure.EmailTemplates;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.DatabaseModels.AuthorizationDb;
using BudgetTracker.Models.DatabaseModels.MainDb;
using BudgetTracker.Services.EmailServices.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using RazorLight;

namespace BudgetTracker.Services.EmailServices
{
    public class EmailService : IEmailService
    {
        private readonly RazorLightEngine _razorEngine;
        private readonly SmtpClient _smtpClient;
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            string emailTempaltePath = $"Infrastructure{Path.DirectorySeparatorChar}EmailTemplates{Path.DirectorySeparatorChar}";

            _razorEngine = new RazorLightEngineBuilder()
                .UseFileSystemProject(Path.Combine(System.IO.Directory.GetCurrentDirectory(), emailTempaltePath))
                .Build();

            _config = config;
            _smtpClient = new SmtpClient();
        }

        private async Task SendEmail(MimeMessage message)
        {
            await _smtpClient
                .ConnectAsync(
                    _config["Application:Smtp:Host"],
                    _config.GetValue<int>("Application:Smtp:Port"),
                    SecureSocketOptions.StartTls);

            await _smtpClient
                .AuthenticateAsync(
                    _config["Application:Smtp:Username"],
                    _config["Application:Smtp:Password"]);

            await _smtpClient.SendAsync(message);

            await _smtpClient.DisconnectAsync(true);
        }

        public async Task<ServiceStatus<bool>> SendEmailChallangeCode(
            UserModel user,
            ChallangeEmailModel challange)
        {
            var emailModel = new WelcomeEmailModel
            {
                Login = user.Login,
                Code = challange.ChallangeCode,
                Expiriation = challange.ExpiriationDate.ToString(),
                Link = Path.Combine(_config["Frontend:https"]!, _config["Frontend:Links:Confirm"]!)
            };

            var emailTemplate = await _razorEngine
                .CompileRenderAsync("WelcomeEmail.cshtml", emailModel);
            try
            {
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

                await SendEmail(message);
            }
            catch (Exception ex)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.FAILURE,
                    Result = false,
                    Message = ex.Message
                };
            }

            return new ServiceStatus<bool>
            {
                Status = Status.EMAIL_SEND,
                Result = true
            };
        }
    }
}
