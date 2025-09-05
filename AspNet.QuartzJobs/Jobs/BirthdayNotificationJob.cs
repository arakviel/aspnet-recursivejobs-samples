using AspNet.QuartzJobs.Data;
using AspNet.QuartzJobs.Services;
using Microsoft.Extensions.Logging;
using Quartz;

namespace AspNet.QuartzJobs.Jobs;

[DisallowConcurrentExecution]
public class BirthdayNotificationJob : IJob
{
    private readonly ILogger<BirthdayNotificationJob> _logger;
    private readonly IUserRepository _userRepository;
    private readonly IEmailService _emailService;

    public BirthdayNotificationJob(
        ILogger<BirthdayNotificationJob> logger,
        IUserRepository userRepository,
        IEmailService emailService)
    {
        _logger = logger;
        _userRepository = userRepository;
        _emailService = emailService;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Checking for birthdays today");

        try
        {
            var users = await _userRepository.GetUsersWithBirthdaysTodayAsync();

            foreach (var user in users)
            {
                await _emailService.SendBirthdayEmailAsync(user.Email, user.Name);
                _logger.LogInformation("Birthday email sent to {UserName} ({Email})", user.Name, user.Email);
            }

            _logger.LogInformation("Completed birthday check. Sent {Count} emails", users.Count());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while checking for birthdays");
        }
    }
}