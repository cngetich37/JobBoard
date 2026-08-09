using Microsoft.EntityFrameworkCore;
using JobBoard.Application.Common.Interfaces;
using JobBoard.Domain.Entities;

namespace JobBoard.Infrastructure.Repositories;

public class EFJobApplicationRepository : IJobApplicationRepository
{
    private readonly JobBoard.Infrastructure.Persistence.ApplicationDbContext _db;

    public EFJobApplicationRepository(JobBoard.Infrastructure.Persistence.ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<JobApplication>> GetStaleUnderReviewAsync(TimeSpan olderThan, CancellationToken cancellationToken = default)
    {
        var cutoff = DateTimeOffset.UtcNow.Subtract(olderThan);
        return await _db.JobApplications
            .Include(a => a.JobPost)
            .ThenInclude(j => j.EmployerProfile)
            .Where(a => a.Status == JobBoard.Domain.Enums.ApplicationStatus.UnderReview && a.AppliedAt <= cutoff)
            .ToListAsync(cancellationToken);
    }
}
