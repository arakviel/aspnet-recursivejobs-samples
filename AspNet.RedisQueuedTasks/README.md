# Redis Queued Tasks with Docker in ASP.NET Core

This project demonstrates how to implement queued tasks using Redis and Docker in ASP.NET Core for sending email notifications to subscribers of an ongoing series.

## Overview

The project uses Redis as a message queue to handle email notifications. Multiple background services can process the queue concurrently, providing scalability and fault tolerance.

## Components

1. **RedisTaskQueue**: A Redis-based queue implementation using StackExchange.Redis
2. **RedisQueueProcessorService**: Processes email notifications from the Redis queue
3. **SeriesNotificationService**: Simulates new series releases and enqueues email notifications for subscribers
4. **EmailService**: Handles the actual sending of emails via SMTP
5. **Subscriber Repository**: Manages subscriber data (using a mock implementation for demonstration)

## How It Works

1. The `SeriesNotificationService` runs periodically (every 30 seconds in this demo) and simulates a new series episode release.
2. For each new episode, it retrieves all active subscribers and creates email notifications for them.
3. These email notifications are serialized to JSON and enqueued in Redis using the `RedisTaskQueue`.
4. The `RedisQueueProcessorService` continuously monitors the Redis queue and processes email notifications as they become available.
5. The `EmailService` sends the actual emails using SMTP.

## Docker Configuration

The project includes a `docker-compose.yml` file that defines two services:
1. **redis**: Runs a Redis instance using the `redis:7-alpine` image
2. **app**: Runs the ASP.NET Core application

## Key Benefits

- **Scalable**: Multiple instances of the application can process the same Redis queue
- **Persistent**: Redis persists messages even if the application restarts
- **Reliable**: Failed email attempts can be retried or logged for manual handling
- **Dockerized**: Easy deployment and scaling using Docker
- **Efficient**: Redis provides fast queue operations

## Setup and Running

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

2. Build and run the application using Docker Compose:
   ```bash
   docker-compose up --build
   ```

## Customization

You can modify the `SeriesNotificationService` to change how often new series episodes are simulated or integrate with a real data source for series information.

For production scenarios, you might want to consider:
1. Using environment variables for configuration
2. Implementing retry policies for failed email attempts
3. Adding health checks for Redis connectivity
4. Implementing monitoring and alerting