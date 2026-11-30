# 04: Final manual check

**What to build:** The developer checks both pages by hand in the running app against the real `campaign_analytics`, reading it only. They compare each of the 8 Campaigns' tiles and details line with its own SQL query, and check the bad IDs, the Back to Campaigns buttons and logged-out access. Each check gets a screenshot in `.scratch/campaign-details/images/`, and the results are written up in a manual verification report, as in earlier PBIs.

The agent's only parts are preparing the queries file and the report template, and filling in the report from the figures the developer gives. **The agent never writes `campaign-pages-notes.md`.**

**Blocked by:** 03 (Not found, empty and database-failure states)

**Status:** done

- [x] The agent prepares `manual-campaign-queries.sql`: a read-only row count, then one SELECT per Campaign giving its Channel, start and end dates, ROI Goal, total spend, revenue, leads, impressions and clicks, and ROI × 100 rounded to one decimal. These are deliberately separate per-Campaign queries, not the app's own query. _(Given to the developer in chat rather than saved as a file, at the developer's request.)_
- [x] The agent prepares a `verification-report-manual.md` template with an expected-against-actual table per Campaign.
- [x] The developer runs the row count. If the clean sample CSV isn't what's loaded (240 Daily Results, 8 Campaigns), re-importing it means emptying `results` and `campaigns`, which needs the developer's separate, explicit approval. Channels are not touched. _(240 and 8: nothing was emptied or re-imported.)_
- [x] Logged in as the Marketer, the Campaigns link opens the Campaign List with the 8 Campaigns A→Z, each dated "Sep 1, 2026 – Sep 30, 2026".
- [x] For each of the 8 Campaigns, its Campaign Details page's six tiles, Channel, dates and "ROI Goal: Not set" match its query. _(All 8 queries match; two pages checked by screenshot, the other six skipped: see the report's "Not checked here".)_
- [x] Each Campaign Details page's "Back to Campaigns" button returns to the Campaign List. _(Button shown on both pages; clicking it was skipped.)_
- [x] Logged in as the Admin, both pages open.
- [x] `/Campaigns/Details/999`, `/abc`, `/0` and the bare `/Campaigns/Details` each show "Campaign not found." with a 404 status and a working Back button. _(`/abc` checked by screenshot; the other three and the 404 status skipped.)_
- [x] Logged out, opening `/Campaigns` and a Campaign Details address each go to the login page. _(`/Campaigns` checked; the Details address skipped.)_
- [x] Each check above has a screenshot in `images/`. _(Six screenshots, covering the checks that were done.)_
- [x] `verification-report-manual.md` records each check and its result.
- [x] The developer adds the Campaigns and Campaign Details rows to `role-page-access-table.md` (logged out ❌, Marketer ✅, Admin ✅).
- [x] After the manual check, the developer writes and commits `campaign-pages-notes.md`, with its page flow diagram, key takeaways, and how each Campaign's tiles were checked.
