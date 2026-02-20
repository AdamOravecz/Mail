using MimeKit;
using MimeKit.Text;
using Org.BouncyCastle.Asn1.Cmp;
using Sendmail.Models.DTOs;
using Sendmail.Services.IMail;

namespace Sendmail.Services
{
    public class GoogleMail : ISend
    {
        private readonly IConfiguration configuration;
        public GoogleMail(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public void Send(SendMailDto sendMailDto)
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(configuration["EmailSettings:EmailUserName"]));
            email.To.Add(MailboxAddress.Parse(sendMailDto.To));
            email.Subject = sendMailDto.Subject;
            email.Body = new TextPart(TextFormat.Html) { Text = sendMailDto.Body };

            using var smtp = new MailKit.Net.Smtp.SmtpClient();

            smtp.Connect(configuration.GetSection
                ("EmailSettings:EmailHost").Value, 587,MailKit.Security.SecureSocketOptions.StartTls);
            smtp.Authenticate(configuration.GetSection("EmailSettings:EmailUserName").Value,
                configuration.GetSection("EmailSettings:EmailPassword").Value);
            smtp.Send(email);
            smtp.Disconnect(true);
        }
    }
}

