using AspNet.QuartzJobs.Data;
using AspNet.QuartzJobs.Jobs;
using AspNet.QuartzJobs.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Quartz;

namespace AspNet.QuartzJobs;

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

        // Add Quartz services
        builder.Services.AddQuartz(q =>
        {
            // Configure a job and trigger
            var jobKey = new JobKey("BirthdayNotificationJob");
            q.AddJob<BirthdayNotificationJob>(jobKey, j => j.WithDescription("Sends birthday notifications"));

            // Create a trigger that runs daily at 12:00 PM
            q.AddTrigger(t => t
                .ForJob(jobKey)
                .WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(12, 00))
                .WithDescription("Runs daily at 12:00 PM"));
        });

        // Add Quartz hosted service
        builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

        var host = builder.Build();

        // Run the host
        await host.RunAsync();
    }
}