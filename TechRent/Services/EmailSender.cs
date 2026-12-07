using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;

namespace TechRent.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;

        public EmailSender(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var username = _configuration["EMAIL_HOST_USER"]
                ?? _configuration["EmailSettings:Username"];
            var password = _configuration["EMAIL_HOST_PASSWORD"]
                ?? _configuration["EmailSettings:Password"];
            var senderEmail = _configuration["EmailSettings:SenderEmail"] ?? username;

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("RentSport", senderEmail));
            message.To.Add(MailboxAddress.Parse(email));
            message.Subject = subject;
            message.Body = new TextPart(TextFormat.Html) { Text = htmlMessage };

            var port = int.Parse(_configuration["EmailSettings:SmtpPort"] ?? "587");
            var secureSocketOptions = port == 465
                ? SecureSocketOptions.SslOnConnect
                : SecureSocketOptions.StartTls;

            using var client = new SmtpClient();
            await client.ConnectAsync(
                _configuration["EmailSettings:SmtpServer"],
                port,
                secureSocketOptions);
            await client.AuthenticateAsync(username, password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}