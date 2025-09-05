using AspNet.RecursiveJobs.Data;
using AspNet.RecursiveJobs.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IUserRepository, MockUserRepository>();
builder.Services.AddHostedService<BirthdayNotificationService>();

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();