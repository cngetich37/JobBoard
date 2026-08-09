using Microsoft.EntityFrameworkCore;
using JobBoard.Domain.Entities;
using JobBoard.Domain.Enums;

namespace JobBoard.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<JobPost> JobPosts { get; set; } = null!;
    public DbSet<JobApplication> JobApplications { get; set; } = null!;
    public DbSet<ApplicationStatusLog> ApplicationStatusLogs { get; set; } = null!;
    public DbSet<SiteSetting> SiteSettings { get; set; } = null!;
    public DbSet<EmployerProfile> EmployerProfiles { get; set; } = null!;
    public DbSet<EmployerVerification> EmployerVerifications { get; set; } = null!;
    public DbSet<JobPostFlag> JobPostFlags { get; set; } = null!;
    public DbSet<NotificationLog> NotificationLogs { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<SiteSetting>().HasKey(s => s.Key);

        modelBuilder.Entity<JobPost>(b =>
        {
            b.HasOne(p => p.EmployerProfile).WithMany(e => e.JobPosts).HasForeignKey(p => p.EmployerProfileId).OnDelete(DeleteBehavior.Cascade);
            b.HasOne(p => p.Category).WithMany().HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
            b.HasMany(p => p.Applications).WithOne(a => a.JobPost).HasForeignKey(a => a.JobPostId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<JobApplication>(b =>
        {
            b.HasOne(a => a.JobSeekerProfile).WithMany(s => s.Applications).HasForeignKey(a => a.JobSeekerProfileId).OnDelete(DeleteBehavior.Cascade);
            b.HasOne(a => a.Resume).WithMany().HasForeignKey(a => a.ResumeId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EmployerProfile>(b =>
        {
            b.HasMany(e => e.JobPosts).WithOne(p => p.EmployerProfile).HasForeignKey(p => p.EmployerProfileId);
        });

        modelBuilder.Entity<JobPostFlag>(b =>
        {
            b.HasOne(f => f.JobPost).WithMany().HasForeignKey(f => f.JobPostId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<NotificationLog>(b =>
        {
            b.Property(n => n.Status).HasConversion<int>();
        });
    }
}
