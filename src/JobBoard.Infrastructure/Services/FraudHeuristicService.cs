using JobBoard.Application.Common.Interfaces;
using JobBoard.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Infrastructure.Services;

public class FraudHeuristicService : IFraudHeuristicService
{
    private readonly JobBoard.Infrastructure.Persistence.ApplicationDbContext _db;

    public FraudHeuristicService(JobBoard.Infrastructure.Persistence.ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<string>> EvaluateAsync(JobPost job, CancellationToken cancellationToken = default)
    {
        var flags = new List<string>();

        // Gather comparable published jobs in same category
        var comparable = _db.JobPosts.Where(p => p.CategoryId == job.CategoryId && p.Status == JobBoard.Domain.Enums.JobStatus.Published && (p.SalaryMin.HasValue || p.SalaryMax.HasValue));
        var count = await comparable.CountAsync(cancellationToken);

        // compute midpoint for this job if possible
        decimal? jobMid = null;
        if (job.SalaryMin.HasValue || job.SalaryMax.HasValue)
        {
            var min = job.SalaryMin ?? job.SalaryMax ?? 0;
            var max = job.SalaryMax ?? job.SalaryMin ?? 0;
            jobMid = (min + max) / 2;
        }

        if (count >= 5 && jobMid.HasValue)
        {
            var mids = await comparable.Select(p => ((p.SalaryMin ?? p.SalaryMax ?? 0) + (p.SalaryMax ?? p.SalaryMin ?? 0)) / 2).ToListAsync(cancellationToken);
            var avg = mids.Average();
            if (jobMid < avg * 0.4m || jobMid > avg * 3m)
            {
                flags.Add("SuspiciousSalary");
            }

            // top 10% threshold
            var sorted = mids.OrderBy(x => x).ToList();
            var idx = (int)Math.Ceiling(sorted.Count * 0.9m) - 1;
            if (idx < 0) idx = 0;
            var top90 = sorted[Math.Min(idx, sorted.Count - 1)];
            if (jobMid > top90 && job.EmployerProfile != null)
            {
                // Check account age for NewAccountHighValue
                var employer = await _db.EmployerProfiles.FindAsync(new object[] { job.EmployerProfileId }, cancellationToken);
                if (employer != null && (DateTimeOffset.UtcNow - employer.CreatedAt) <= TimeSpan.FromHours(24))
                {
                    flags.Add("NewAccountHighValue");
                }
            }
        }

        // Payment request language
        var denySetting = await _db.SiteSettings.FirstOrDefaultAsync(s => s.Key == "FraudDenyList", cancellationToken);
        var denyList = new List<string> { "pay for training", "purchase your own equipment", "processing fee", "wire transfer", "buy gift cards", "reimburse you after" };
        if (denySetting != null && !string.IsNullOrWhiteSpace(denySetting.Value))
        {
            denyList.AddRange(denySetting.Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
        }

        var textToCheck = string.Join(" ", new[] { job.Description, job.Requirements }).ToLowerInvariant();
        foreach (var phrase in denyList)
        {
            if (!string.IsNullOrWhiteSpace(phrase) && textToCheck.Contains(phrase.ToLowerInvariant()))
            {
                flags.Add("PaymentRequestLanguage");
                break;
            }
        }

        // No web presence
        var employerProfile = await _db.EmployerProfiles.FindAsync(new object[] { job.EmployerProfileId }, cancellationToken);
        if (employerProfile != null && string.IsNullOrWhiteSpace(employerProfile.WebsiteUrl))
        {
            flags.Add("NoWebPresence");
        }

        // Deduplicate flags
        return flags.Distinct().ToList();
    }
}
