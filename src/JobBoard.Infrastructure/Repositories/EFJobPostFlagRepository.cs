using JobBoard.Application.Common.Interfaces;
using JobBoard.Domain.Entities;

namespace JobBoard.Infrastructure.Repositories;

public class EFJobPostFlagRepository : IJobPostFlagRepository
{
    private readonly JobBoard.Infrastructure.Persistence.ApplicationDbContext _db;

    public EFJobPostFlagRepository(JobBoard.Infrastructure.Persistence.ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(JobPostFlag flag, CancellationToken cancellationToken = default)
    {
        await _db.JobPostFlags.AddAsync(flag, cancellationToken);
    }
}
