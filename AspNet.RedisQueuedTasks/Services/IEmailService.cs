using AspNet.RedisQueuedTasks.Models;

namespace AspNet.RedisQueuedTasks.Services;

public interface IEmailService
{
    Task<bool> SendEmailAsync(EmailNotification emailNotification);
    Task<bool> SendSeriesNotificationAsync(string userEmail, string userName, string seriesTitle);
}