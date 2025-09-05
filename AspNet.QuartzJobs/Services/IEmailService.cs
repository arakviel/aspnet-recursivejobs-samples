namespace AspNet.QuartzJobs.Services;

public interface IEmailService
{
    Task SendBirthdayEmailAsync(string userEmail, string userName);
}