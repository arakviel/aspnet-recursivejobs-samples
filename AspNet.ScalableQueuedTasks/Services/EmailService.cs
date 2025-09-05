using System.Net;
using System.Net.Mail;
using AspNet.ScalableQueuedTasks.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AspNet.ScalableQueuedTasks.Services;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;
    private readonly EmailSettings _emailSettings;

    public EmailService(ILogger<EmailService> logger, IOptions<EmailSettings> emailSettings)
    {
        _logger = logger;
        _emailSettings = emailSettings.Value;
    }

    public async Task<bool> SendEmailAsync(EmailNotification emailNotification)
    {
        try
        {
            using var smtpClient = new SmtpClient(_emailSettings.SmtpServer, _emailSettings.SmtpPort);
            smtpClient.Credentials = new NetworkCredential(_emailSettings.SenderEmail, _emailSettings.SenderPassword);
            smtpClient.EnableSsl = true;
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
            smtpClient.UseDefaultCredentials = false;

            using var mailMessage = new MailMessage
            {
                From = new MailAddress(_emailSettings.SenderEmail, _emailSettings.SenderName),
                Subject = emailNotification.Subject,
                Body = emailNotification.Body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(emailNotification.ToEmail);

            await smtpClient.SendMailAsync(mailMessage);
            
            emailNotification.SentAt = DateTime.Now;
            emailNotification.IsSent = true;
            
            _logger.LogInformation("Email sent successfully to {Email}", emailNotification.ToEmail);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {Email}", emailNotification.ToEmail);
            emailNotification.ErrorMessage = ex.Message;
            return false;
        }
    }

    public async Task<bool> SendSeriesNotificationAsync(string userEmail, string userName, string seriesTitle)
    {
        var emailNotification = new EmailNotification
        {
            ToEmail = userEmail,
            Subject = $"New Episode Alert: {seriesTitle}",
            Body = $"<h1>Hello, {userName}!</h1><p>A new episode of <strong>{seriesTitle}</strong> has been released. Check it out now!</p>",
            CreatedAt = DateTime.Now
        };

        return await SendEmailAsync(emailNotification);
    }
}

public class EmailSettings
{
    public string SmtpServer { get; set; } = string.Empty;
    public int SmtpPort { get; set; }
    public string SenderEmail { get; set; } = string.Empty;
    public string SenderPassword { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
}