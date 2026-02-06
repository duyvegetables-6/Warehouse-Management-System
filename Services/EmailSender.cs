using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;
using MimeKit;
using QuanLyKhoHangAkg.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace QuanLyKhoHangAkg.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<EmailSender> _logger;

        public EmailSender(IOptions<EmailSettings> emailSettings, ILogger<EmailSender> logger)
        {
            _emailSettings = emailSettings.Value;
            _logger = logger;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_emailSettings.DisplayName, _emailSettings.Email));
            message.To.Add(MailboxAddress.Parse(email));
            message.Subject = subject;
            message.Body = new TextPart("html") { Text = htmlMessage };

            try
            {
                using var client = new SmtpClient();
                await client.ConnectAsync(_emailSettings.Host, _emailSettings.Port, MailKit.Security.SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_emailSettings.Email, _emailSettings.Password);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                // Log thành công
                _logger.LogInformation("Email đã được gửi thành công đến {Email}", email);
            }
            catch (Exception ex)
            {
                // Ghi log lỗi nếu có
                _logger.LogError(ex, "Lỗi khi gửi email đến {Email}", email);
                throw new InvalidOperationException("Lỗi khi gửi email: " + ex.Message);
            }
        }
    }
}
