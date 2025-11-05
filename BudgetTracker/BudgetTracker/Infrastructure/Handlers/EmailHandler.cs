
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace BudgetTracker.Infrastructure.Handlers
{
    public class EmailHandler : IAsyncDisposable
    {
        private readonly SmtpClient _smtpClient;
        private readonly IConfiguration _config;

        public EmailHandler(IConfiguration config)
        {
            _config = config;
            _smtpClient = new SmtpClient();
        }

        public async Task InitializeAsync()
        {
            if (!_smtpClient.IsConnected)
            {
                await _smtpClient.ConnectAsync(
                    _config["Application:Smtp:Host"],
                    _config.GetValue<int>("Application:Smtp:Port"),
                    SecureSocketOptions.StartTls);
            }

            if (!_smtpClient.IsAuthenticated)
            {
                await _smtpClient.AuthenticateAsync(
                    _config["Application:Smtp:Username"],
                    _config["Application:Smtp:Password"]);
            }
        }

        public async Task SendEmailAsync(MimeMessage message)
        {
            if (!_smtpClient.IsConnected || !_smtpClient.IsAuthenticated)
            {
                await InitializeAsync();
            }

            await _smtpClient.SendAsync(message);
        }

        public async ValueTask DisposeAsync()
        {
            if (_smtpClient.IsConnected)
            {
                await _smtpClient.DisconnectAsync(true);
            }

            _smtpClient.Dispose();
        }
    }
}
