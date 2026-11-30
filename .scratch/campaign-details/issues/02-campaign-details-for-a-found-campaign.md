# 02: Campaign Details for a found Campaign

**What to build:** Clicking a Campaign's "View details" button on the Campaign List opens its Campaign Details page. The page starts with a "Back to Campaigns" button and has the Campaign's name as its heading and tab title. Under that is a details line with its Channel, date range and ROI Goal ("Not set" when it has none). Then come six tiles, Spend, Revenue, Leads, Impressions, Clicks and ROI, totalled over all of that Campaign's Daily Results. ROI shows "N/A (spend is 0)" when the Campaign's spend is 0. Everything on the page comes from one snapshot of the data.

**Blocked by:** 01 (Tracer bullet: nav link and Campaign List)

**Status:** done

Build test-first: write each test below, see it fail, then make it pass.

- [x] `CampaignService` has a details method taking an `int?` ID and returning exactly one of Found, NotFound or Failed. This ticket builds the Found path. Found reads the Campaign (name, Channel name, start date, end date, ROI Goal) and its totals over its Daily Results in one read-only REPEATABLE READ transaction on one connection.
- [x] The totals reuse the existing `KpiTotals` shape. ROI is calculated in C# from total revenue and total spend, and it is `null` when total spend is exactly 0. ROI is never averaged over days.
- [x] `KpiFormatter` gains an ROI Goal format: `null` gives "Not set". Any other value uses the ROI percentage rule.
- [x] The Channel is shown with its first letter in upper case, using the same rule as the ROI by Channel chart. The rule is shared, not copied.
- [x] The details view has, in order: a "Back to Campaigns" button (a plain link to `/Campaigns`); the name as the `<h1>` and the tab title; the details line "Channel · date range · ROI Goal: …"; and the six tiles in the Dashboard's 3 / 2 / 1-per-row grid with neutral colours, each with its label in small text above its value in large text. The view only displays strings from `KpiFormatter` and the shared Channel display name.
- [x] Test (formatter, no database): ROI Goal `null` gives "Not set", 0.25 gives "25.0%", -0.1 gives "-10.0%", and 0 gives "0.0%".
- [x] Test (test database): after importing the clean sample CSV, each of the 8 Campaigns' details give its Channel, dates and Goal "Not set". Its six tile strings must equal the table in the spec's Further Notes, with each expected value recomputed in `decimal` from the file. For example, Brand Keywords Search gives Search, $8,509.33, $25,259.79, 565, 143,179, 7,958 and 196.8%.
- [x] Test (test database): a Campaign inserted with `roi_goal` 0.25 gives the Goal "25.0%".
- [x] Test (test database): a Campaign whose Daily Results all have spend 0 and some revenue gives ROI `null`, "N/A (spend is 0)", and its real revenue total.
- [x] Test (test database): with two Campaigns of different figures, each Campaign's totals equal only its own Daily Results.
- [x] The full test suite passes, and the results are added to `verification-report-tests.md`.
- [x] Manual check (developer): clicking "View details" for Brand Keywords Search shows its page with the figures above, and "Back to Campaigns" returns to the list. _(Page and figures checked by screenshot; clicking Back to Campaigns was skipped.)_
- [x] No installs, no schema change, and no change to `campaign_analytics`.
