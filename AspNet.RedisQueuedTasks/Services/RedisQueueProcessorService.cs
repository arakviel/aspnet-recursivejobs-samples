using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AspNet.RedisQueuedTasks.Services;

public class RedisQueueProcessorService : BackgroundService
{
    private readonly ILogger<RedisQueueProcessorService> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly RedisTaskQueue _taskQueue;
    private readonly TimeSpan _pollingInterval = TimeSpan.FromSeconds(1);

    public RedisQueueProcessorService(
        ILogger<RedisQueueProcessorService> logger,
        IServiceProvider serviceProvider,
        RedisTaskQueue taskQueue)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
        _taskQueue = taskQueue;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Redis Queue Processor Service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Dequeue and process email notifications
                await ProcessEmailNotificationsAsync(stoppingToken);
                
                // Wait before polling again
                await Task.Delay(_pollingInterval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                // This is expected when cancellation is requested
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in Redis Queue Processor Service");
            }
        }

        _logger.LogInformation("Redis Queue Processor Service stopped");
    }

    private async Task ProcessEmailNotificationsAsync(CancellationToken stoppingToken)
    {
        try
        {
            // Get queue length for logging
            var queueLength = await _taskQueue.GetQueueLengthAsync();
            if (queueLength > 0)
            {
                _logger.LogInformation("Processing {Count} email notifications from Redis queue", queueLength);
            }

            // Process all available notifications in the queue
            while (!stoppingToken.IsCancellationRequested)
            {
                var emailNotification = await _taskQueue.DequeueAsync();
                if (emailNotification == null)
                {
                    // No more items in the queue
                    break;
                }

                // Process the email notification
                await ProcessEmailNotificationAsync(emailNotification, stoppingToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while processing email notifications from Redis queue");
        }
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