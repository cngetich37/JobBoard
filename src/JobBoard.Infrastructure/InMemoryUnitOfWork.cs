using JobBoard.Application.Common.Interfaces;

namespace JobBoard.Infrastructure;

public class InMemoryUnitOfWork : IUnitOfWork
{
    public InMemoryUnitOfWork()
    {
        JobPosts = new Repositories.InMemoryJobPostRepository();
        JobPostFlags = new Repositories.InMemoryJobPostFlagRepository();
        NotificationLogs = new Repositories.InMemoryNotificationLogRepository();
        JobApplications = new Repositories.InMemoryJobApplicationRepository();
        EmployerVerifications = new Repositories.InMemoryEmployerVerificationRepository();

    }

    public IJobPostRepository JobPosts { get; }
    public IJobPostFlagRepository JobPostFlags { get; }
    public INotificationLogRepository NotificationLogs { get; }
    public IEmployerVerificationRepository EmployerVerifications { get; }
    public JobBoard.Application.Common.Interfaces.IJobApplicationRepository JobApplications { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // In-memory store applies changes immediately
        return Task.FromResult(0);
    }
}
