using JobBoard.Application.Common.Interfaces;
using JobBoard.Infrastructure.Repositories;
using JobBoard.Infrastructure.Persistence;

namespace JobBoard.Infrastructure.UnitOfWork;

public class EfUnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _db;

    public EfUnitOfWork(ApplicationDbContext db)
    {
        _db = db;
        JobPosts = new EFJobPostRepository(db);
        JobPostFlags = new EFJobPostFlagRepository(db);
        NotificationLogs = new EFNotificationLogRepository(db);
        EmployerVerifications = new EfEmployerVerificationRepository(db);
        JobApplications = new EFJobApplicationRepository(db);
    }

    public IJobPostRepository JobPosts { get; }
    public IJobPostFlagRepository JobPostFlags { get; }
    public INotificationLogRepository NotificationLogs { get; }
    public IEmployerVerificationRepository EmployerVerifications { get; }
    public JobBoard.Application.Common.Interfaces.IJobApplicationRepository JobApplications { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _db.SaveChangesAsync(cancellationToken);
    }
}
