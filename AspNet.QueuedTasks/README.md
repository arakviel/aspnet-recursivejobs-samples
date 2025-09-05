# Queued Tasks with BackgroundService in ASP.NET Core

This project demonstrates how to implement queued tasks using BackgroundService in ASP.NET Core for sending email notifications to subscribers of an ongoing series.

## Overview

The project simulates a scenario where a new episode of a series is released periodically, and email notifications need to be sent to all subscribers. Instead of sending emails immediately, which could block the application, the notifications are queued and processed by background services.

## Components

1. **TaskQueue**: A thread-safe queue implementation using `ConcurrentQueue<T>` to store email notifications.
2. **QueuedTasksBackgroundService**: Processes email notifications from the queue.
3. **SeriesNotificationService**: Simulates new series releases and enqueues email notifications for subscribers.
4. **EmailService**: Handles the actual sending of emails via SMTP.
5. **Subscriber Repository**: Manages subscriber data (using a mock implementation for demonstration).

## How It Works

1. The `SeriesNotificationService` runs periodically (every 30 seconds in this demo) and simulates a new series episode release.
2. For each new episode, it retrieves all active subscribers and creates email notifications for them.
3. These email notifications are enqueued in the `TaskQueue`.
4. The `QueuedTasksBackgroundService` continuously monitors the queue and processes email notifications as they become available.
5. The `EmailService` sends the actual emails using SMTP.

## Key Benefits

- **Non-blocking**: Email sending doesn't block the main application flow.
- **Scalable**: Multiple background services can process the queue concurrently.
- **Reliable**: Failed email attempts can be retried or logged for manual handling.
- **Efficient**: Queuing allows for batch processing and better resource utilization.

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