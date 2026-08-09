using MediatR;
using JobBoard.Application.Common.Interfaces;
using JobBoard.Domain.Entities;
using JobBoard.Domain.Enums;

namespace JobBoard.Application.Jobs.Commands.PublishJobPost;

public record PublishJobPostCommand(Guid JobPostId) : IRequest<Unit>;

public class PublishJobPostCommandHandler : IRequestHandler<PublishJobPostCommand, Unit>
{
    private readonly IUnitOfWork _uow;
    private readonly IFraudHeuristicService _heuristics;

    public PublishJobPostCommandHandler(IUnitOfWork uow, IFraudHeuristicService heuristics)
    {
        _uow = uow;
        _heuristics = heuristics;
    }

    public async Task<Unit> Handle(PublishJobPostCommand request, CancellationToken cancellationToken)
    {
        var job = await _uow.JobPosts.GetByIdAsync(request.JobPostId, cancellationToken);
        if (job == null) throw new KeyNotFoundException("Job post not found");

        // Run heuristics (placeholder)
        var flags = await _heuristics.EvaluateAsync(job, cancellationToken);
        foreach (var f in flags)
        {
            var flag = new JobPostFlag
            {
                JobPostId = job.Id,
                FlagType = f,
                Details = null,
                ReportedAt = DateTimeOffset.UtcNow
            };
            await _uow.JobPostFlags.AddAsync(flag, cancellationToken);
        }

        // Determine trust tier via EmployerVerification
        var ev = await _uow.EmployerVerifications.GetByEmployerIdAsync(job.EmployerProfileId, cancellationToken);
        var tier = ev?.Tier ?? "Unverified";

        if (tier == "ManuallyVerified")
        {
            job.Status = JobStatus.Published;
        }
        else if (tier == "DomainVerified")
        {
            job.Status = flags.Any() ? JobStatus.PendingReview : JobStatus.Published;
        }
        else
        {
            // Unverified and other tiers always go to PendingReview
            job.Status = JobStatus.PendingReview;
        }

        if (job.Status == JobStatus.Published)
        {
            job.PostedAt = DateTimeOffset.UtcNow;
            job.ExpiresAt = job.PostedAt?.AddDays(30);
        }

        await _uow.JobPosts.UpdateAsync(job, cancellationToken);

        // If published, create a notification to the employer (outbox)
        var note = new NotificationLog
        {
            ToUserId = null,
            ToEmail = string.Empty,
            Subject = job.Status == JobStatus.Published ? "Your job is live" : "Your job is pending review",
            Body = string.Empty,
            CreatedAt = DateTimeOffset.UtcNow,
            Status = NotificationStatus.Pending
        };
        await _uow.NotificationLogs.AddAsync(note, cancellationToken);

        await _uow.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
