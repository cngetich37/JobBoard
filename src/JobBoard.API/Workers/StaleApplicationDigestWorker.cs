using Microsoft.Extensions.Hosting;
using JobBoard.Application.Common.Interfaces;
using JobBoard.Domain.Enums;

namespace JobBoard.API.Workers;

public class StaleApplicationDigestWorker : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<StaleApplicationDigestWorker> _logger;

    public StaleApplicationDigestWorker(IServiceProvider services, ILogger<StaleApplicationDigestWorker> logger)
    {
        _services = services;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("StaleApplicationDigestWorker started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _services.CreateScope();
                var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                var notify = scope.ServiceProvider.GetRequiredService<JobBoard.Application.Common.Services.INotificationService>();

                // In-memory store: scan all jobposts and applications and group UnderReview older than 14 days
                // For production, this would be a DB query grouping by employer
                var stale = await uow.JobApplications.GetStaleUnderReviewAsync(TimeSpan.FromDays(14), stoppingToken);
                var byEmployer = stale.GroupBy(a => a.JobPost.EmployerProfileId);
                foreach (var group in byEmployer)
                {
                    var employerId = group.Key;
                    var count = group.Count();
                    var subject = $"You have {count} applicants pending review";
                    var body = $"You have {count} applicants who have been in 'Under Review' for over 14 days. Please review them in your dashboard.";
                    // attempt to fetch employer email from employerProfile
                    var employerProfile = group.First().JobPost.EmployerProfile;
                    var toEmail = employerProfile != null ? employerProfile.UserId.ToString() : string.Empty; // placeholder: actual email lookup requires ApplicationUser

                    await notify.EnqueueEmailAsync(toEmail, subject, body, employerId, stoppingToken);
                }

                await uow.SaveChangesAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "StaleApplicationDigestWorker failure");
            }

            await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
        }
    }
}
