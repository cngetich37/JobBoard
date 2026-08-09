using JobBoard.Domain.Entities;
using System.Collections.Generic;

namespace JobBoard.Application.Common.Interfaces;

public interface IFraudHeuristicService
{
    /// <summary>
    /// Runs fraud heuristics for a job post and returns a list of flag types to create.
    /// </summary>
    /// <param name="job">The job post to evaluate.</param>
    /// <returns>List of flag type strings (e.g., "SuspiciousSalary").</returns>
    Task<IReadOnlyList<string>> EvaluateAsync(JobPost job, CancellationToken cancellationToken = default);
}
