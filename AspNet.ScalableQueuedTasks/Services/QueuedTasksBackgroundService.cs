using AspNet.ScalableQueuedTasks.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AspNet.ScalableQueuedTasks.Services;

public class QueuedTasksBackgroundService : BackgroundService
{
    private readonly ILogger<QueuedTasksBackgroundService> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly TaskQueue _taskQueue;

    public QueuedTasksBackgroundService(
        ILogger<QueuedTasksBackgroundService> logger,
        IServiceProvider serviceProvider,
        TaskQueue taskQueue)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
        _taskQueue = taskQueue;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Queued Tasks Background Service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var emailNotification = await _taskQueue.DequeueAsync(stoppingToken);
                
                // Process the email notification
                await ProcessEmailNotificationAsync(emailNotification, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                // This is expected when cancellation is requested
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing queued task");
            }
        }

        _logger.LogInformation("Queued Tasks Background Service stopped");
    }

    private async Task ProcessEmailNotificationAsync(Models.EmailNotification emailNotification, CancellationToken stoppingToken)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
            
            _logger.LogInformation("Processing email notification to {Email}", emailNotification.ToEmail);
            
            var success = await emailService.SendEmailAsync(emailNotification);
            
            if (success)
            {
                _logger.LogInformation("Successfully sent email to {Email}", emailNotification.ToEmail);
            }
            else
            {
                _logger.LogWarning("Failed to send email to {Email}", emailNotification.ToEmail);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while sending email to {Email}", emailNotification.ToEmail);
        }
    }
}