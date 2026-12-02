# Verification report: manual Set ROI Goal and Goal Alert check

- Date: 2026-12-01
- Database: `campaign_analytics` (the real database; only the six Goals below were changed, through the Set ROI Goal form, with the developer's approval)
- Checked by: the developer, in the running app and with the per-Campaign queries (`manual-goal-alert-queries.sql`)
- Goals set by: the developer, through the Set ROI Goal form, logged in as the Admin (the agent had no browser access in this session)
- Ticket: `.scratch/goal-alerts/issues/04-final-manual-check.md`

Filled in by the agent from the figures and screenshots the developer gave.

## Row counts

| Check | Expected (clean file only) | Actual | Result |
|---|---|---|---|
| `SELECT COUNT(*) FROM results` | 240 | 240 | match |
| `SELECT COUNT(*) FROM campaigns` | 8 | 8 | match |

The clean sample CSV was already loaded, so `results` and `campaigns` were not emptied and nothing was re-imported.

## Setting the six Goals through the form

Set by the developer on 2026-12-01. Each Goal was typed into the "ROI goal (%)" field on `/Campaigns/SetRoiGoal/{id}` and saved with "Save goal". Cart Reminder Email and Fall Newsletter Email were left with no Goal.

| Campaign | ID | Entered | "ROI goal saved." shown | Details line after saving | Result | Screenshot |
|---|---|---|---|---|---|---|
| Brand Keywords Search | 59 | `150.0` | yes | ROI Goal: 150.0% | match | `images/AboveGoalExample.png` (details line) |
| Retargeting Display | 64 | `100.0` | yes | ROI Goal: 100.0% | match | none |
| Back to School Social | 58 | `100.0` | yes | ROI Goal: 100.0% | match | `images/ROIGoalForm.png` (details line on the form) |
| Influencer Promo Social | 63 | `0.0` | yes | ROI Goal: 0.0% | match | none |
| Awareness Banner Display | 57 | `-10.0` | yes | ROI Goal: -10.0% | match | `images/BelowGoalExample.png` (details line) |
| Competitor Keywords Search | 61 | `75.3` | yes | ROI Goal: 75.3% | match | `images/OnTargetExample.png` (details line) |

The "ROI goal saved." message was seen after each save, as the developer reported. It has no screenshot.

## Stored Goals, from the queries

Each saved Goal should be stored as a ratio, the percentage ÷ 100.

| Campaign | Expected `roi_goal` | Actual `roi_goal` | Result |
|---|---|---|---|
| Awareness Banner Display | -0.100 | -0.100 | match |
| Back to School Social | 1.000 | 1.000 | match |
| Brand Keywords Search | 1.500 | 1.500 | match |
| Cart Reminder Email | NULL | NULL | match |
| Competitor Keywords Search | 0.753 | 0.753 | match |
| Fall Newsletter Email | NULL | NULL | match |
| Influencer Promo Social | 0.000 | 0.000 | match |
| Retargeting Display | 1.000 | 1.000 | match |

From `SELECT campaign_id, campaign_name, roi_goal FROM campaign_analytics.campaigns ORDER BY campaign_name;`, run by the developer after the Goals were set.

## Goal Alerts, against the queries

Expected colours: Below goal red, Above goal and On target green, No goal set grey.

| Campaign | ID | Goal % | ROI % | Expected Goal Alert (query) | Expected colour | Seen on the page | Result | Screenshot |
|---|---|---|---|---|---|---|---|---|
| Awareness Banner Display | 57 | -10.0 | -33.1 | Below goal by 23.1 points | red | same text, red | match | `images/BelowGoalExample.png` |
| Back to School Social | 58 | 100.0 | 72.3 | Below goal by 27.7 points | red | same text, red | match | none |
| Brand Keywords Search | 59 | 150.0 | 196.8 | Above goal by 46.8 points | green | same text, green | match | `images/AboveGoalExample.png` |
| Cart Reminder Email | 60 | none | 245.7 | No goal set | grey | same text, grey | match | none |
| Competitor Keywords Search | 61 | 75.3 | 75.3 | On target | green | same text, green | match | `images/OnTargetExample.png` |
| Fall Newsletter Email | 62 | none | 93.9 | No goal set | grey | same text, grey | match | `images/NoGoalExample.png` |
| Influencer Promo Social | 63 | 0.0 | -21.3 | Below goal by 21.3 points | red | same text, red | match | none |
| Retargeting Display | 64 | 100.0 | 152.9 | Above goal by 52.9 points | green | same text, green | match | none |

One screenshot was taken of each Goal Alert seen in the real data, all as the Admin. The other four Campaigns were checked on the page against their queries, without a screenshot.

![Above goal: Brand Keywords Search](images/AboveGoalExample.png)

![Below goal: Awareness Banner Display](images/BelowGoalExample.png)

![On target: Competitor Keywords Search](images/OnTargetExample.png)

![No goal set: Fall Newsletter Email](images/NoGoalExample.png)

## As the Admin

| Check | Expected | Seen | Result | Screenshot |
|---|---|---|---|---|
| "Set ROI goal" button on Campaign Details | to the right of the details line (Channel · dates · ROI Goal), below the Campaign's name | same, on every Campaign Details page in the Goal Alert screenshots above | match | the four Goal Alert screenshots |
| Set ROI Goal form | heading "Set ROI goal"; the Campaign's name; its details line; "Current ROI: 72.3%"; "ROI goal (%)" field starting with `100.0`; "Save goal"; "Cancel" | same, for Back to School Social (`/Campaigns/SetRoiGoal/58`) | match | `images/ROIGoalForm.png` |
| `/Campaigns/SetRoiGoal/999` | "Campaign not found." | "Campaign not found." | match | none |

![Set ROI Goal form for Back to School Social](images/ROIGoalForm.png)

## As the Marketer

| Check | Expected | Seen | Result | Screenshot |
|---|---|---|---|---|
| Campaign Details (`/Campaigns/Details/59`) | no "Set ROI goal" button; the Goal Alert still shows | no button; "Above goal by 46.8 points" in green | match | `images/MarketerNoROIGoalAccess.png` |
| Typing `/Campaigns/SetRoiGoal/59` | the Access Denied page | "Access denied" ("This page requires the Admin Role…"), at `/Account/AccessDenied?ReturnUrl=%2FCampaigns%2FSetRoiGoal%2F59` | match | `images/ROIGoalAccessDenied.png` |

![Marketer: no Set ROI goal button, Goal Alert still shown](images/MarketerNoROIGoalAccess.png)

![Marketer typing the Set ROI Goal address: Access denied](images/ROIGoalAccessDenied.png)

## Logged out

| Address | Expected | Seen | Result | Screenshot |
|---|---|---|---|---|
| `/Campaigns/SetRoiGoal/59` | goes to the login page | `/Account/Login?ReturnUrl=%2FCampaigns%2FSetRoiGoal%2F59` | match | `images/LoggedOutROIGoalAccess.png` |

![Logged out, the Set ROI Goal address goes to the login page](images/LoggedOutROIGoalAccess.png)

## An invalid entry

| Campaign | Entered | Expected message | Seen | `roi_goal` before | `roi_goal` after | Result | Screenshot |
|---|---|---|---|---|---|---|---|
| Brand Keywords Search (59) | `abc` | "Enter an ROI goal as a number." (with `abc` kept in the field) | same | 1.500 | 1.500 | match | none |

The `abc` entry and `/Campaigns/SetRoiGoal/999` were checked by hand and reported by the developer, without a screenshot.

## Not checked here

- **Zero spend** isn't in the real data: every Campaign in the clean sample CSV has spend above 0. It is covered by the automated tests only (`verification-report-tests.md`). No made-up rows went into the real database.
- The 404 status code on the not-found page and the Access Denied page's status: a page screenshot can't show them. They are covered by the controller and the automated tests.
- The other entry checks (decimal places, the -100 to 1,000 range, `50%`, spaces) and the database-failure message are covered by the automated tests only (`verification-report-tests.md`).

## The Goals stay

The six Goals stay in `campaign_analytics` after this check, so the screenshots match the database. If they ever need to be removed, the developer can run this by hand after separate approval (it is commented out on purpose and isn't run as part of this check):

```sql
-- USE campaign_analytics;
-- UPDATE campaigns SET roi_goal = NULL WHERE campaign_id > 0;
-- SELECT COUNT(roi_goal) AS goals_set FROM campaigns;  -- expect 0
```
