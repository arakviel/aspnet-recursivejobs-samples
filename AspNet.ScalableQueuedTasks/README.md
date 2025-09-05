# Scalable Queued Tasks with Multiple BackgroundService Workers in ASP.NET Core

This project demonstrates how to implement scalable queued tasks using multiple BackgroundService workers in ASP.NET Core for sending email notifications to subscribers of an ongoing series.

# Scalable Design with Multiple Workers

This implementation demonstrates how to scale queued task processing by running multiple instances of the same background service. In the `Program.cs` file, we register three instances of `QueuedTasksBackgroundService`:

```csharp
// Register multiple instances of the QueuedTasksBackgroundService for scalability
builder.Services.AddHostedService<QueuedTasksBackgroundService>();
builder.Services.AddHostedService<QueuedTasksBackgroundService>();
builder.Services.AddHostedService<QueuedTasksBackgroundService>();
```

Each instance operates independently, consuming tasks from the same shared `TaskQueue`. This approach provides:

1. **Increased Throughput**: Multiple workers can process emails concurrently
2. **Fault Tolerance**: If one worker fails, others continue processing
3. **Resource Utilization**: Better use of available CPU cores
4. **Load Distribution**: Work is automatically distributed among available workers

## How It Works

The project simulates a scenario where a new episode of a series is released periodically, and email notifications need to be sent to all subscribers. Instead of sending emails immediately, which could block the application, the notifications are queued and processed by multiple background services.

## Components

1. **TaskQueue**: A thread-safe queue implementation using `ConcurrentQueue<T>` to store email notifications.
2. **QueuedTasksBackgroundService**: Multiple instances process email notifications from the queue concurrently.
3. **SeriesNotificationService**: Simulates new series releases and enqueues email notifications for subscribers.
4. **EmailService**: Handles the actual sending of emails via SMTP.
5. **Subscriber Repository**: Manages subscriber data (using a mock implementation for demonstration).

## How It Works

1. The `SeriesNotificationService` runs periodically (every 30 seconds in this demo) and simulates a new series episode release.
2. For each new episode, it retrieves all active subscribers and creates email notifications for them.
3. These email notifications are enqueued in the `TaskQueue`.
4. Multiple instances of `QueuedTasksBackgroundService` continuously monitor the queue and process email notifications concurrently as they become available.
5. The `EmailService` sends the actual emails using SMTP.

## Key Benefits

- **Non-blocking**: Email sending doesn't block the main application flow.
- **Scalable**: Multiple background service workers can process the queue concurrently.
- **Reliable**: Failed email attempts can be retried or logged for manual handling.
- **Efficient**: Queuing allows for batch processing and better resource utilization.
- **Load Balanced**: Work is automatically distributed among available workers.

## Setup

1. Update the `appsettings.json` file with your SMTP server settings:
   ```json
   {
     "EmailSettings": {
       "SmtpServer": "your.smtp.server.com",
       "SmtpPort": 587,
       "SenderEmail": "your-email@example.com",
       "SenderPassword": "your-password",
       "SenderName": "Series Notification Service"
     }
   }
   ```

2. Run the application:
   ```bash
   dotnet run
   ```

## Customization

You can modify the `SeriesNotificationService` to change how often new series episodes are simulated or integrate with a real data source for series information.

To adjust the number of worker instances, simply add or remove lines in `Program.cs`:

```csharp
// Register multiple instances of the QueuedTasksBackgroundService for scalability
builder.Services.AddHostedService<QueuedTasksBackgroundService>(); // Worker 1
builder.Services.AddHostedService<QueuedTasksBackgroundService>(); // Worker 2
builder.Services.AddHostedService<QueuedTasksBackgroundService>(); // Worker 3
// Add more workers as needed
```

For production scenarios, you might want to consider:
1. Using a dedicated message queue system (like RabbitMQ or Azure Service Bus) for better scalability
2. Implementing worker health monitoring
3. Adding dynamic scaling based on queue size
4. Implementing retry policies for failed email attempts