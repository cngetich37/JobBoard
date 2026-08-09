using Microsoft.Extensions.Hosting;
using JobBoard.Application.Common.Interfaces;
using JobBoard.Domain.Enums;

namespace JobBoard.API.Workers;

public class NotificationDispatchWorker : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<NotificationDispatchWorker> _logger;

    public NotificationDispatchWorker(IServiceProvider services, ILogger<NotificationDispatchWorker> logger)
    {
        _services = services;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("NotificationDispatchWorker started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _services.CreateScope();
                var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                var sender = scope.ServiceProvider.GetRequiredService<IEmailSender>();

                var pending = await uow.NotificationLogs.GetPendingAsync(50, stoppingToken);
                foreach (var note in pending)
                {
                    try
                    {
                        await sender.SendEmailAsync(note.ToEmail, note.Subject, note.Body, stoppingToken);
                        note.Status = NotificationStatus.Sent;
                        note.SentAt = DateTimeOffset.UtcNow;
                        await uow.NotificationLogs.UpdateAsync(note, stoppingToken);
                    }
                    catch (Exception ex)
                    {
                        note.RetryCount += 1;
                        note.LastError = ex.Message;
                        note.Status = note.RetryCount >= 3 ? NotificationStatus.Failed : NotificationStatus.Pending;
                        await uow.NotificationLogs.UpdateAsync(note, stoppingToken);
                        _logger.LogError(ex, "Failed to send notification {Id}", note.Id);
                    }
                }

                await uow.SaveChangesAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "NotificationDispatchWorker loop failure");
            }

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
