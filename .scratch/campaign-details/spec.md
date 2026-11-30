# PBI 9: Campaign List and Campaign Details Pages

Status: ready-for-agent
Branch: 18-pbi-9-feature-campaigns-page-and-campaign-details-page
Issue: #18

## Problem Statement

The Dashboard only shows totals over every Campaign together, and the ROI by Channel chart only breaks them down by Channel. A User who wants to know how one Campaign is doing, such as how much Brand Keywords Search spent, what it earned, and whether its ROI is any good, has no page for it. They would have to write SQL against the results table by hand, which needs database access and makes mistakes easy. Nothing in the app lists the Campaigns either, so a User can't even see which Campaigns exist or when they ran.

## Solution

A new "Campaigns" link in the nav bar opens the **Campaign List**. It lists every Campaign by name, A→Z, with its start and end dates under the name (e.g. "Sep 1, 2026 – Sep 30, 2026") and a "View details" button next to it.

Each button opens that Campaign's **Campaign Details** page:
- a "Back to Campaigns" button that returns to the Campaign List
- the Campaign's name as the page heading
- a details line with its Channel, its dates, and its ROI Goal. The ROI Goal shows "Not set" when it is NULL.
- six tiles, Spend, Revenue, Leads, Impressions, Clicks and ROI, totalled over all of that Campaign's Daily Results. ROI shows "N/A (spend is 0)" when the Campaign's spend is 0.

A details address with a bad ID (one that doesn't exist, isn't a number, is zero or negative, or is missing) shows "Campaign not found." with the Back to Campaigns button. Both pages are open to Marketers and Admins. A logged-out visitor is sent to the login page; after logging in they land on the Dashboard (see the decision below). A database failure shows an error message on either page, never an empty list, zero tiles, or "Campaign not found."

## User Stories

### Navigation and access

1. As a User, I want a "Campaigns" link in the nav bar, so that I can reach the Campaign List from any page.
2. As a User, I want the Campaigns link placed between Dashboard and Import CSV, so that the pages for viewing campaign performance sit together.
3. As a visitor, I want the Campaigns link visible whether or not I am logged in, so that the nav bar looks the same as it does for the Dashboard link.
4. As a Marketer, I want to open the Campaign List and every Campaign Details page, so that I can evaluate each Campaign's performance.
5. As an Admin, I want to open the Campaign List and every Campaign Details page, so that I can check the Campaigns I imported.
6. As a logged-out visitor, I want opening the Campaign List to take me to the login page, so that campaign data is only shown to Users.
7. As a logged-out visitor, I want opening a Campaign Details address to take me to the login page, so that typing or bookmarking the address is no way around logging in.
8. ~~As a logged-out visitor, I want to land back on the page I asked for after logging in, so that I don't have to find it again.~~ Not built: see "Login still goes to the Dashboard" under Implementation Decisions.
9. As a User who logs out, I want pressing the browser's Back button not to show a saved copy of either page, so that the next person at the computer can't see campaign data.
10. As the developer, I want both pages to need a logged-in User and no particular Role, so that a Marketer can never be locked out of them by accident.

### Campaign List

11. As a User, I want the page titled "Campaigns", so that I know where I am.
12. As a User, I want every Campaign listed, so that I can see every Campaign that exists.
13. As a User, I want the Campaigns sorted by name, A→Z, so that I can find one quickly when they all share the same dates.
14. As a User, I want each Campaign's start and end dates shown under its name, so that I know when it ran.
15. As a User, I want dates shown as "Sep 1, 2026 – Sep 30, 2026", so that they are easy to read.
16. As a User, I want dates formatted the same on every machine, whatever the server's regional settings, so that the page always reads the same.
17. As a User, I want a "View details" button next to each Campaign's name, so that I can open that Campaign's Details page in one click.
18. As a User, I want each button to lead to that Campaign's own address, so that I can bookmark or share one Campaign's Details page.
19. As a User, I want the list to show only names, dates and buttons, with no figures, so that it stays a simple way into the Campaign Details pages.
20. As a Marketer, I want to see "No Campaigns yet." when there are no Campaigns, so that an empty list doesn't look broken.
21. As an Admin, I want "No Campaigns yet." followed by an "Import a CSV" link when there are no Campaigns, so that I know how to add them.
22. As a Marketer, I want no "Import a CSV" link in the empty message, so that I'm not sent to a page I can't open.
23. As a User, I want an error message instead of the list when the database can't be reached, so that a failure never looks like "No Campaigns yet."

### Campaign Details

24. As a User, I want the Campaign's name as the page heading and in the browser tab, so that I know which Campaign I'm looking at.
25. As a User, I want a "Back to Campaigns" button at the top of the page, so that I can return to the list in one click.
26. As a User, I want "Back to Campaigns" to go to the Campaign List even when I opened the page from a bookmark, so that it always works.
27. As a User, I want the Campaign's Channel shown, capitalised as on the ROI by Channel chart (e.g. "Search"), so that I know where it ran.
28. As a User, I want the Campaign's start and end dates shown in the same format as the list, so that the two pages agree.
29. As a User, I want the Campaign's ROI Goal shown, so that I can compare it with the ROI it reached.
30. As a User, I want the ROI Goal shown as "Not set" when the Campaign has none, so that a missing Goal isn't mistaken for 0%.
31. As a User, I want a set ROI Goal shown as a percentage to one decimal, read the same way as ROI (0.25 shows as 25.0%), so that the Goal and the ROI tile can be compared directly.
32. As a User, I want six tiles, Spend, Revenue, Leads, Impressions, Clicks and ROI, in that order, so that the Campaign's performance reads like the Dashboard's.
33. As a User, I want the tiles laid out like the Dashboard's, with three per row on a desktop, two on a tablet and one on a phone, so that the two pages look alike.
34. As a User, I want each tile to total all of the Campaign's Daily Results, with no date filter, so that I see the Campaign's whole performance.
35. As a User, I want Spend and Revenue shown as dollars with commas and two decimals (e.g. $8,509.33), so that money reads naturally.
36. As a User, I want Leads, Impressions and Clicks shown as whole numbers with commas (e.g. 143,179), so that large counts are easy to read.
37. As a User, I want ROI calculated as (the Campaign's total revenue − its total spend) ÷ its total spend, so that it matches the glossary and the Dashboard.
38. As a User, I want ROI shown as a percentage to one decimal, with a minus sign when negative (e.g. -33.1%), so that I can see at once when a Campaign loses money.
39. As a User, I want ROI shown as "N/A (spend is 0)" when the Campaign's total spend is 0, so that I'm never shown a meaningless division by zero.
40. As a User, I want the Revenue tile to still show its real total when spend is 0, so that the revenue isn't hidden.
41. As a User, I want a Campaign with no Daily Results to show $0.00 / 0 tiles, ROI "N/A (spend is 0)" and the note "No Daily Results yet for this Campaign.", so that empty tiles are explained.
42. As a User, I want the tiles, the details line and the heading read from the same snapshot of the data, so that they can't disagree while an import is running.
43. As a User, I want an error message instead of the tiles when the database can't be reached, so that I'm never shown false zeros or a false "Campaign not found."

### Campaign not found

44. As a User, I want "Campaign not found." when the ID in the address belongs to no Campaign, so that I know the link is wrong.
45. As a User, I want the same message when the ID isn't a number (e.g. `abc`), so that a mistyped address isn't an error page.
46. As a User, I want the same message when the ID is zero or negative, so that every impossible ID is handled the same way.
47. As a User, I want the same message when the ID is missing, so that the bare details address isn't an error page.
48. As a User, I want a "Back to Campaigns" button under the message, so that I can recover in one click.
49. As a User, I want the message not to repeat the ID from the address, so that junk typed into the address isn't shown back to me.
50. As the developer, I want the not-found page sent with a 404 status, so that a bad link shows up as "not found" in the browser's developer tools and logs.

### Developer and verification

51. As the developer, I want the reading of Campaigns and their totals in one service that the tests go through, so that the behaviour is tested in one place.
52. As the developer, I want automated tests against the test database for a set ROI Goal, a NULL ROI Goal, 0 spend, no Daily Results, a bad ID and the A→Z order, so that the cases the real data can't show are still checked.
53. As the developer, I want an automated test that each of the clean sample CSV's 8 Campaigns gets the right tiles, so that every Campaign's figures are checked against the file.
54. As the developer, I want an automated test that a Campaign's tiles count only its own Daily Results, so that one Campaign's figures can never leak into another's.
55. As the developer, I want an automated test of a database failure that touches no database, so that it can never harm real data.
56. As the developer, I want the date-range and ROI Goal formats tested without a database, so that every format case is checked quickly.
57. As the developer, I want automated tests that both pages need a logged-in User and no Role, so that the access rule can't be changed by accident.
58. As the developer, I want the test results written to a verification report in this feature's folder, so that I have evidence as in earlier PBIs.
59. As the developer, I want a SQL file with one query per Campaign, so that I can check each of the 8 Campaigns' tiles against the real database by hand.
60. As the developer, I want each Campaign's expected and actual tiles recorded in a manual verification report, so that the acceptance criteria are backed by evidence.
61. As the developer, I want the manual check to only read the real database, so that no Campaign or Daily Result is changed to test the pages.
62. As the developer, I want two rows for the new pages added to the Role page access table, so that the table still covers every protected page.

## Implementation Decisions

- **Domain language:** the glossary now defines **Dashboard**, **Campaign List** and **Campaign Details** in a new Pages section. "Individualized dashboard" and "campaign dashboard" are listed under _Avoid_, so "Dashboard" keeps meaning only the page that totals every Campaign. UI text uses "Campaigns" for the nav link and the list's heading. Code, tickets and reports use Campaign List and Campaign Details.
- **The PBI's acceptance criteria 3 and 4 swap ROI and ROI Goal.** As the developer decided, the task details are correct: ROI is a tile, and the ROI Goal is in the details line with the Channel and dates.
- **Login still goes to the Dashboard:** decided by the developer after the manual check. `AccountController` ignores the ReturnUrl and always sends a User to the Dashboard after logging in, as since PBI 7. Returning a User to the page they asked for (user story 8) was left for later.
- **No ADR:** every decision here follows existing patterns and is cheap to change later.
- **Modules:**
  - **`CampaignService`** (new): a deep module and the main test seam. Its connection string comes from configuration (User Secrets) through dependency injection, the same way as `DashboardService`. It catches a `MySqlException`, logs it and returns a failed result instead of throwing. It has two public methods:
    - **`GetCampaignListAsync()`** returns either the Campaigns (ID, name, start date, end date), sorted by name using MySQL's case-insensitive collation, or a failure. An empty list is a success, not a failure.
    - **`GetCampaignDetailsAsync(int? id)`** returns exactly one of **Found**, **NotFound** or **Failed**. A `null`, zero or negative ID returns NotFound without querying the database. Otherwise it reads the Campaign (name, Channel name, start date, end date, ROI Goal) and its totals over its Daily Results (spend, revenue, leads, impressions, clicks, and whether it has any Daily Results) in one read-only REPEATABLE READ transaction on one connection, like `DashboardService`. An ID that matches no Campaign returns NotFound. The totals SQL wraps each sum in COALESCE so that a Campaign with no Daily Results gives zeros, and casts the count sums to 64-bit integers as `DashboardService` does.
  - **Details figures:** the Campaign's totals reuse the existing `KpiTotals` shape, including its ROI rule. ROI is a `decimal?` calculated in C# from total revenue and total spend, and it is `null` when total spend is exactly 0. ROI is never stored and never averaged over days.
  - **`KpiFormatter`** (extended): it keeps `Money`, `Count` and `Roi` unchanged and gains:
    - **a date range:** both dates in the pattern "MMM d, yyyy" with the invariant culture, joined by " – " (an en dash with a space on each side), e.g. "Sep 1, 2026 – Sep 30, 2026". A one-day Campaign still shows both dates.
    - **an ROI Goal:** `null` gives "Not set". Any other value uses the same percentage rule as ROI, so 0.25 gives "25.0%" and -0.1 gives "-10.0%".
  - **Channel display name:** the Channel is shown with its first letter in upper case, the same rule the ROI by Channel chart uses (`search` → "Search"). The rule is shared, not copied.
  - **`CampaignsController`** (new): it has `[Authorize]` with no Role, and is sent with `no-store`, like the Dashboard. It is thin:
    - **`Index` (GET, `/Campaigns`)** calls `GetCampaignListAsync` and shows the Campaign List.
    - **`Details` (GET, `/Campaigns/Details/{id}`)** takes the ID as an `int?`, so a missing or non-numeric ID binds as `null`, and passes it to `GetCampaignDetailsAsync`. Found shows the Campaign Details view. NotFound shows the not-found view with a 404 status. Failed shows the error message.
  - **Campaign List view:**
    - The heading is "Campaigns".
    - Each Campaign has its name, the date range under it, and a "View details" button to the right of the name linking to that Campaign's details address. The name itself is plain text.
    - With no Campaigns it shows "No Campaigns yet." An Admin also sees an "Import a CSV" link, decided by the logged-in User's Role in the view.
    - A failure shows a danger alert: "The Campaigns couldn't load because of a database error. Try again later."
  - **Campaign Details view:**
    - It starts with a "Back to Campaigns" button, a plain link to `/Campaigns`.
    - The `<h1>` and the browser tab title are the Campaign's name.
    - A details line follows: Channel · date range · "ROI Goal: " followed by the formatted Goal.
    - Six Bootstrap cards follow in the Dashboard's responsive grid (3 / 2 / 1 per row) and neutral colours, in the order Spend, Revenue, Leads, Impressions, Clicks, ROI. Each card has its label in small text above its value in large text.
    - When the Campaign has no Daily Results, the note "No Daily Results yet for this Campaign." appears above the tiles.
    - The view only displays strings from `KpiFormatter` and the shared Channel display name.
  - **Not-found view:** a page titled "Campaign not found" showing "Campaign not found." and a "Back to Campaigns" button. It never shows the requested ID.
  - **Details failure:** a danger alert, "The Campaign couldn't load because of a database error. Try again later.", plus the Back to Campaigns button. There are no tiles and no not-found message.
  - **Layout:** add a "Campaigns" nav link between Dashboard and Import CSV, visible to everyone.
- **Schema:** no schema changes.
- **Installs:** none expected; xUnit and MySqlConnector are already installed. If one turns out to be needed, stop and ask the developer first.
- **Database changes:** none to `campaign_analytics`. The automated tests insert their own Campaigns (including set ROI Goals) and Daily Results into `campaign_analytics_test`, which the existing grant already allows. Any change to `campaign_analytics`, including setting an ROI Goal to see it by eye, needs the developer's separate, explicit approval at the time.

## Testing Decisions

- **What makes a good test:** test only external behaviour through the seams. Assert on the results and display strings that come out, not on SQL text, private helpers or markup. Expected figures come from this spec and the sample CSV, not from reading the code.
- **Seams:**
  1. **`CampaignService`**: integration tests against `campaign_analytics_test`. The returned figures are also passed through `KpiFormatter` to check the exact display strings.
  2. **`KpiFormatter`**: pure unit tests of the new date-range and ROI Goal formats, with no database.
  3. **Controller attributes**: the existing reflection-based controller access tests gain a check that every Campaigns action needs a logged-in User and no Role or policy.
  - There are no HTTP, view or controller-action tests, as in PBIs 7 and 8 (the `Mvc.Testing` package was chosen against). The nav link, the layout, the buttons, a non-numeric ID binding as `null`, the 404 status and the logged-out redirect are checked by hand. Because the ID rule (null, zero or negative means NotFound) lives in the service, it is still covered automatically.
- **Test-first:** each ticket is built test-first and adds its results to this feature's verification report.
- **Database tests**, in the existing "Test database" collection (it must stay a single collection). Each test empties `results` and `campaigns` first, leaving Channels alone:
  1. **Clean file, all 8 Campaigns:** import the clean sample CSV through `CsvImportService`. The list holds the 8 names A→Z, each dated 2026-09-01 to 2026-09-30. Each Campaign's details give the expected figures and strings from the table in Further Notes, with Goal "Not set".
  2. **Set ROI Goal:** a Campaign inserted with `roi_goal` 0.25. Expected Goal string: "25.0%".
  3. **Zero spend:** a Campaign whose Daily Results all have spend 0 and some revenue. Expected: ROI `null`, "N/A (spend is 0)", and the real revenue total.
  4. **No Daily Results:** a Campaign inserted with no results. Expected: Found, all totals 0, no Daily Results, ROI "N/A (spend is 0)".
  5. **Only its own Daily Results:** two Campaigns with different figures. Each Campaign's totals equal only its own rows.
  6. **Bad IDs:** `null`, 0, -1, and an ID one past the highest existing ID each give NotFound.
  7. **Empty list:** with no Campaigns, the list is a success with no entries.
  8. **Database failure:** the service built with a connection string to a port where nothing listens (e.g. port 1, 2-second timeout). Both methods return Failed. This test touches no database.
- **Formatter tests:**

  | Input | Expected text |
  |---|---|
  | dates 2026-09-01, 2026-09-30 | Sep 1, 2026 – Sep 30, 2026 |
  | dates 2026-12-31, 2027-01-01 | Dec 31, 2026 – Jan 1, 2027 |
  | dates 2026-09-01, 2026-09-01 | Sep 1, 2026 – Sep 1, 2026 |
  | ROI Goal `null` | Not set |
  | ROI Goal 0.25 | 25.0% |
  | ROI Goal -0.1 | -10.0% |
  | ROI Goal 0 | 0.0% |
- **Verification report:** a new `CampaignDetails` report feature writes `verification-report-tests.md` under `.scratch/campaign-details/`. After adding it, run the full suite and confirm every earlier feature's report still gets written.
- **Manual check against `campaign_analytics`:**
  - Only the developer touches the real database, and only to read it.
  - The agent prepares `manual-campaign-queries.sql`, with one SELECT per Campaign giving its Channel, dates, ROI Goal, the five totals and ROI rounded to one decimal. It also prepares a manual verification report template.
  - The developer:
    1. runs a read-only row count, to confirm the clean file is what's loaded
    2. opens the Campaign List and checks the names, dates and A→Z order
    3. opens each of the 8 Campaign Details pages and compares the six tiles and the details line with its query
    4. checks the four bad IDs (`999`, `abc`, `0`, missing), the Back to Campaigns buttons, and logged-out access to both pages
  - The figures are recorded in `verification-report-manual.md`, with screenshots in `images/`.
  - If the clean file isn't what's loaded, re-importing it means emptying `results` and `campaigns`. That is a database change and needs the developer's separate, explicit approval.
- **Prior art:**
  - `DashboardServiceTests` and `RoiByChannelTests`, with the `TestDatabase` fixture, its database-name guard, and the port-1 failure test
  - `KpiFormatterTests`
  - `ControllerAccessTests`
  - `VerificationReport` and its report features
  - The PBI 5 and 6 final manual checks

## Out of Scope

- Above/below-goal labels, Weak Campaign alerts and green/red performance colours.
- Setting or editing ROI Goals, or editing Campaigns in any way.
- Figures, Channels or sorting options on the Campaign List; searching or paging the list.
- Date filters, charts or daily breakdowns on Campaign Details.
- ROAS.
- Changing the Dashboard, including its Import CSV link that Marketers can also see.
- HTTP-level automated tests of redirects, status codes and views.
- Schema changes and installs.
- The `campaign-pages-notes.md` knowledge artifact, with its page flow diagram, key takeaways, and how each Campaign's tiles were checked: the developer writes it after the manual check. The agent never writes it.
- The PBI 9 entry in `agent-log.md` (the developer writes it).
- Commits, GitHub issues and pull requests (the developer handles all of these).

## Further Notes

- **Expected figures:** the clean sample CSV's per-Campaign totals, summed straight from the file. Every Campaign is dated 2026-09-01 to 2026-09-30 with 30 Daily Results and a NULL ROI Goal, and no Campaign has 0 spend. The 8 spends add up to the Dashboard's $45,256.13.

  | Campaign | Channel | Spend | Revenue | Leads | Impressions | Clicks | ROI |
  |---|---|---|---|---|---|---|---|
  | Awareness Banner Display | Display | $5,829.42 | $3,898.44 | 65 | 1,874,633 | 3,416 | -33.1% |
  | Back to School Social | Social | $6,769.47 | $11,664.35 | 234 | 753,383 | 7,410 | 72.3% |
  | Brand Keywords Search | Search | $8,509.33 | $25,259.79 | 565 | 143,179 | 7,958 | 196.8% |
  | Cart Reminder Email | Email | $1,158.94 | $4,006.47 | 132 | 46,525 | 2,051 | 245.7% |
  | Competitor Keywords Search | Search | $9,942.47 | $17,431.79 | 233 | 141,387 | 4,212 | 75.3% |
  | Fall Newsletter Email | Email | $1,716.25 | $3,327.36 | 110 | 86,001 | 2,519 | 93.9% |
  | Influencer Promo Social | Social | $6,980.82 | $5,490.88 | 107 | 507,112 | 4,135 | -21.3% |
  | Retargeting Display | Display | $4,349.43 | $10,999.23 | 184 | 1,442,963 | 6,181 | 152.9% |

  These were summed in floating point while writing the spec. The automated test recomputes them in `decimal` and is the authority if a rounded ROI differs.
- **Tickets** in `issues/`, built and verified one at a time with the developer's approval. Each ticket is built test-first with its own automated tests, so there is no separate tests ticket.
  1. Tracer bullet: the nav link and the Campaign List (names, dates, View details, A→Z), the logged-out redirect, and setting up the verification report.
  2. Campaign Details for a found Campaign: the six tiles, the details line, the Back button, "Not set" and "N/A (spend is 0)".
  3. The not-found, empty and database-failure states: the bad IDs (404 "Campaign not found."), no Daily Results, the empty list (Import link for Admins only), and a database failure on both pages.
  4. The developer's final manual check (`ready-for-human`): `manual-campaign-queries.sql`, the per-Campaign comparison in `verification-report-manual.md`, screenshots, and the two new rows in `role-page-access-table.md`.
- **Approvals:** the developer approves any install or database change before it happens. None are planned.
- **Committing:** the developer reviews and commits all the work, including this folder.
- **References:** the glossary's ROI, ROI Goal and Pages entries; ADR 0001 (cookie authentication over Identity); the PBI 5 (dashboard-kpi-tiles), PBI 6 (roi-by-channel-bar-chart) and PBI 8 (role-page-restrictions) specs.

## PBI Acceptance Criteria (from issue #18, with ROI and ROI Goal placed as the developer decided)

- The Campaigns page has a spot on the nav bar.
- The Campaigns link routes to a page that lists each individual Campaign's name, its start and end dates, and a unique Campaign Details link.
- The Campaign Details page has tiles for that Campaign displaying its spend, revenue, leads, impressions, clicks and ROI.
- The Campaign Details page displays that Campaign's Channel, dates and ROI Goal.
- When the ROI Goal is NULL, "Not set" is shown.
- When the Campaign has no spend, ROI shows "N/A (spend is 0)".
- Each Campaign Details page has a "Back to Campaigns" button that brings a User back to the Campaign List.
- `campaign-pages-notes.md` is committed and shows a page flow diagram, key takeaways, and how the tiles were checked for each Campaign.
- `.scratch/campaign-details` is committed to the repository.
