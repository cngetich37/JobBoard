# Business Process Specification — JobBoard Platform

`docs/00-ARCHITECTURE.md` through `docs/03-DATABASE-SCHEMA.md` describe the
system. This document describes how the system actually *behaves* as a
two-sided marketplace — the triggers, automation, and trust mechanisms that
turn a working CRUD app into a functional job board. Architecture and UI
being complete does not make the business process work; the process is what
makes the arrows between screens fire on their own. `TASK-031` through
`TASK-039` in `docs/TASKS.md` implement exactly this document.

## 1. Why "architecture done" ≠ "product works"

A job board is a two-sided marketplace: job seekers only get value if real
jobs exist, employers only pay to post if job seekers show up. Three things
break that loop if left unhandled, regardless of how clean the code is:

1. **Cold start.** A new board has zero jobs and zero applicants on day
   one. Neither side returns until the other has already shown up.
2. **No trust/moderation layer.** Industry estimates put **50–67% of
   online job postings as fake, duplicate, or "ghost" listings** — roles
   that never intended to hire, posted to harvest resumes or pad a
   pipeline illusion. A board that publishes everything an employer
   submits fills with garbage within weeks and job seekers stop trusting
   it.
3. **No notification/status engine.** An ATS's entire value proposition is
   that a status change on one side produces an action on the other
   (recruiter marks "shortlisted" → candidate is emailed). Without that
   wiring, `JobApplication.Status` is a column nobody ever looks at.

Everything below addresses one of these three.

## 2. Employer trust tiers

Do not let a freshly registered `EmployerProfile` publish directly. Gate on
a trust tier, assigned automatically at registration and upgradable by an
admin:

| Tier | How it's reached | What it allows |
|---|---|---|
| `Unverified` | Default; registration email domain is a free provider (gmail.com, yahoo.com, outlook.com, hotmail.com) or doesn't match `EmployerProfile.WebsiteUrl` | Can create `Draft` jobs only. Every publish attempt is forced to `PendingReview`, never auto-published. |
| `DomainVerified` | Registration email domain matches `EmployerProfile.WebsiteUrl` domain | Jobs auto-publish unless a fraud heuristic (§3) flags them, in which case they still fall back to `PendingReview`. |
| `ManuallyVerified` | Admin reviews business registration/site and approves via `POST /api/admin/employers/{id}/verify` | Jobs auto-publish even if flagged (flag is still recorded for audit); eligible for featured placement. |

This mirrors how Handshake and LinkedIn gate employer trust — domain-match
email verification as the cheap first filter, human review as the
authoritative second one. New entity: `EmployerVerification`.

## 3. Job posting lifecycle: moderation, not just states

`JobStatus` already has the right shape
(`Draft → PendingReview → Published → Closed/Expired`). The process is what
drives each transition:

| Transition | Trigger |
|---|---|
| `Draft → PendingReview` | Employer clicks Publish. Fraud heuristics run before anything becomes visible. |
| `PendingReview → Published` | Auto, for `DomainVerified`/`ManuallyVerified` employers with no open flags. Otherwise waits for admin approval via the moderation queue. |
| `Published → Expired` | **Scheduled**, not user-triggered — a daily worker expires anything past `ExpiresAt` (default 30/60/90 days from `PostedAt`). This alone is the biggest lever against "ghost job" complaints: stale postings disappear instead of sitting live indefinitely. |
| `Published → Closed` | Employer action, ideally auto-suggested once an application on that job reaches `Hired`. |

### Fraud heuristics (run at every publish attempt)

| Check | Flag raised | Logic |
|---|---|---|
| Salary outlier | `SuspiciousSalary` | `SalaryMin`/`Max` outside `[0.4x, 3x]` of the category average. Skipped if fewer than 5 comparable published jobs exist in that category (avoid false positives on thin data). |
| Payment-request language | `PaymentRequestLanguage` | Description/Requirements matches a configurable deny-list phrase (seed: "pay for training", "purchase your own equipment", "processing fee", "wire transfer", "buy gift cards", "reimburse you after"). Stored in `SiteSetting` so it's editable without a deploy — this list needs to evolve as scam phrasing evolves. |
| New account, high value | `NewAccountHighValue` | Employer account under 24 hours old **and** salary in the top 10% for its category. |
| No web presence | `NoWebPresence` | `EmployerProfile.WebsiteUrl` is empty. |

A flag doesn't necessarily block the post (a `ManuallyVerified` employer's
job still publishes) but it always creates a `JobPostFlag` row so there's an
audit trail, and it always forces `PendingReview` for anyone below
`ManuallyVerified`. This split — flag vs. block — matters: over-blocking
legitimate small employers who happen to trip a heuristic is its own trust
failure.

### Job seeker reporting + moderation queue

Job seekers can flag any job via `POST /api/jobs/{id}/report`
(`FlagType = UserReported`) — this is the same mechanism LinkedIn, Indeed,
and ZipRecruiter expose, and it's often faster at catching scams than
automated heuristics because a human reading the posting notices things a
rule can't (a phone number that doesn't match the company, a Telegram
handle in the description). All open flags — automated or user-reported —
surface in `GET /api/admin/moderation/queue` for an admin to approve or
reject. Reject always sends the employer a `NotificationLog` explaining why
— a job should never silently vanish on an employer with no explanation.

## 4. Application pipeline — the notification loop

A raw `ApplicationStatus` enum with no automation is a database, not a
process. Every status change should produce a notification, and stalled
applications should surface as a bottleneck before they cause a poor
candidate experience.

| Status reached | Automatic action |
|---|---|
| `Submitted` | Confirmation email to job seeker. If it's the employer's first-ever application, a small "you've got your first applicant" nudge — a genuine engagement lever for a new employer, not decoration. |
| `UnderReview` | Starts a time-in-stage clock (via `ApplicationStatusLog` timestamps). |
| *(14+ days with no movement)* | Employer gets a **daily digest**, not a per-application ping: "You have 8 applicants waiting over 2 weeks." This is the single highest-leverage automation in the whole system — "applicants stuck in Under Review" is the most commonly cited ATS bottleneck in 2026 industry guidance. |
| `Shortlisted` | Email to job seeker. |
| `Rejected` | Email to job seeker, always. Silence after rejection is the most common candidate-experience complaint across every ATS study — never let a rejected application go unnotified. |
| `Hired` | Email to job seeker; prompt to the employer to close the job posting. |
| `Withdrawn` | Notify the employer the candidate pulled out. |

### Implementation shape: outbox, not synchronous send

Publish a MediatR `INotification` (`ApplicationSubmittedNotification`,
`ApplicationStatusChangedNotification`, `JobPublishedNotification`) at the
end of each command handler, **after** `SaveChangesAsync` succeeds. The
notification handler's only job is to compose subject/body and insert a
`NotificationLog` row with `Status = Pending` — it does not send email
directly. A separate `NotificationDispatchWorker` polls for pending rows
every 30 seconds and sends them, retrying up to 3 times before marking
`Failed`. This decouples the fast transactional write from slow, unreliable
email I/O, and gives you a durable, inspectable outbox instead of a fire-
and-forget `SmtpClient.Send()` buried in a command handler.

**Copy voice** for these emails: plain, active voice, sentence case, no
"please," no "successfully," no apologetic hedging on rejection — state the
outcome and move on. ("Update on your application" / names the job and
company / no "unfortunately" as a crutch.)

## 5. Matching & discovery — giving job seekers a reason to return

Search-and-browse alone has weak retention; nobody re-visits a search box
daily. Two additions close that gap:

- **Saved searches + job alerts.** `SavedSearch { JobSeekerProfileId,
  CriteriaJson, Frequency (Daily/Weekly) }`. A worker runs on the search's
  cadence, matches only jobs `PostedAt` after the search's `LastRunAt`
  (never re-alert on the same job twice), and emails matches. This is
  consistently the biggest driver of repeat visits on established boards —
  it turns the board from something a job seeker has to remember to check
  into something that reaches them.
- **A simple fit score**, not full ML matching at launch: a weighted match
  on category, location/remote, employment type, and years-of-experience
  vs. a parsed "required experience" figure. Surface as "Strong match" /
  "Good match" badges on `/jobs`. This is intentionally simple so it can be
  swapped for embeddings-based resume-to-description similarity later
  without changing the API contract or UI.

## 6. Monetization — build the seam even if you don't charge at launch

Retrofitting payment gates onto a "just build it free" posting flow is
expensive later; the process should support it from day one even if
pricing isn't turned on immediately. 2026 job-board revenue research is
consistent: successful boards **layer** models rather than picking one, and
sequence them as the board matures:

1. **Per-post fee** ($50–$300 depending on niche) — simplest to implement,
   gate the `Publish` command behind "has an active credit or subscription
   slot," charged via Stripe Checkout.
2. **Featured/pinned upsell** ($25–$100 for a 7–30 day boost) — pure
   margin on inventory you already have. Add `JobPost.IsFeatured` +
   `FeaturedUntil`.
3. **Employer subscription** ($99–$999/month for N active slots) —
   introduce once repeat employers exist, not on day one; per-post pricing
   underperforms for one-off employers who resist paying without
   controlling application volume, so subscriptions come after you have a
   base of *repeat* posters, not before.

## 7. Solving cold start

You cannot grow both sides of a marketplace at once — pick the harder side
(usually supply/employers, since job seekers show up for real openings but
employers won't pay to post into an empty audience) and seed it by hand.
Concrete tactics, cheapest and most durable first:

- **Launch narrow, not generic.** A board with 30 real, relevant listings
  in one niche feels complete to that audience; a board with 30 listings
  spread across every industry feels empty to everyone. Pick a specific
  vertical to seed first.
- **Manual concierge seeding.** For the first 20–50 listings, an admin
  manually gathers and posts real open roles in that niche. Ugly and
  unscalable is fine — the goal is proof that the loop works, not scale.
- **"Founding employer" incentive.** Free featured posts for the first N
  employers in exchange for being early — the same playbook Airbnb and
  Uber used to break the initial deadlock.
- **Backfill/aggregation as a bridge, never a foundation.** A feed of
  real external openings (with attribution) avoids an empty board on day
  one, but cap it — boards that let backfill exceed roughly 30–40% of
  total listings lose employer trust in the platform's curation, because
  featured upsells stop meaning anything when most listings are identical
  to every other board running the same feed. Treat it strictly as
  temporary, and shrink its share as direct postings grow.

## 8. New entities this document requires

Full field-level specs are in the accompanying Copilot task prompt
(`TASK-031`), summarized here:

| Entity | Purpose |
|---|---|
| `EmployerVerification` | Tracks trust tier per employer |
| `JobPostFlag` | Records both automated fraud flags and user reports, with resolution audit trail |
| `NotificationLog` | Outbox for all outbound notifications — durable, inspectable, retryable |
| `SavedSearch` | Job-seeker search criteria + alert cadence for the alert worker |

## 9. Background workers this document requires

| Worker | Cadence | Responsibility |
|---|---|---|
| `NotificationDispatchWorker` | Every 30s | Sends pending `NotificationLog` rows, retries up to 3x |
| `JobExpiryWorker` | Daily | Transitions `Published` jobs past `ExpiresAt` to `Expired` |
| `StaleApplicationDigestWorker` | Daily | Groups 14+ day stale `UnderReview` applications by employer, sends one digest each |
| `SavedSearchAlertWorker` | Daily (respects each search's own Daily/Weekly cadence) | Matches new jobs against saved searches, emails alerts |

## 10. Metrics worth tracking once this is live

These aren't build tasks, but they're what tells you whether the process
above is actually working, and are worth a lightweight admin dashboard once
Phase 5/6 of `docs/TASKS.md` stabilizes:

- **Marketplace liquidity**: % of published jobs that receive at least one
  application within 7 days; % of job seekers who apply within their first
  session.
- **Time-in-stage**: median days an application spends in `UnderReview`
  before moving — this is exactly what the stale-application digest is
  designed to shrink.
- **Employer activation**: % of registered employers who publish a job
  within 7 days of signing up.
- **Trust signal health**: ratio of `JobPostFlag` rows resolved as
  `Dismissed` vs. `Resolved` — a high dismiss rate means the heuristics in
  §3 are over-flagging legitimate postings and need tuning.
- **Alert engagement**: % of `SavedSearchAlertNotification` emails that
  lead to an application within 48 hours — the real test of whether the
  matching in §5 is worth the complexity.
