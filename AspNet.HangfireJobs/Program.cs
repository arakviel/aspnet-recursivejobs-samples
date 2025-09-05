using AspNet.HangfireJobs.Data;
using AspNet.HangfireJobs.Jobs;
using AspNet.HangfireJobs.Services;
using Hangfire;
using Hangfire.MemoryStorage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AspNet.HangfireJobs;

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
        builder.Services.AddScoped<IEmailService, EmailService>();
        builder.Services.AddScoped<IUserRepository, MockUserRepository>();

        // Add Hangfire services
        builder.Services.AddHangfire(configuration => configuration
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseMemoryStorage());

        // Add Hangfire server
        builder.Services.AddHangfireServer();

        var host = builder.Build();

        // Configure recurring jobs
        using (var scope = host.Services.CreateScope())
        {
            var serviceProvider = scope.ServiceProvider;
            var backgroundJobClient = serviceProvider.GetRequiredService<IBackgroundJobClient>();
            var recurringJobManager = serviceProvider.GetRequiredService<IRecurringJobManager>();
            
            // Enqueue a background job immediately for testing
            backgroundJobClient.Enqueue<BirthdayNotificationJob>(job => job.Execute());
            
            // Schedule a recurring job to run daily at 12:00 PM
            recurringJobManager.AddOrUpdate<BirthdayNotificationJob>(
                "birthday-notification-job",
                job => job.Execute(),
                "0 0 12 * * *"); // Cron expression for daily at 12:00 PM (seconds minutes hours day month dayOfWeek)
        }

        // Run the host
        await host.RunAsync();
    }
}