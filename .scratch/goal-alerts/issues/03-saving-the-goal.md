# 03: Saving the Goal (POST)

**What to build:** An Admin types a Goal as a percentage on the Set ROI Goal page and presses "Save goal". A valid Goal is saved in that Campaign's `roi_goal` as a ratio (50 → 0.500), and the Admin is redirected to the Campaign's Details page with a one-time "ROI goal saved." message and the new Goal and Goal Alert showing. An invalid entry shows its error message on the form, with the typed text kept and the Campaign's name and details still shown, and nothing is saved. A Marketer can't save a Goal by any means.

The checks and the save are one new `CampaignService` method, `SetRoiGoalAsync(id, enteredGoal)`, which returns exactly one of Saved, Invalid (with its message), NotFound or Failed (with its message). An invalid entry never reaches the database. The entry rules, in order:
1. Trim the spaces at both ends, and remove one trailing `%`.
2. What's left must be an optional `-`, digits, and optionally `.` followed by digits. Otherwise: "Enter an ROI goal as a number."
3. More than one decimal place: "Enter the goal with at most one decimal place."
4. Below −100 or above 1,000, or too large to read: "Enter a goal between -100 and 1,000."
5. Save percentage ÷ 100, worked out in `decimal`.

See the spec's `CampaignService`, `CampaignsController` and Schema decisions, and the `SetRoiGoalAsync` test table.

**Blocked by:** 02 ("Set ROI goal" button and the Set ROI Goal page)

**Status:** ready-for-agent

- [x] If ticket 01's check showed `campaign_app_user` can't UPDATE `campaign_analytics.campaigns`, stop and ask the developer to approve `GRANT UPDATE (roi_goal) ON campaign_analytics.campaigns TO 'campaign_app_user'@'localhost';`. Nothing is changed without that approval.
- [x] If ticket 01 recorded a lower largest value for `roi_goal`, the upper limit and its message use that instead of 1,000.
- [x] Test (test database): every row of the spec's `SetRoiGoalAsync` table gives its expected result and message, and `roi_goal` is read back after each one: `50`, `50.0`, ` 50 `, `50%` → 0.500; `75.3` → 0.753; `-10` → −0.100; `0` and `-0` → 0.000; `-100` → −1.000; `1000` → 10.000.
- [x] Test (test database): `abc`, `fifty`, `1e3`, `1,000`, `50%%`, `+50`, `.5`, `50.`, empty, spaces only and `null` each give "Enter an ROI goal as a number."; `33.33` gives "Enter the goal with at most one decimal place."; `-100.1`, `1000.1`, `5000` and a 40-digit number give "Enter a goal between -100 and 1,000." Each leaves `roi_goal` unchanged, checked both for a Campaign with no Goal (stays NULL) and one with a Goal (keeps it).
- [x] Test (test database): saving 50 then 30 leaves 0.300, and saving 50 twice gives Saved both times.
- [x] Test (test database): with two Campaigns, saving one's Goal leaves the other's Goal, and both Campaigns' names and dates, unchanged.
- [x] Test (test database): `null`, 0, −1 and an ID one past the highest give NotFound, and no Campaign changes.
- [x] Test (no database): the service built with a connection string to port 1 (2-second timeout) gives Failed for a valid entry, with "The ROI goal couldn't be saved because of a database error. Try again later."
- [x] Test (no database): the controller access test now requires SetRoiGoal to have exactly a GET and a POST, both needing a logged-in User and exactly the stored Admin Role value.
- [x] The POST carries `[Authorize(Roles = Admin)]` and `[ValidateAntiForgeryToken]`. Saved puts "ROI goal saved." in TempData and redirects to that Campaign's Details. NotFound shows the not-found view with a 404. Invalid and Failed read the Campaign again and show the form with the typed text and the message next to the field; if that read fails or the Campaign is gone, the load-failed or not-found view shows instead.
- [x] Campaign Details shows "ROI goal saved." as a one-time success alert at the top when TempData holds it, and refreshing the page doesn't send the form again or show the message again.
- [ ] Quick check (developer): in the running app against `campaign_analytics_test` or with the developer's approval for `campaign_analytics`, `abc` shows its error and saving a valid Goal returns to Details with the message, the new Goal and the right Goal Alert.

## Comments

### 2026-12-01: built test-first (agent)

- No grant was needed: ticket 01's check showed `campaign_app_user` already has UPDATE on `campaign_analytics`. `roi_goal` is `DECIMAL(7,3)`, so the upper limit stays 1,000.
- The full suite passes (139 tests), and the results are in `.scratch/goal-alerts/verification-report-tests.md`.
- With the database down, the re-read after a failed save usually fails too, so the Admin sees the load-failed page rather than the form with the save-failed message, as the spec says. The save-failed message is checked by the automated test.
- The developer's quick check is still to do.
