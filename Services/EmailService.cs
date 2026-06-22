using System.Net.Mail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using MailKit.Net.Smtp;
using MimeKit;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;


namespace Pasha_Core.Services
{
    public class EmailOptions
    {
        public int? UserID { get; set; }
        public int? StoreID { get; set; }
        public string? SentTo { get; set; }
        public required string Subject { get; set; }
        public required string Body { get; set; }
    }
    public class EmailNotification
    {
        public required string EmailSubject { get; set; }
        public required string EmailBody { get; set; }
        public required string SentToEmail { get; set; }
        public string? SentFromEmail { get; set; }
        public DateTime SendDateTime { get; set; } = DateTime.UtcNow;
        public int? UserId { get; set; }

    }
    public class EmailService
    {
        private readonly string HOST, PORT, EMAIL, PASSWORD, FROM;

        public EmailService(IConfiguration configuration)
        {
            HOST = configuration.GetValue<string?>("EmailSettings:Host") ?? throw new Exception("Email host not found");
            PORT = configuration.GetValue<string?>("EmailSettings:Port") ?? throw new Exception("Email port not found");
            EMAIL = configuration.GetValue<string?>("EmailSettings:Email") ?? throw new Exception("Email email not found");
            FROM = configuration.GetValue<string?>("EmailSettings:From") ?? throw new Exception("Email from not found");
            PASSWORD = configuration.GetValue<string?>("EmailSettings:Password") ?? throw new Exception("Email password not found");
        }
        public void SendInternalEmail(EmailOptions options)
        {
            if (string.IsNullOrEmpty(options.Body))
            {
                throw new Exception("Email body must be provided.");
            }

            if (string.IsNullOrEmpty(options.Subject))
            {
                throw new Exception("Email subject must be provided.");
            }

            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(FROM, EMAIL));
            message.To.Add(new MailboxAddress(options.SentTo, options.SentTo));
            message.Subject = options.Subject;

            //if (!string.IsNullOrEmpty(cc))
            //{
            //    message.Cc.Add(new MailboxAddress("", cc));
            //}

            // Check if body contains HTML and set appropriate content type
            bool isHtml = options.Body.TrimStart().StartsWith("<") || options.Body.Contains("<html");
            message.Body = new TextPart(isHtml ? "html" : "plain")
            {
                Text = options.Body
            };
            using var client = new SmtpClient();


            client.Connect(HOST, 465, true);
            // Note: only needed if the SMTP server requires authentication
            client.Authenticate(EMAIL, PASSWORD);

            // Note: only needed if the SMTP server requires authentication

            client.Send(message);
            client.Disconnect(true);
        }

        public void SendEmail(EmailNotification notification)
        {

            var options = new EmailOptions
            {
                Body = notification.EmailBody,
                Subject = notification.EmailSubject,
                UserID = notification.UserId,
                SentTo = notification.SentToEmail,
            };

            //BackgroundJob.Enqueue<EmailService>(e => e.SendInternalEmail(options));
            SendInternalEmail(options);
        }
    }
}
