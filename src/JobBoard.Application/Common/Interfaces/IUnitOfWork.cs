using JobBoard.Domain.Entities;

namespace JobBoard.Application.Common.Interfaces;

public interface IJobPostRepository
{
    Task<JobPost?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(JobPost job, CancellationToken cancellationToken = default);
    Task UpdateAsync(JobPost job, CancellationToken cancellationToken = default);
}

public interface IJobPostFlagRepository
{
    Task AddAsync(JobPostFlag flag, CancellationToken cancellationToken = default);
}

public interface INotificationLogRepository
{
    Task AddAsync(NotificationLog log, CancellationToken cancellationToken = default);
    Task<IEnumerable<NotificationLog>> GetPendingAsync(int max = 50, CancellationToken cancellationToken = default);
    Task UpdateAsync(NotificationLog log, CancellationToken cancellationToken = default);
}

public interface IEmployerVerificationRepository
{
    Task<EmployerVerification?> GetByEmployerIdAsync(Guid employerId, CancellationToken cancellationToken = default);
    Task AddAsync(EmployerVerification ev, CancellationToken cancellationToken = default);
}

public interface IUnitOfWork
{
    IJobPostRepository JobPosts { get; }
    IJobPostFlagRepository JobPostFlags { get; }
    INotificationLogRepository NotificationLogs { get; }
    IEmployerVerificationRepository EmployerVerifications { get; }
    JobBoard.Application.Common.Interfaces.IJobApplicationRepository JobApplications { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
