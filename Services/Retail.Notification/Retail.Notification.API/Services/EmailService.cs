
using Microsoft.Extensions.Options;
using MailKit.Security;
using MimeKit;
using Retail.Notification.API.Interfaces;
using Retail.Notification.API.Settings;
using MailKit;

namespace Retail.Notification.API.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task SendEmailAsync(
            string toEmail,
            string subject,
            string body,
            bool isHtml = true,
            CancellationToken cancellationToken = default)
        {
            var message = new MimeMessage();

            message.From.Add(
                new MailboxAddress(
                    _settings.SenderName,
                    _settings.SenderEmail));

            message.To.Add(
                MailboxAddress.Parse(toEmail));

            message.Subject = subject;

            message.Body = new BodyBuilder
            {
                HtmlBody = isHtml ? body : null,
                TextBody = isHtml ? null : body
            }.ToMessageBody();

            using var smtpClient =
                new MailKit.Net.Smtp.SmtpClient();

            await smtpClient.ConnectAsync(
                _settings.SmtpServer,
                _settings.Port,
                MailKit.Security.SecureSocketOptions.StartTls,
                cancellationToken);

            await smtpClient.AuthenticateAsync(
                _settings.Username,
                _settings.Password,
                cancellationToken);

            await smtpClient.SendAsync(
                message,
                cancellationToken: cancellationToken);

            await smtpClient.DisconnectAsync(
                true,
                cancellationToken);
        }
    }
}
