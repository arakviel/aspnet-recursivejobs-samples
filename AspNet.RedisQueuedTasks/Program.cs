using AspNet.RedisQueuedTasks.Data;
using AspNet.RedisQueuedTasks.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace AspNet.RedisQueuedTasks;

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

        // Register Redis connection
        builder.Services.AddSingleton<IConnectionMultiplexer>(provider =>
        {
            var configuration = ConfigurationOptions.Parse("redis:6379,abortConnect=false");
            return ConnectionMultiplexer.Connect(configuration);
        });

        // Register services
        builder.Services.AddSingleton<RedisTaskQueue>(provider =>
        {
            var redis = provider.GetRequiredService<IConnectionMultiplexer>();
            return new RedisTaskQueue(redis, "email_notifications");
        });
        
        builder.Services.AddScoped<ISubscriberRepository, MockSubscriberRepository>();
        builder.Services.AddScoped<IEmailService, EmailService>();
        
        // Register background services
        builder.Services.AddHostedService<RedisQueueProcessorService>();
        builder.Services.AddHostedService<SeriesNotificationService>();

        var host = builder.Build();

        // Run the host
        await host.RunAsync();
    }
}