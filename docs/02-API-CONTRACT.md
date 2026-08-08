# API Contract Specification

All routes are prefixed `/api`. All request/response bodies are JSON.
All list endpoints return `PaginatedList<T>`:
```csharp
public class PaginatedList<T>
{
    public List<T> Items { get; init; } = [];
    public int TotalCount { get; init; }
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}
```

Auth column: `Anon` = `[AllowAnonymous]`. Role names are exact.

## Auth

| Method | Route | Auth | Body / Query | Response |
|---|---|---|---|---|
| POST | `/api/auth/register` | Anon | `RegisterRequest{Email,Password,FirstName,LastName,Role}` | `201` `AuthResponse{AccessToken,RefreshToken,ExpiresAt}` |
| POST | `/api/auth/login` | Anon | `LoginRequest{Email,Password}` | `200` `AuthResponse` or `401` |
| POST | `/api/auth/refresh` | Anon | `RefreshRequest{AccessToken,RefreshToken}` | `200` `AuthResponse` or `401` |
| POST | `/api/auth/logout` | Authenticated | `RefreshRequest{RefreshToken}` | `204` |

## Jobs

| Method | Route | Auth | Body / Query | Response |
|---|---|---|---|---|
| GET | `/api/jobs` | Anon | Query: `Keyword,CategoryId,City,IsRemote,EmploymentType,SalaryMin,SalaryMax,PageNumber=1,PageSize=20` | `200` `PaginatedList<JobPostSummaryDto>` |
| GET | `/api/jobs/{id}` | Anon | — | `200` `JobPostDetailDto` or `404` |
| POST | `/api/jobs` | `Employer` | `CreateJobPostRequest` | `201` `Guid` (new job id) |
| PUT | `/api/jobs/{id}` | `Employer` + `OwnsJobPosting` | `UpdateJobPostRequest` | `204` or `403`/`404` |
| POST | `/api/jobs/{id}/publish` | `Employer` + `OwnsJobPosting` | — | `204` or `409` (invalid transition) |
| POST | `/api/jobs/{id}/close` | `Employer` + `OwnsJobPosting` | — | `204` |
| DELETE | `/api/jobs/{id}` | `Employer` + `OwnsJobPosting`, only if `Status == Draft` | — | `204` or `409` |
| GET | `/api/jobs/{id}/applicants` | `Employer` + `OwnsJobPosting` | Query: `Status,PageNumber=1,PageSize=20` | `200` `PaginatedList<ApplicantSummaryDto>` |

## Applications (job-seeker side)

| Method | Route | Auth | Body / Query | Response |
|---|---|---|---|---|
| POST | `/api/applications` | `JobSeeker` | `ApplyToJobRequest{JobPostId,ResumeId,CoverLetter?}` | `201` `Guid` or `409` (duplicate/closed) |
| GET | `/api/applications/mine` | `JobSeeker` | Query: `Status,PageNumber=1,PageSize=20` | `200` `PaginatedList<MyApplicationDto>` |
| POST | `/api/applications/{id}/withdraw` | `JobSeeker`, owner only | — | `204` |
| PUT | `/api/applications/{id}/status` | `Employer` + owns the parent job | `UpdateApplicationStatusRequest{NewStatus}` | `204` or `409` |

## Profiles

| Method | Route | Auth | Body / Query | Response |
|---|---|---|---|---|
| GET | `/api/profiles/jobseeker/me` | `JobSeeker` | — | `200` `JobSeekerProfileDto` |
| PUT | `/api/profiles/jobseeker/me` | `JobSeeker` | `UpdateJobSeekerProfileRequest` | `204` |
| POST | `/api/profiles/jobseeker/me/resumes` | `JobSeeker` | multipart file upload | `201` `ResumeDto` |
| DELETE | `/api/profiles/jobseeker/me/resumes/{id}` | `JobSeeker`, owner only | — | `204` |
| GET | `/api/profiles/employer/me` | `Employer` | — | `200` `EmployerProfileDto` |
| PUT | `/api/profiles/employer/me` | `Employer` | `UpdateEmployerProfileRequest` | `204` |

## Categories (reference data)

| Method | Route | Auth | Body / Query | Response |
|---|---|---|---|---|
| GET | `/api/categories` | Anon | — | `200` `List<CategoryDto>` |
| POST | `/api/categories` | `Admin` | `CreateCategoryRequest{Name,ParentCategoryId?}` | `201` `Guid` |
| PUT | `/api/categories/{id}` | `Admin` | `UpdateCategoryRequest{Name}` | `204` |
| DELETE | `/api/categories/{id}` | `Admin`, only if no `JobPost` references it | — | `204` or `409` |

## Admin

| Method | Route | Auth | Body / Query | Response |
|---|---|---|---|---|
| GET | `/api/admin/users` | `Admin` | Query: `Role,IsActive,PageNumber=1,PageSize=20` | `200` `PaginatedList<AdminUserDto>` |
| POST | `/api/admin/users/{id}/deactivate` | `Admin` | — | `204` |
| POST | `/api/admin/users/{id}/reactivate` | `Admin` | — | `204` |
| GET | `/api/admin/settings` | `Admin` | — | `200` `List<SiteSettingDto>` |
| PUT | `/api/admin/settings/{key}` | `Admin` | `UpdateSiteSettingRequest{Value}` | `204` |

## Standard error shape (all non-2xx responses)

```json
{
  "type": "https://httpstatuses.com/409",
  "title": "Duplicate application",
  "status": 409,
  "detail": "You have already applied to this job.",
  "traceId": "00-abc123..."
}
```
Use ASP.NET Core's built-in `ProblemDetails` for this — do not invent a
custom error envelope.

## Rate limiting

- `GET /api/jobs` and `GET /api/jobs/{id}`: fixed window, 60 requests/minute
  per IP (public, anonymous, high-traffic — protect against scraping/abuse).
- `POST /api/auth/login`: fixed window, 10 requests/minute per IP (brute-force
  mitigation).
- All other endpoints: default global limiter, 100 requests/minute per
  authenticated user.
