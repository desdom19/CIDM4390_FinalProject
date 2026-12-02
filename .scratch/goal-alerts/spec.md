# PBI 10: Set ROI Goal and Goal Alerts

Status: ready-for-agent
Branch: 20-pbi-10-feature-campaign-goal-alerts
Issue: #20

## Problem Statement

Every Campaign has a place for an ROI Goal, but nothing in the app can set one: all 8 Campaigns show "ROI Goal: Not set". Even if a Goal were set, a User would have to compare the Goal in the details line with the ROI tile by eye and work out the gap themselves. An Admin who wants to know which Campaigns are falling short, so they can give those Campaigns attention, has no way to record what each Campaign is expected to reach and no quick signal when it misses.

## Solution

On each **Campaign Details** page, an Admin sees a **"Set ROI goal"** button to the right of the details line (Channel · dates · ROI Goal), below the Campaign's name. Marketers don't see the button. A Marketer who types the form's address is sent to the Access Denied page.

The button opens the **Set ROI Goal** page, titled "Set ROI goal". It shows the Campaign's name, its details line and its current ROI, so the Admin knows which Campaign they're setting. A single field asks for the goal as a percentage, starting with the current Goal (e.g. `50.0`) or empty when there is none. A valid entry is saved as a ratio (50 → 0.500), and the Admin is sent back to Campaign Details with "ROI goal saved." An invalid entry shows an error message on the form, keeps what the Admin typed, and saves nothing.

Every Campaign Details page, for Marketers and Admins, shows the Campaign's **Goal Alert** below the details line:
- **Below goal by N points** (red)
- **Above goal by N points** (green)
- **On target** (green), when the ROI and the Goal match as percentages rounded to one decimal
- **No goal set** (grey)
- **Zero spend** (grey), when the Campaign has a Goal but its total spend is 0

## User Stories

### Set ROI goal button

1. As an Admin, I want a "Set ROI goal" button on every Campaign Details page, so that I can set that Campaign's ROI Goal from the page where I'm looking at it.
2. As an Admin, I want the button below the Campaign's name and to the right of the Channel, dates and ROI Goal text, so that it sits next to the Goal it changes.
3. As a Marketer, I want no "Set ROI goal" button, so that I'm not shown an action I can't take.
4. As an Admin, I want the button shown whether or not the Campaign already has a Goal, so that I can change a Goal as well as set a first one.
5. As an Admin, I want the button shown on a Campaign with no Daily Results, so that I can set a Goal before its results are imported.
6. As an Admin, I want the button to lead to that Campaign's own Set ROI Goal address, so that I always set the Goal of the Campaign I was looking at.

### Access to the Set ROI Goal page

7. As a Marketer, I want typing the Set ROI Goal address to take me to the Access Denied page, so that hiding the button isn't the only thing stopping me.
8. As a Marketer, I want a goal sent to the Set ROI Goal address by any means other than the page (e.g. a hand-made POST) to be refused too, so that a Marketer can never change a Goal.
9. As a logged-out visitor, I want the Set ROI Goal address to take me to the login page, so that only Users can reach it.
10. As an Admin, I want the Set ROI Goal page for a Campaign that doesn't exist (an unknown, non-numeric, zero, negative or missing ID) to show "Campaign not found." with a 404, so that a bad link behaves the same as on Campaign Details.
11. As a User who logs out, I want pressing Back not to show a saved copy of the Set ROI Goal page, so that the next person at the computer can't see it.
12. As the developer, I want the Set ROI Goal GET and POST both to need the Admin Role, while the Campaign List and Campaign Details keep needing no Role, so that the access rule is exact and can't be changed by accident.
13. As the developer, I want the form's POST protected by an anti-forgery token, so that another site can't submit a Goal on an Admin's behalf.

### The Set ROI Goal form

14. As an Admin, I want the page headed "Set ROI goal", so that I know what the page is for.
15. As an Admin, I want the Campaign's name shown on the form, so that I know which Campaign I'm setting the Goal for.
16. As an Admin, I want the Campaign's Channel, dates and current ROI Goal shown in the same format as on Campaign Details, so that the two pages agree.
17. As an Admin, I want the Campaign's current ROI shown on the form ("N/A (spend is 0)" when spend is 0), so that I can choose a realistic Goal.
18. As an Admin, I want the field labelled as a percentage, so that I know to type 50 for 50%, not 0.5.
19. As an Admin, I want the field to start with the current Goal as a percentage to one decimal (e.g. `50.0`), so that I can see and adjust what's there.
20. As an Admin, I want the field to start empty when the Campaign has no Goal, so that a missing Goal isn't shown as 0.
21. As an Admin, I want a "Save goal" button, so that I can submit the Goal.
22. As an Admin, I want a "Cancel" link back to the Campaign's Details page, so that I can leave without saving.

### Checking the goal

23. As an Admin, I want an empty or blank entry to show "Enter an ROI goal as a number.", so that I know a Goal is needed.
24. As an Admin, I want a non-numeric entry (e.g. `abc`, `fifty`, `1e3`, `1,000`, `50%%`) to show "Enter an ROI goal as a number." and not be saved, so that only real numbers become Goals.
25. As an Admin, I want spaces before and after my entry ignored, so that a stray space isn't an error.
26. As an Admin, I want one trailing `%` accepted (`50%` means 50), so that typing the percent sign isn't an error.
27. As an Admin, I want a negative Goal accepted (e.g. `-10`), so that I can set a Goal for an awareness Campaign that isn't expected to break even.
28. As an Admin, I want an entry with more than one decimal place (e.g. `33.33`) to show "Enter the goal with at most one decimal place." and not be saved, so that what's saved is exactly what the page will show.
29. As an Admin, I want a Goal below −100 or above 1,000 to show "Enter a goal between -100 and 1,000." and not be saved, so that impossible Goals and typos like `5000` for `50.0` are caught.
30. As an Admin, I want a very long number to give the range message, never an error page, so that any entry is handled.
31. As an Admin, I want what I typed kept in the field when it's shown with an error, so that I can correct it.
32. As an Admin, I want the Campaign's name and details still shown above an error, so that I don't lose track of which Campaign I'm on.

### Saving the goal

33. As an Admin, I want a valid Goal saved as a ratio (50 → 0.500, −10 → −0.100, 75.3 → 0.753), so that it is stored the same way as ROI and compares directly.
34. As an Admin, I want to be sent back to the Campaign's Details page after saving, so that I can see the new Goal and Goal Alert straight away.
35. As an Admin, I want a one-time "ROI goal saved." message on the Details page after saving, so that I know the save worked.
36. As an Admin, I want refreshing the Details page after saving not to send the form again, so that a Goal is never saved twice by accident.
37. As an Admin, I want saving the same Goal a Campaign already has to count as saved, so that re-saving isn't reported as a failure.
38. As an Admin, I want changing an existing Goal to replace it, so that each Campaign has exactly one Goal.
39. As an Admin, I want saving a Goal to change only that Campaign's Goal, so that no other Campaign and none of this Campaign's other details change.
40. As an Admin, I want "The ROI goal couldn't be saved because of a database error. Try again later." on the form, with my entry kept, when the database fails, so that a failed save never looks like a successful one.
41. As an Admin, I want "Campaign not found." when the Campaign was deleted before I saved, so that I'm not told a Goal was saved for a Campaign that doesn't exist.

### Goal Alert

42. As a User, I want each Campaign Details page to show its Goal Alert, so that I can see at once how the Campaign is doing against its Goal.
43. As a Marketer, I want to see the Goal Alert too, so that I know which Campaigns need attention even though I can't set Goals.
44. As a User, I want the Goal Alert directly below the details line and above the tiles, so that it reads with the Goal it's about.
45. As a User, I want "Above goal by N points" when the ROI is higher than the Goal, so that I know the Campaign is beating its Goal and by how much.
46. As a User, I want "Below goal by N points" when the ROI is lower than the Goal, so that I know the Campaign needs attention and how far it's behind.
47. As a User, I want the gap worked out from the ROI and the Goal as the page shows them (each rounded to one decimal of a percent), so that the gap always equals the difference between the two numbers on screen.
48. As a User, I want "On target" when the ROI and the Goal show the same percentage, so that I'm never told a Campaign is "above goal by 0.0 points".
49. As a User, I want the gap shown with one decimal, always as a positive number, with commas past 999 (e.g. "by 1,250.0 points"), so that it reads like the rest of the page.
50. As a User, I want "No goal set" when the Campaign has no Goal, so that a missing Goal isn't treated as a Goal of 0%.
51. As a User, I want "Zero spend" when the Campaign has a Goal but its total spend is 0 (including when it has no Daily Results), so that I'm not shown a comparison against an ROI that can't be worked out.
52. As a User, I want "No goal set" to win when a Campaign has no Goal and zero spend, so that the alert tells the Admin what they can act on: setting a Goal.
53. As a User, I want Below goal shown in red, Above goal and On target in green, and No goal set and Zero spend in grey, so that I can scan for trouble by colour.
54. As a User, I want the Goal Alert worked out from the same snapshot of the data as the heading, details line and tiles, so that they can't disagree while an import is running.
55. As a User, I want the Goal Alert worked out fresh each time the page loads, so that it reflects the latest Daily Results and Goal.

### Developer and verification

56. As the developer, I want the Goal Alert rules in one pure module that the Details page and the tests both use, so that every case can be checked quickly without a database.
57. As the developer, I want the goal checks and the save in one `CampaignService` method that the tests go through, so that a test can prove an invalid entry is never saved by reading the database back.
58. As the developer, I want automated tests for all five Goal Alerts, the order of checks and the rounding edge cases, so that the rules can't drift.
59. As the developer, I want automated tests against the test database for every valid and invalid entry, so that the acceptance criteria are backed by evidence.
60. As the developer, I want an automated test of a save failure that touches no database, so that it can never harm real data.
61. As the developer, I want the Campaigns controller access test updated so Index and Details need no Role and both SetRoiGoal actions need Admin, so that the access rule is checked exactly.
62. As the developer, I want the test results written to a verification report in this feature's folder, so that I have evidence as in earlier PBIs.
63. As the developer, I want SQL that shows each Campaign's Goal, its ROI to one decimal and the Goal Alert expected, so that I can check each Campaign's alert by hand.
64. As the developer, I want the agent to set six Goals through the app's own form during the manual check, after my approval, so that the form's save is checked end to end and four of the five alerts can be seen in the real app.
65. As the developer, I want each Campaign's expected and actual Goal Alert recorded in a manual verification report with screenshots, so that the acceptance criteria are backed by evidence.
66. As the developer, I want a row for the Set ROI Goal page added to the Role page access table, so that the table still covers every protected page.
67. As the developer, I want to approve every install and every change to `campaign_analytics` before it happens, so that nothing changes without my knowledge.

## Implementation Decisions

- **Domain language:** the glossary now defines **Goal Alert** (with its five names and the rule that "On target" is only the name of an alert, never another word for ROI Goal) and **Set ROI Goal** (a page). **Admin** and **Marketer** now say that only an Admin can set an ROI Goal, and **Campaign Details** now includes its Goal Alert. UI text says "Set ROI goal" for the button and the heading; code, tickets and reports use Set ROI Goal and Goal Alert.
- **"Not set" and "No goal set" both stay:** the details line keeps "ROI Goal: Not set" (the value, settled in PBI 9), and the Goal Alert says "No goal set" (the alert, from the acceptance criteria).
- **No ADR:** every decision follows existing patterns and is cheap to change later.
- **Modules:**
  - **Goal Alert** (new, pure, no database): given a Campaign's ROI Goal (`decimal?`, a ratio) and its ROI (`decimal?`, a ratio, `null` when total spend is 0, exactly as `KpiTotals` already gives it), it returns the alert's kind (BelowGoal, AboveGoal, OnTarget, NoGoalSet, ZeroSpend) and its display text. The rules, checked in this order:
    1. Goal is `null` → **No goal set**.
    2. ROI is `null` → **Zero spend**.
    3. Otherwise both are turned into percentages rounded to one decimal, half away from zero (the same rounding the page's percentages show), and gap = rounded ROI − rounded Goal. A gap of 0 → **On target**. More than 0 → **Above goal by {gap} points**. Less than 0 → **Below goal by {−gap} points**.
    - The gap is written with commas and one decimal, the same pattern as `KpiFormatter`'s percentages, with no % sign and no quote marks.
    - The rounded values must agree with what `KpiFormatter` shows for the ROI tile and the Goal; a test guards this.
  - **`CampaignService`** (extended):
    - **`GetCampaignDetailsAsync`** is unchanged in how it reads. The `CampaignDetails` it returns gains the Campaign's Goal Alert, worked out from its ROI Goal and its totals' ROI, so the alert comes from the same snapshot of the data.
    - **`SetRoiGoalAsync(int? id, string? enteredGoal)`** (new) returns exactly one of **Saved**, **Invalid** (with its message), **NotFound** or **Failed** (with its message). A `null`, zero or negative ID gives NotFound without querying the database. Then the entry is checked; an invalid entry never reaches the database. Then one parameterised `UPDATE` sets that Campaign's `roi_goal` only. If no Campaign has that ID, it gives NotFound. Saving the value a Campaign already has still gives Saved (MySqlConnector counts found rows, not changed rows, by default; a test guards this). A `MySqlException` is logged and gives Failed, as the existing methods do.
    - **Checking the entry**, in this order:
      1. Trim the spaces at both ends. Remove one trailing `%`.
      2. What's left must be an optional leading `-`, one or more digits, and optionally a `.` followed by digits, using the invariant culture. Anything else, including empty, `+50`, `.5`, `50.`, `1e3`, `1,000` and `50%%`, gives "Enter an ROI goal as a number."
      3. More than one digit after the `.` gives "Enter the goal with at most one decimal place."
      4. Below −100 or above 1,000 gives "Enter a goal between -100 and 1,000." A number too large to read as a `decimal` gives this message too, never an exception.
      5. The ratio saved is the percentage ÷ 100, worked out in `decimal` (never floating point), so 75.3 saves as exactly 0.753. `-0` saves as 0.
  - **`CampaignsController`** (extended): the controller keeps `[Authorize]` with no Role and `no-store`. Index and Details are unchanged except as below.
    - **`SetRoiGoal` (GET, `/Campaigns/SetRoiGoal/{id}`)** and **`SetRoiGoal` (POST)** each carry `[Authorize(Roles = Admin)]`, using the stored Admin Role value, so a logged-in Marketer gets the existing Access Denied page and a logged-out visitor the login page. The POST has `[ValidateAntiForgeryToken]`.
    - The GET reads the Campaign with `GetCampaignDetailsAsync`. Found shows the form, starting with the current Goal as a percentage to one decimal, or empty. NotFound shows the existing not-found view with a 404. Failed shows the existing load-failed view.
    - The POST calls `SetRoiGoalAsync`. Saved puts "ROI goal saved." in TempData and redirects to that Campaign's Details. NotFound shows the not-found view with a 404. Invalid and Failed read the Campaign again and show the form with the entered text kept and the message above the field. If that read fails or the Campaign is gone, the load-failed or not-found view shows instead.
  - **Set ROI Goal view** (new): heading "Set ROI goal"; the Campaign's name; the same details line as Campaign Details (Channel · dates · "ROI Goal: " Goal); the current ROI ("Current ROI: 72.3%", or "N/A (spend is 0)"); one text field labelled "ROI goal (%)"; a "Save goal" button; a "Cancel" link to the Campaign's Details. Errors show in red next to the field. Plain text input, not `type="number"`, so the server's checks and messages are the ones the Admin sees in every browser. No client-side checks are relied on.
  - **Campaign Details view** (changed):
    - The details line and the "Set ROI goal" button share one row: the text on the left, the button on the right (a Bootstrap flex row). The button shows only when the logged-in User has the Admin Role, decided in the view, as the Campaign List's Import link is.
    - The Goal Alert follows as a Bootstrap alert, red (danger) for Below goal, green (success) for Above goal and On target, and grey (secondary) for No goal set and Zero spend. It comes before the "No Daily Results yet" note and the tiles.
    - A one-time "ROI goal saved." success alert shows at the top when TempData holds it.
    - The view only displays strings from `KpiFormatter`, `ChannelDisplay` and the Goal Alert module.
- **Schema (only if needed, with the developer's approval):** before ticket 1, the developer runs a read-only check of `roi_goal`'s type and of `campaign_app_user`'s grants.
  - If `roi_goal` has fewer than 3 decimal places, a one-decimal percentage can't be stored exactly (0.753 would become 0.75). Then stop and ask the developer to approve `ALTER TABLE campaigns MODIFY roi_goal DECIMAL(7,3) NULL` on both `campaign_analytics` and `campaign_analytics_test`. This is safe for the existing data because every `roi_goal` is NULL. If the column already has 3 or more decimal places and holds 10.000, nothing changes. If it can't hold 10.000, the upper limit drops to the largest value it can hold.
  - If `campaign_app_user` can't UPDATE `campaign_analytics.campaigns`, stop at ticket 3 and ask the developer to approve the narrowest grant: `UPDATE (roi_goal)` on `campaign_analytics.campaigns` only. The test database's existing grant already allows UPDATE.
- **Installs:** none expected. If one turns out to be needed, stop and ask the developer first.
- **Database changes to `campaign_analytics`:** only the conditional ALTER and grant above, and the six Goals set through the form during the manual check, each approved by the developer at the time.

## Testing Decisions

- **What makes a good test:** test only external behaviour through the seams. Assert on the results, messages, display strings and stored values that come out, not on SQL text, private helpers, regexes or markup. Expected values come from this spec and the sample CSV, not from reading the code.
- **Seams:**
  1. **`CampaignService`**: integration tests against `campaign_analytics_test` for `SetRoiGoalAsync` (each test reads `roi_goal` back) and for the Goal Alert that `GetCampaignDetailsAsync` returns.
  2. **Goal Alert**: pure unit tests, no database.
  3. **Controller attributes**: the existing reflection-based access tests.
  - There are no HTTP, view or controller-action tests, as in PBIs 7–9 (the `Mvc.Testing` package was chosen against). The button's visibility and placement, a Marketer typing the address, the form's content, the error messages on screen, the redirect and the "ROI goal saved." message, and the alert colours are checked by hand.
- **Test-first:** each ticket is built test-first and adds its results to this feature's verification report.
- **Goal Alert tests** (Goal and ROI as ratios):

  | Goal | ROI | Expected |
  |---|---|---|
  | 0.50 | 0.90 | Above goal by 40.0 points |
  | 0.50 | 0.30 | Below goal by 20.0 points |
  | 0.50 | 0.50 | On target |
  | 0.50 | 0.5004 | On target (50.0 vs 50.0) |
  | 0.50 | 0.4996 | On target (50.0 vs 50.0) |
  | 0.50 | 0.5005 | Above goal by 0.1 points (50.05 rounds up to 50.1) |
  | 0.50 | 0.4995 | On target (49.95 rounds half away from zero to 50.0) |
  | 0.50 | 0.4994 | Below goal by 0.1 points (49.94 rounds to 49.9) |
  | `null` | 0.90 | No goal set |
  | `null` | `null` | No goal set |
  | 0.50 | `null` | Zero spend |
  | −0.10 | −0.331 | Below goal by 23.1 points |
  | 0 | −0.213 | Below goal by 21.3 points |
  | −0.10 | 0.05 | Above goal by 15.0 points |
  | 0 | 0 | On target |
  | 0 | 12.995 | Above goal by 1,299.5 points |
  | 10.00 | −1.00 | Below goal by 1,100.0 points |

  - A test also checks that, for each row, the rounded ROI and Goal in the alert agree with what `KpiFormatter` shows for them.
- **`SetRoiGoalAsync` tests** (each inserts its own Campaign, then reads `roi_goal` back):

  | Entered | Expected result | `roi_goal` after |
  |---|---|---|
  | `50` | Saved | 0.500 |
  | `50.0` | Saved | 0.500 |
  | ` 50 ` | Saved | 0.500 |
  | `50%` | Saved | 0.500 |
  | `75.3` | Saved | 0.753 |
  | `-10` | Saved | −0.100 |
  | `0` and `-0` | Saved | 0.000 |
  | `-100` | Saved | −1.000 |
  | `1000` | Saved | 10.000 |
  | `abc`, `fifty`, `1e3`, `1,000`, `50%%`, `+50`, `.5`, `50.` | Invalid: "Enter an ROI goal as a number." | unchanged |
  | empty, `   `, `null` | Invalid: "Enter an ROI goal as a number." | unchanged |
  | `33.33` | Invalid: "Enter the goal with at most one decimal place." | unchanged |
  | `-100.1`, `1000.1`, `5000`, a 40-digit number | Invalid: "Enter a goal between -100 and 1,000." | unchanged |

  - "Unchanged" is checked both for a Campaign with no Goal (stays NULL) and one with a Goal (keeps it).
  - **Changing a Goal:** 50 then 30 leaves 0.300.
  - **Same Goal again:** saving 50 twice gives Saved both times.
  - **Only this Campaign:** two Campaigns; saving one's Goal leaves the other's Goal, and both Campaigns' names and dates, unchanged.
  - **Bad IDs:** `null`, 0, −1 and an ID one past the highest give NotFound, and no Campaign changes.
  - **Database failure:** the service built with a connection string to port 1 (2-second timeout) gives Failed for a valid entry. This test touches no database.
- **`GetCampaignDetailsAsync` Goal Alert tests:** after importing the clean sample CSV, give Brand Keywords Search a Goal of 1.500 → "Above goal by 46.8 points"; leave another Campaign with no Goal → "No goal set"; and a Campaign with a Goal and no Daily Results → "Zero spend".
- **Controller attribute tests:** the existing "Every Campaigns action needs a logged-in User and no Role" test is split. Index and Details need a logged-in User and no Role or policy. SetRoiGoal must have exactly a GET and a POST, and both need a logged-in User and the stored Admin Role value. The existing Import and Dashboard tests are unchanged.
- **Verification report:** a new `GoalAlerts` report feature writes `verification-report-tests.md` under `.scratch/goal-alerts/`. After adding it, run the full suite and confirm every earlier feature's report still gets written.
- **Manual check against `campaign_analytics`:**
  - The agent prepares `manual-goal-alert-queries.sql`: a read-only row count, then for each Campaign its `roi_goal`, its ROI × 100 rounded to one decimal, and the Goal Alert expected. It also prepares a manual verification report template, with a commented-out cleanup SQL that resets the Goals to NULL.
  - With the developer's approval, and with the developer logged in as the Admin in their browser, the agent sets six Goals through the Set ROI Goal form:

    | Campaign | Shown ROI | Goal | Expected Goal Alert |
    |---|---|---|---|
    | Brand Keywords Search | 196.8% | 150.0 | Above goal by 46.8 points |
    | Retargeting Display | 152.9% | 100.0 | Above goal by 52.9 points |
    | Back to School Social | 72.3% | 100.0 | Below goal by 27.7 points |
    | Influencer Promo Social | −21.3% | 0.0 | Below goal by 21.3 points |
    | Awareness Banner Display | −33.1% | −10.0 | Below goal by 23.1 points |
    | Competitor Keywords Search | 75.3% | 75.3 | On target |
    | Cart Reminder Email | 245.7% | none | No goal set |
    | Fall Newsletter Email | 93.9% | none | No goal set |

  - The developer then checks each of the 8 Campaign Details pages against the SQL, as a Marketer and as an Admin: the button only for the Admin, the Goal Alert text and colour, and "ROI goal saved." after a save. They also check a Marketer typing the form's address (Access Denied), a logged-out visitor (login page), a bad ID (Campaign not found), and an invalid entry such as `abc` showing its error with the database unchanged.
  - **Zero spend** isn't in the real data and is covered by the automated tests only; the manual report says so.
  - The Goals stay in `campaign_analytics` afterwards, so the screenshots match the database.
  - Results go in `verification-report-manual.md`, with screenshots in `images/`.
- **Prior art:**
  - `CampaignServiceTests`, with the `TestDatabase` fixture, its database-name guard and the port-1 failure test
  - `KpiFormatterTests`
  - `ControllerAccessTests`
  - `VerificationReport` and its report features
  - The PBI 9 final manual check

## Out of Scope

- Clearing a Goal back to "No goal set" (an empty entry is an error, not a clear).
- Goal Alerts on the Campaign List, the Dashboard or the ROI by Channel chart.
- Goals for Channels or for all Campaigns together.
- A history of Goals, or recording who set a Goal and when.
- Emails, notifications or any alert outside the Campaign Details page.
- Weak Campaign labels, and ROAS.
- Editing any other Campaign detail.
- HTTP-level automated tests of redirects, status codes, views and the button's visibility.
- The `goal-alerts-notes.md` knowledge artifact, showing how Goals are saved and alerts worked out, key takeaways, and how the alerts were checked: the developer writes it after the manual check. The agent never writes it.
- The PBI 10 entry in `agent-log.md` (the developer writes it).
- Commits, GitHub issues and pull requests (the developer handles all of these).

## Further Notes

- **Expected ROIs:** the clean sample CSV's per-Campaign ROIs, from the PBI 9 spec. The automated tests recompute them in `decimal` and are the authority if a rounded ROI differs. No Campaign's ROI is near a rounding midpoint, so the expected alerts above don't depend on the midpoint rule.
- **Realistic Goals:** the manual-check Goals fall within common rules of thumb (email 200–1,000%+, search 100–300%, social 50–200%, display −50 to 100%), as discussed while designing.
- **Tickets** in `issues/`, built and verified one at a time with the developer's approval. Each ticket is built test-first with its own automated tests.
  1. Tracer bullet: the Goal Alert on Campaign Details. All five alerts, worked out from the existing `roi_goal`; tests insert Goals straight into the test database. Sets up the `GoalAlerts` verification report. No change to `campaign_analytics`. Starts with the developer's read-only column and grant check.
  2. The "Set ROI goal" button and the Set ROI Goal page (GET): Admin-only button, Admin-only access, not found, and the form showing the name, details and current ROI, starting with the current Goal. Splits the Campaigns access test.
  3. Saving the Goal (POST): the entry checks and messages, saving as a ratio, the redirect with "ROI goal saved.", the database failure, and Marketer POSTs refused. Needs the `roi_goal` UPDATE grant if it's missing, with the developer's approval.
  4. The final manual check (`ready-for-human` except for the agent setting the six Goals): `manual-goal-alert-queries.sql`, the six Goals set through the form, the per-Campaign comparison in `verification-report-manual.md`, screenshots, and the Set ROI Goal row in `role-page-access-table.md`.
- **Approvals:** the developer approves any install or database change before it happens.
- **Committing:** the developer reviews and commits all the work, including this folder.
- **References:** the glossary's ROI, ROI Goal, Goal Alert and Pages entries; ADR 0001 (cookie authentication over Identity); the PBI 8 (role-page-restrictions) and PBI 9 (campaign-details) specs.

## PBI Acceptance Criteria (from issue #20)

- An Admin sees a "Set ROI goal" button on a Campaign's details page, and a Marketer does not.
- A Marketer who tries to open the form's address directly is blocked.
- The form shows a Campaign's name and details.
- A non-numeric goal shows an error message, and is blocked from being saved in the database.
- A valid numeric goal is saved in `campaign_analytics`' `roi_goal` as a ratio.
- The correct alert appears for each Campaign:
  - A Goal of 50.0% and an ROI of 90.0% shows "Above goal by 40.0 points".
  - A Goal of 50.0% and an ROI of 30.0% shows "Below goal by 20.0 points".
  - A Goal and ROI that match as percentages rounded to one decimal show "On target".
  - A Campaign with no Goal shows "No goal set".
  - A Campaign with total spend of 0 shows "Zero spend".
- `.scratch/goal-alerts` is committed to the repository.
- `goal-alerts-notes.md` is committed and shows how Goals are saved and alerts are worked out, key takeaways, and how the alerts were checked.
