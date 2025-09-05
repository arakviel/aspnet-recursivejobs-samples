namespace AspNet.HangfireJobs.Services;

public interface IEmailService
{
    Task SendBirthdayEmailAsync(string userEmail, string userName);
}