using AspNet.RecursiveJobs.Data;
using AspNet.RecursiveJobs.Models;
using Microsoft.Extensions.Hosting;

namespace AspNet.RecursiveJobs.Services;

public class BirthdayNotificationService : BackgroundService
{
    private readonly ILogger<BirthdayNotificationService> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly TimeSpan _timeToRun = new TimeSpan(12, 00, 00); // 12:00 PM

    public BirthdayNotificationService(ILogger<BirthdayNotificationService> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Birthday Notification Service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTime.Now;
            var nextRun = GetNextRunTime(now);
            var delay = nextRun - now;

            _logger.LogInformation("Next birthday check scheduled for {NextRun} (in {Delay})", nextRun, delay);

            // Wait until it's time to run or until cancellation is requested
            if (delay > TimeSpan.Zero)
            {
                await Task.Delay(delay, stoppingToken);
            }

            // Check if cancellation was requested during the delay
            if (stoppingToken.IsCancellationRequested)
                break;

            // Time to check for birthdays
            await CheckBirthdaysAsync(stoppingToken);

            // Wait a bit before the next iteration to avoid multiple executions in the same day
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }

        _logger.LogInformation("Birthday Notification Service stopped");
    }

    private DateTime GetNextRunTime(DateTime now)
    {
        var todayRunTime = now.Date.Add(_timeToRun);
        
        // If today's run time has already passed, schedule for tomorrow
        if (now > todayRunTime)
        {
            return todayRunTime.AddDays(1);
        }
        
        return todayRunTime;
    }

    private async Task CheckBirthdaysAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Checking for birthdays today");

        try
        {
            using var scope = _serviceProvider.CreateScope();
            var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();
            var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

            var users = await userRepository.GetUsersWithBirthdaysTodayAsync();

            foreach (var user in users)
            {
                if (stoppingToken.IsCancellationRequested)
                    break;

                await emailService.SendBirthdayEmailAsync(user.Email, user.Name);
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