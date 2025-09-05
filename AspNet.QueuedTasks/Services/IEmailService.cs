using AspNet.QueuedTasks.Models;

namespace AspNet.QueuedTasks.Services;

public interface IEmailService
{
    Task<bool> SendEmailAsync(EmailNotification emailNotification);
    Task<bool> SendSeriesNotificationAsync(string userEmail, string userName, string seriesTitle);
}