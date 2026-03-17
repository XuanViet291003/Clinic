using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using ClinicBE.Core.Constants;

namespace ClinicBE.BUS.Services
{
    public class SmtpService
    {
        public async Task SendEmailAsync(string title, string body, List<string> recipients)
        {
            using (var client = new SmtpClient(DefaultSMTPConfig.Host, DefaultSMTPConfig.Port))
            {
                client.EnableSsl = DefaultSMTPConfig.EnableSsl;
                client.Credentials = new NetworkCredential(DefaultSMTPConfig.Username, DefaultSMTPConfig.Password);

                var mail = new MailMessage()
                {
                    From = new MailAddress(DefaultSMTPConfig.SenderEmail, DefaultSMTPConfig.SenderName),
                    Subject = title,
                    Body = body,
                    IsBodyHtml = true
                };
                foreach (var email in recipients)
                {
                    mail.To.Add(email);
                }
                try
                {
                    await client.SendMailAsync(mail);
                }
                catch (Exception ex)
                {
                    throw new Exception($"SMTP send failed: {ex.Message}", ex);
                }
            }
        }
    }
}

