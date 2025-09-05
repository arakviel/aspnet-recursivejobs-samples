using AspNet.ScalableQueuedTasks.Models;

namespace AspNet.ScalableQueuedTasks.Services;

public interface IEmailService
{
    Task<bool> SendEmailAsync(EmailNotification emailNotification);
    Task<bool> SendSeriesNotificationAsync(string userEmail, string userName, string seriesTitle);
}