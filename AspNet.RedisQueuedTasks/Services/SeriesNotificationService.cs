using AspNet.RedisQueuedTasks.Data;
using AspNet.RedisQueuedTasks.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AspNet.RedisQueuedTasks.Services;

public class SeriesNotificationService : BackgroundService
{
    private readonly ILogger<SeriesNotificationService> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly RedisTaskQueue _taskQueue;

    public SeriesNotificationService(
        ILogger<SeriesNotificationService> logger,
        IServiceProvider serviceProvider,
        RedisTaskQueue taskQueue)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
        _taskQueue = taskQueue;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Series Notification Service started");

        // For demonstration purposes, we'll simulate a new series release every 30 seconds
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Simulate a new series release
                await SimulateNewSeriesReleaseAsync(stoppingToken);
                
                // Wait for 30 seconds before the next simulation
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                // This is expected when cancellation is requested
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in Series Notification Service");
            }
        }

        _logger.LogInformation("Series Notification Service stopped");
    }

    private async Task SimulateNewSeriesReleaseAsync(CancellationToken stoppingToken)
    {
        var seriesTitle = $"Amazing Series - Episode {DateTime.Now:HH:mm:ss}";
        
        _logger.LogInformation("New series episode released: {SeriesTitle}", seriesTitle);

        try
        {
            using var scope = _serviceProvider.CreateScope();
            var subscriberRepository = scope.ServiceProvider.GetRequiredService<ISubscriberRepository>();
            
            var subscribers = await subscriberRepository.GetActiveSubscribersAsync();
            
            foreach (var subscriber in subscribers)
            {
                if (stoppingToken.IsCancellationRequested)
                    break;
                    
                // Create email notification for each subscriber
                var emailNotification = new EmailNotification
                {
                    ToEmail = subscriber.Email,
                    Subject = $"New Episode Alert: {seriesTitle}",
                    Body = $"<h1>Hello, {subscriber.Name}!</h1><p>A new episode of <strong>{seriesTitle}</strong> has been released. Check it out now!</p>",
                    CreatedAt = DateTime.Now
                };
                
                // Enqueue the email notification
                await _taskQueue.EnqueueAsync(emailNotification);
                
                _logger.LogInformation("Queued email notification for {Email}", subscriber.Email);
            }
            
            _logger.LogInformation("Queued {Count} email notifications for new series episode", subscribers.Count());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while queuing email notifications for new series episode");
        }
    }
}