using Microsoft.EntityFrameworkCore;
using JobBoard.Application.Common.Interfaces;
using JobBoard.Domain.Entities;

namespace JobBoard.Infrastructure.Repositories;

public class EFJobPostRepository : IJobPostRepository
{
    private readonly JobBoard.Infrastructure.Persistence.ApplicationDbContext _db;

    public EFJobPostRepository(JobBoard.Infrastructure.Persistence.ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(JobPost job, CancellationToken cancellationToken = default)
    {
        await _db.JobPosts.AddAsync(job, cancellationToken);
    }

    public Task<JobPost?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _db.JobPosts.Include(p => p.EmployerProfile).FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public Task UpdateAsync(JobPost job, CancellationToken cancellationToken = default)
    {
        _db.JobPosts.Update(job);
        return Task.CompletedTask;
    }
}
