using AspNet.ScalableQueuedTasks.Data;
using AspNet.ScalableQueuedTasks.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AspNet.ScalableQueuedTasks;

class Program
{
    static async Task Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);

        // Configure logging
        builder.Logging.AddConsole();

        // Configure email settings
        builder.Services.Configure<EmailSettings>(
            builder.Configuration.GetSection("EmailSettings"));

        // Register services
        builder.Services.AddSingleton<TaskQueue>();
        builder.Services.AddScoped<ISubscriberRepository, MockSubscriberRepository>();
        builder.Services.AddScoped<IEmailService, EmailService>();
        
        // Register background services
        // Register multiple instances of the QueuedTasksBackgroundService for scalability
        builder.Services.AddHostedService<QueuedTasksBackgroundService>();
        builder.Services.AddHostedService<QueuedTasksBackgroundService>();
        builder.Services.AddHostedService<QueuedTasksBackgroundService>();
        
        // Register the SeriesNotificationService to enqueue notifications
        builder.Services.AddHostedService<SeriesNotificationService>();

        var host = builder.Build();

        // Run the host
        await host.RunAsync();
    }
}