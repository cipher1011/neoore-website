using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using NeooreWebsite.Models;
using NeooreWebsite.ViewModels;

namespace NeooreWebsite.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<EmailSettings> settings, ILogger<EmailService> logger)
        {
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task<bool> SendContactEnquiryAsync(ContactViewModel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_settings.SmtpHost) ||
                    string.IsNullOrWhiteSpace(_settings.SmtpUser) ||
                    string.IsNullOrWhiteSpace(_settings.SmtpPassword) ||
                    string.IsNullOrWhiteSpace(_settings.ToEmail))
                {
                    _logger.LogWarning("Email settings are not fully configured. Enquiry was not sent.");
                    return false;
                }

                using var message = new MailMessage
                {
                    From = new MailAddress(_settings.FromEmail, _settings.FromName),
                    Subject = $"New Website Enquiry — {model.ServiceOfInterest}",
                    IsBodyHtml = true,
                    Body = BuildHtmlBody(model)
                };

                message.To.Add(_settings.ToEmail);
                message.ReplyToList.Add(new MailAddress(model.Email, model.Name));

                using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
                {
                    EnableSsl = _settings.EnableSsl,
                    Credentials = new NetworkCredential(_settings.SmtpUser, _settings.SmtpPassword),
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false
                };

                await client.SendMailAsync(message);

                _logger.LogInformation("Contact enquiry from {Name} ({Email}) sent successfully.", model.Name, model.Email);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send contact enquiry from {Email}.", model.Email);
                return false;
            }
        }

        private static string BuildHtmlBody(ContactViewModel model)
        {
            // Encode every user-provided value to prevent HTML injection in the email body
            static string E(string? s) => WebUtility.HtmlEncode(s ?? string.Empty);

            return $@"
<!DOCTYPE html>
<html>
<body style='font-family: Arial, sans-serif; color: #1A1D21; line-height: 1.6;'>
    <div style='max-width: 600px; margin: 0 auto; border: 1px solid #E9ECEF; border-radius: 8px; overflow: hidden;'>
        <div style='background-color: #0B2545; color: #FFFFFF; padding: 20px 24px;'>
            <h2 style='margin: 0; color: #FFFFFF;'>New Website Enquiry</h2>
            <p style='margin: 4px 0 0; color: rgba(255,255,255,0.85); font-size: 14px;'>
                Neoore Training Solutions — Website Contact Form
            </p>
        </div>
        <div style='padding: 24px;'>
            <table style='width: 100%; border-collapse: collapse;'>
                <tr>
                    <td style='padding: 8px 0; font-weight: bold; width: 160px; color: #0B2545;'>Name</td>
                    <td style='padding: 8px 0;'>{E(model.Name)}</td>
                </tr>
                <tr>
                    <td style='padding: 8px 0; font-weight: bold; color: #0B2545;'>Company</td>
                    <td style='padding: 8px 0;'>{E(model.Company)}</td>
                </tr>
                <tr>
                    <td style='padding: 8px 0; font-weight: bold; color: #0B2545;'>Phone</td>
                    <td style='padding: 8px 0;'>{E(model.Phone)}</td>
                </tr>
                <tr>
                    <td style='padding: 8px 0; font-weight: bold; color: #0B2545;'>Email</td>
                    <td style='padding: 8px 0;'><a href='mailto:{E(model.Email)}'>{E(model.Email)}</a></td>
                </tr>
                <tr>
                    <td style='padding: 8px 0; font-weight: bold; color: #0B2545;'>Service of Interest</td>
                    <td style='padding: 8px 0;'>{E(model.ServiceOfInterest)}</td>
                </tr>
            </table>

            <hr style='border: none; border-top: 1px solid #E9ECEF; margin: 20px 0;' />

            <h3 style='color: #0B2545; margin: 0 0 8px;'>Message</h3>
            <p style='white-space: pre-wrap; margin: 0;'>{E(model.Message)}</p>
        </div>
        <div style='background-color: #F7F8FA; padding: 16px 24px; font-size: 12px; color: #6C757D;'>
            This enquiry was submitted from the Neoore Training Solutions website contact form.
        </div>
    </div>
</body>
</html>";
        }
    }
}