namespace AspNet.RecursiveJobs.Services;

public interface IEmailService
{
    Task SendBirthdayEmailAsync(string userEmail, string userName);
}