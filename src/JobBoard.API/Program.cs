using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// If a DefaultConnection string exists, use EF Core; otherwise fall back to in-memory unit of work for local dev
var defaultConn = builder.Configuration.GetConnectionString("DefaultConnection");
if (!string.IsNullOrWhiteSpace(defaultConn))
{
    builder.Services.AddDbContext<JobBoard.Infrastructure.Persistence.ApplicationDbContext>(options => options.UseSqlServer(defaultConn));
    builder.Services.AddScoped<JobBoard.Application.Common.Interfaces.IUnitOfWork, JobBoard.Infrastructure.UnitOfWork.EfUnitOfWork>();
}
else
{
    builder.Services.AddSingleton<JobBoard.Infrastructure.InMemoryUnitOfWork>();
    builder.Services.AddSingleton<JobBoard.Application.Common.Interfaces.IUnitOfWork>(sp => sp.GetRequiredService<JobBoard.Infrastructure.InMemoryUnitOfWork>());
    builder.Services.AddSingleton<JobBoard.Application.Common.Interfaces.IJobPostRepository>(sp => sp.GetRequiredService<JobBoard.Infrastructure.InMemoryUnitOfWork>().JobPosts);
    builder.Services.AddSingleton<JobBoard.Application.Common.Interfaces.IJobPostFlagRepository>(sp => sp.GetRequiredService<JobBoard.Infrastructure.InMemoryUnitOfWork>().JobPostFlags);
    builder.Services.AddSingleton<JobBoard.Application.Common.Interfaces.INotificationLogRepository>(sp => sp.GetRequiredService<JobBoard.Infrastructure.InMemoryUnitOfWork>().NotificationLogs);
}

builder.Services.AddSingleton<JobBoard.Application.Common.Interfaces.IEmailSender, JobBoard.Infrastructure.Services.ConsoleEmailSender>();
builder.Services.AddScoped<JobBoard.Application.Common.Interfaces.IFraudHeuristicService, JobBoard.Infrastructure.Services.FraudHeuristicService>();
builder.Services.AddScoped<JobBoard.Application.Common.Services.INotificationService, JobBoard.Application.Common.Services.NotificationService>();

// Register EF-based repositories if using DbContext
builder.Services.AddScoped<JobBoard.Application.Common.Interfaces.IJobPostRepository>(sp => sp.GetRequiredService<JobBoard.Application.Common.Interfaces.IUnitOfWork>().JobPosts);
builder.Services.AddScoped<JobBoard.Application.Common.Interfaces.IJobPostFlagRepository>(sp => sp.GetRequiredService<JobBoard.Application.Common.Interfaces.IUnitOfWork>().JobPostFlags);
builder.Services.AddScoped<JobBoard.Application.Common.Interfaces.INotificationLogRepository>(sp => sp.GetRequiredService<JobBoard.Application.Common.Interfaces.IUnitOfWork>().NotificationLogs);
builder.Services.AddScoped<JobBoard.Application.Common.Interfaces.IEmployerVerificationRepository>(sp => sp.GetRequiredService<JobBoard.Application.Common.Interfaces.IUnitOfWork>().EmployerVerifications);


builder.Services.AddHostedService<JobBoard.API.Workers.NotificationDispatchWorker>();
builder.Services.AddHostedService<JobBoard.API.Workers.StaleApplicationDigestWorker>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
