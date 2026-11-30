# 01: Tracer bullet: nav link and Campaign List

**What to build:** A logged-in User clicks the new "Campaigns" link in the nav bar and sees the Campaign List. It lists every Campaign by name, A→Z, with its start and end dates under the name (e.g. "Sep 1, 2026 – Sep 30, 2026") and a "View details" button next to the name that links to that Campaign's own details address (`/Campaigns/Details/{id}`). The Campaign Details page itself comes in 02. A logged-out visitor opening the list is sent to the login page and returned to it after logging in. This ticket also sets up this feature's verification report, which 02 and 03 add to.

**Blocked by:** None (can start immediately)

**Status:** done

Build test-first: write each test below, see it fail, then make it pass.

- [x] A "Campaigns" nav link sits between Dashboard and Import CSV and is visible to everyone, logged in or not.
- [x] The Campaigns controller needs a logged-in User and no particular Role, and is sent with `no-store`, like the Dashboard.
- [x] `CampaignService` has a list method returning either the Campaigns (ID, name, start date, end date), sorted by name using MySQL's case-insensitive collation, or a failure. Its connection string comes from configuration through dependency injection, as `DashboardService`'s does.
- [x] The Campaign List page's heading and tab title are "Campaigns". Each Campaign shows its name as plain text, its date range under the name, and a "View details" button to the right of the name.
- [x] `KpiFormatter` gains a date-range format: "MMM d, yyyy" in the invariant culture, joined by " – " (an en dash with a space on each side). A one-day Campaign still shows both dates.
- [x] Test (formatter, no database): 2026-09-01 and 2026-09-30 give "Sep 1, 2026 – Sep 30, 2026". 2026-12-31 and 2027-01-01 give "Dec 31, 2026 – Jan 1, 2027". 2026-09-01 and 2026-09-01 give "Sep 1, 2026 – Sep 1, 2026".
- [x] Test (test database): after importing the clean sample CSV into emptied `results` and `campaigns` tables, the list holds the 8 Campaigns A→Z (Awareness Banner Display, Back to School Social, Brand Keywords Search, Cart Reminder Email, Competitor Keywords Search, Fall Newsletter Email, Influencer Promo Social, Retargeting Display), each dated 2026-09-01 to 2026-09-30, each with "Sep 1, 2026 – Sep 30, 2026".
- [x] Test (test database): Campaigns inserted out of order, with mixed letter case (e.g. `beta`, `Alpha`, `charlie`), come back as Alpha, beta, charlie.
- [x] Test (controller attributes): every Campaigns action needs a logged-in User, and no Role and no policy.
- [x] A new `CampaignDetails` report feature writes `verification-report-tests.md` under `.scratch/campaign-details/`. The tests stay in the single "Test database" collection.
- [x] The full test suite passes, and every earlier feature's verification report is rewritten with a new run time.
- [x] Manual check (developer): the Campaigns link opens the list, the 8 Campaigns show A→Z with their dates, and opening `/Campaigns` while logged out goes to the login page and returns to the list after logging in. _(Logging in goes to the Dashboard instead: the developer recorded this as a decision; see the spec's "Login still goes to the Dashboard".)_
- [x] No installs, no schema change, and no change to `campaign_analytics`.
