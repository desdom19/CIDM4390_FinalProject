# 04: Final manual check

**What to build:** The Set ROI Goal page and the Goal Alerts are checked by hand in the running app against the real `campaign_analytics`. With the developer's approval, and with the developer logged in as the Admin in their browser, the agent sets six Goals through the Set ROI Goal form, so that four of the five Goal Alerts can be seen in the real data. The developer then compares each of the 8 Campaigns' Goal Alerts with its SQL query, and checks the button, access, the form and an invalid entry. One example of each Goal Alert seen, and the access and form checks, get a screenshot in `.scratch/goal-alerts/images/`, and the results are written up in a manual verification report, as in earlier PBIs.

The agent's parts are preparing the queries file and the report template, setting the six Goals once approved, and filling in the report from what the developer gives. **The agent never writes `goal-alerts-notes.md`.**

**Blocked by:** 01 (Tracer bullet: Goal Alert on Campaign Details), 02 ("Set ROI goal" button and the Set ROI Goal page), 03 (Saving the Goal)

**Status:** done

- [x] The agent prepares `manual-goal-alert-queries.sql`: a read-only row count, then for each Campaign its `roi_goal`, its ROI × 100 rounded to one decimal, and the Goal Alert expected. These are deliberately separate per-Campaign queries, not the app's own query.
- [x] The agent prepares a `verification-report-manual.md` template with an expected-against-actual Goal Alert table per Campaign, and a commented-out cleanup SQL that resets every `roi_goal` to NULL.
- [x] The developer runs the row count. If the clean sample CSV isn't what's loaded (240 Daily Results, 8 Campaigns), re-importing it needs the developer's separate, explicit approval. _(240 and 8: nothing was re-imported.)_
- [x] With the developer's explicit approval, the agent sets these Goals through the Set ROI Goal form, and nowhere else: Brand Keywords Search 150.0, Retargeting Display 100.0, Back to School Social 100.0, Influencer Promo Social 0.0, Awareness Banner Display −10.0, Competitor Keywords Search 75.3. Cart Reminder Email and Fall Newsletter Email are left with no Goal. _(The agent had no browser access in this session, so the developer set the six Goals through the form, logged in as the Admin, on 2026-12-01.)_
- [x] After each save, Campaign Details shows "ROI goal saved." and the new Goal.
- [x] For each of the 8 Campaigns, its Goal Alert text and colour match its query: Brand Keywords Search "Above goal by 46.8 points", Retargeting Display "Above goal by 52.9 points", Back to School Social "Below goal by 27.7 points", Influencer Promo Social "Below goal by 21.3 points", Awareness Banner Display "Below goal by 23.1 points", Competitor Keywords Search "On target", Cart Reminder Email and Fall Newsletter Email "No goal set".
- [x] The query confirms each saved `roi_goal` is the ratio (e.g. 1.500, −0.100, 0.753).
- [x] As the Admin, the "Set ROI goal" button shows to the right of the details line, and the form shows the Campaign's name, details and current ROI.
- [x] As the Marketer, there's no button, the Goal Alerts still show, and typing `/Campaigns/SetRoiGoal/{id}` shows Access Denied.
- [x] Logged out, the Set ROI Goal address goes to the login page. `/Campaigns/SetRoiGoal/999` as the Admin shows "Campaign not found."
- [x] As the Admin, entering `abc` shows "Enter an ROI goal as a number.", and the query confirms that Campaign's `roi_goal` didn't change.
- [x] The report records that Zero spend isn't in the real data and is covered by the automated tests only.
- [x] `images/` has one screenshot of each Goal Alert seen in the real data (Above goal, Below goal, On target, No goal set), not one per Campaign; the other Campaigns' alerts are checked against their queries and recorded in the report without a screenshot. It also has screenshots of the Set ROI Goal form, the Marketer's Campaign Details with no button, the Marketer's Access Denied page and the logged-out login page. The `abc` entry, `/Campaigns/SetRoiGoal/999` and "ROI goal saved." are checked by hand and recorded in the report without a screenshot.
- [x] `verification-report-manual.md` records each check and its result.
- [x] The developer adds the Set ROI Goal row to `role-page-access-table.md` (logged out ❌, Marketer ❌, Admin ✅). _(Added by the agent at the developer's request.)_
- [x] The Goals stay in `campaign_analytics` afterwards.
- [x] After the manual check, the developer writes and commits `goal-alerts-notes.md`, showing how Goals are saved and alerts are worked out, key takeaways, and how the alerts were checked.

## Comments
