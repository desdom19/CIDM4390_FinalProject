# 01: Tracer bullet: Goal Alert on Campaign Details

**What to build:** Every Campaign Details page shows the Campaign's Goal Alert, worked out from its existing ROI Goal and its ROI: "Below goal by N points" (red), "Above goal by N points" (green), "On target" (green), "No goal set" (grey) or "Zero spend" (grey). It sits directly below the details line and above the "No Daily Results yet" note and the tiles. Marketers and Admins both see it. Nothing can set a Goal yet, so the automated tests put Goals straight into `campaign_analytics_test`, and in the real app every Campaign shows "No goal set" until ticket 03.

The rules live in one pure Goal Alert module, which takes the ROI Goal and the ROI (null when total spend is 0) and returns the alert's kind and text. The checks run in this order: no Goal → No goal set; ROI null → Zero spend; otherwise compare. Both values are turned into percentages rounded to one decimal, half away from zero, and gap = rounded ROI − rounded Goal (0 → On target, more than 0 → Above, less than 0 → Below). `CampaignDetails`, as `CampaignService.GetCampaignDetailsAsync` returns it, carries the alert, worked out from the same snapshot of the data as the heading and the tiles.

See the spec's Goal Alert module, Campaign Details view, Schema, and Goal Alert test table.

**Blocked by:** None (can start immediately)

**Status:** done

- [x] Before any code: the developer runs a read-only check of `campaign_analytics.campaigns.roi_goal`'s type and of `campaign_app_user`'s grants, and the results are recorded in this ticket's Comments.
- [x] If `roi_goal` has fewer than 3 decimal places, stop and ask the developer to approve `ALTER TABLE campaigns MODIFY roi_goal DECIMAL(7,3) NULL` on both `campaign_analytics` and `campaign_analytics_test`. Nothing is changed without that approval. If it already has 3 or more decimal places, nothing changes. If it can't hold 10.000, record the largest value it can hold for ticket 03's upper limit.
- [x] A new `GoalAlerts` report feature writes `verification-report-tests.md` under `.scratch/goal-alerts/`. After adding it, the full suite runs and every earlier feature's report is still written.
- [x] Test (no database): every row of the spec's Goal Alert table gives its expected kind and text, including the 50/90 → "Above goal by 40.0 points" and 50/30 → "Below goal by 20.0 points" examples, the midpoint rows (0.5005 → Above by 0.1; 0.4995 → On target; 0.4994 → Below by 0.1), negative Goals, a Goal of 0, commas past 999 ("by 1,299.5 points"), and both "No goal set" rows (including with ROI null).
- [x] Test (no database): for every row, the rounded ROI and Goal used by the alert agree with what `KpiFormatter` shows for that ROI and Goal, so the gap always equals the difference between the two numbers on screen.
- [x] Test (test database): after importing the clean sample CSV, Brand Keywords Search given `roi_goal` 1.500 gives "Above goal by 46.8 points", and a Campaign left with NULL `roi_goal` gives "No goal set".
- [x] Test (test database): a Campaign with a Goal and no Daily Results gives "Zero spend". A Campaign with a Goal whose Daily Results all have spend 0 also gives "Zero spend".
- [x] Test (test database): a Campaign with no Goal and no Daily Results gives "No goal set".
- [x] The Campaign Details page shows the Goal Alert as a Bootstrap alert, red (danger) for Below goal, green (success) for Above goal and On target, and grey (secondary) for No goal set and Zero spend, below the details line and above the "No Daily Results yet" note and the tiles. The view only displays text from the Goal Alert module, `KpiFormatter` and `ChannelDisplay`.
- [x] No change to `campaign_analytics` (beyond the ALTER above, if approved).
- [x] Quick check (developer): in the running app, a Campaign Details page shows "No goal set" in grey, as a Marketer and as an Admin.

## Comments

### 2026-11-30: read-only column and grant check (run by the developer as root)

The query only read `information_schema`; it changed nothing.

**`campaigns.roi_goal`:**

| Database | Type | Precision | Decimal places | Nullable |
|---|---|---|---|---|
| `campaign_analytics` | `decimal(6,2)` | 6 | 2 | YES |
| `campaign_analytics_test` | `decimal(6,2)` | 6 | 2 | YES |

- It has **2 decimal places, fewer than 3**, so a one-decimal percentage can't be stored exactly: 75.3% (0.753) would be stored as 0.75. Under the ticket's rule, work stops until the developer approves `ALTER TABLE campaigns MODIFY roi_goal DECIMAL(7,3) NULL` on both databases.
- `decimal(6,2)` can hold up to 9999.99, so 10.00 already fits. After the ALTER, `DECIMAL(7,3)` holds up to 9999.999, so 10.000 fits and ticket 03's upper limit of 1,000% stays.

**`'campaign_app_user'@'localhost'` grants:**

- `campaign_analytics`: ALTER, ALTER ROUTINE, CREATE, CREATE ROUTINE, CREATE TEMPORARY TABLES, CREATE VIEW, DELETE, DROP, EVENT, EXECUTE, INDEX, INSERT, LOCK TABLES, REFERENCES, SELECT, SHOW VIEW, TRIGGER, UPDATE (granted on the whole database)
- `campaign_analytics_test`: DELETE, INSERT, SELECT, UPDATE (granted on the whole database)
- Global: USAGE only
- **For ticket 03:** the app user can already UPDATE `campaign_analytics.campaigns`, so the spec's conditional `UPDATE (roi_goal)` grant isn't needed.
- The app user has no ALTER on `campaign_analytics_test`, so the ALTER (if approved) has to be run as root on both databases, not through the app.

### 2026-11-30: `roi_goal` widened to DECIMAL(7,3) (approved and run by the developer as root)

The developer approved the ALTER and ran `.scratch/goal-alerts/alter-roi-goal-decimal-7-3.sql` as root.

| Database | Before | Goals set before | Safety check | After | Goals set after |
|---|---|---|---|---|---|
| `campaign_analytics` | `decimal(6,2)`, 2 decimal places, nullable | 0 | OK: no Goals set, safe to widen | `decimal(7,3)`, 3 decimal places, nullable | 0 |
| `campaign_analytics_test` | `decimal(6,2)`, 2 decimal places, nullable | 0 | (same check) | `decimal(7,3)`, 3 decimal places, nullable | 0 |

- 0.753 (75.3%) is now stored exactly. The column holds up to 9999.999, so 10.000 fits and ticket 03 keeps its 1,000% upper limit.
- Only the column type changed. No row was changed, and every `roi_goal` is still NULL.
