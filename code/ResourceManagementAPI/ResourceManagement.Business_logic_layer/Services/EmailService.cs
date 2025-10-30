using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using ResourceManagement.Business_logic_layer.Interfaces;
using System.Net.Mail;
using System.Threading.Tasks;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendWelcomeEmailAsync(string toEmail, string username)
        {
            if (string.IsNullOrEmpty(toEmail))
                return;

            var emailSettings = _configuration.GetSection("EmailSettings");

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(
                emailSettings["SenderName"],
                emailSettings["SenderEmail"]
            ));
            message.To.Add(new MailboxAddress(username, toEmail));
            message.Subject = "Welcome to Kanini Resource Management!";

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                        <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
                            <h2 style='color: #2c3e50; border-bottom: 2px solid #3498db; padding-bottom: 10px;'>
                                Welcome to Kanini Resource Management
                            </h2>
                            <p>Hello <strong>{username}</strong>,</p>
                            <p>Your account has been created successfully.</p>
                            <p>Please click the link below to set your new password:</p>
                            <p>
                                <a href='https://your-frontend-app.com/set-password?email={toEmail}'
                                   style='background-color:#3498db; color:white; padding:10px 15px; text-decoration:none; border-radius:5px;'>
                                   Set Password
                                </a>
                            </p>
                            <p>Best regards,<br/>Kanini Resource Management Team</p>
                        </div>
                    </body>
                    </html>"
            };

            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(emailSettings["SmtpServer"], int.Parse(emailSettings["SmtpPort"]), SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(emailSettings["SenderEmail"], emailSettings["SenderPassword"]);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}
