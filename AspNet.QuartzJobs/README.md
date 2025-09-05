# Birthday Notification Service with Quartz.NET

This console application uses Quartz.NET to schedule a daily job that runs at 12:00 PM to check for user birthdays and send email notifications.

## Features

- Daily birthday checking at 12:00 PM using Quartz.NET scheduler
- Email notifications for users with birthdays
- Configurable email settings
- Repository pattern for data access
- Logging of all operations

## Setup

1. Update the email settings in `appsettings.json`:
   ```json
   "EmailSettings": {
     "SmtpServer": "smtp.gmail.com",
     "SmtpPort": 587,
     "SenderEmail": "youremail@gmail.com",
     "SenderPassword": "yourpassword",
     "SenderName": "Birthday Notification Service"
   }
   ```

2. For Gmail, you may need to:
   - Enable 2-factor authentication
   - Generate an App Password to use instead of your regular password

## How It Works

1. The `BirthdayNotificationJob` is scheduled using Quartz.NET in `Program.cs`
2. It runs daily at 12:00 PM (configurable in the job trigger)
3. It checks for users with birthdays today using the `IUserRepository`
4. For each user with a birthday, it sends a congratulatory email

## Customization

- To use with a real database, implement the `IUserRepository` interface with your database logic
- To change the time of day the job runs, modify the cron schedule in `Program.cs`
- To customize the email content, modify the `SendBirthdayEmailAsync` method in `EmailService.cs`

## Testing

To test the service:
1. Update the user data in `MockUserRepository.cs` to include a user with today's date
2. Run the application
3. The job will automatically run at 12:00 PM or you can modify the schedule for testing

## Dependencies

- .NET 9.0
- Quartz.NET 3.13.0
- System.Net.Mail (for email sending)