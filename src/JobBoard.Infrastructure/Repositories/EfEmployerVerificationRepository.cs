using Microsoft.EntityFrameworkCore;
using JobBoard.Application.Common.Interfaces;
using JobBoard.Domain.Entities;

namespace JobBoard.Infrastructure.Repositories;

public class EfEmployerVerificationRepository : JobBoard.Application.Common.Interfaces.IEmployerVerificationRepository
{
    private readonly JobBoard.Infrastructure.Persistence.ApplicationDbContext _db;

    public EfEmployerVerificationRepository(JobBoard.Infrastructure.Persistence.ApplicationDbContext db)
    {
        _db = db;
    }

    public Task<EmployerVerification?> GetByEmployerIdAsync(Guid employerId, CancellationToken cancellationToken = default)
    {
        return _db.EmployerVerifications.FirstOrDefaultAsync(e => e.EmployerProfileId == employerId, cancellationToken);
    }

    public async Task AddAsync(EmployerVerification ev, CancellationToken cancellationToken = default)
    {
        await _db.EmployerVerifications.AddAsync(ev, cancellationToken);
    }
}
