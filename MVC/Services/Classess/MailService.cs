using MailKit;
using MailKit.Net.Proxy;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit.Net.Smtp;
using MVC.MailHelpers;
using MVC.Services.Interfaces;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Text;
namespace MVC.Services.Classess
{
    public class MailService : Interfaces.IMailService
    {
        private readonly MailSettings _settings;
        public MailService(IOptions<MailSettings> options) => _settings = options.Value;

        public async Task SendEmail(Email email)
        {
            // 1: Build The Message: from, To, Subject, Html Body
            var mail = new MimeMessage { Subject = email.Subject };
            mail.From.Add(new MailboxAddress(_settings.DisplayName, _settings.Email));
            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.Body = new TextPart("html") { Text = email.Body };

            // 2: SMTP Connect => Authenticate => Send => Disconnect
            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_settings.Email, _settings.Password);
            await smtp.SendAsync(mail);
            await smtp.DisconnectAsync(true);
        }
    }
}
