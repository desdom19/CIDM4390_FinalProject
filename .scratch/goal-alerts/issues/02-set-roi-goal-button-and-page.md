# 02: "Set ROI goal" button and the Set ROI Goal page (GET)

**What to build:** An Admin sees a "Set ROI goal" button on every Campaign Details page, below the Campaign's name and to the right of the Channel, dates and ROI Goal text, sharing one row with them. A Marketer doesn't see it. The button opens that Campaign's Set ROI Goal page at `/Campaigns/SetRoiGoal/{id}`, headed "Set ROI goal". The page shows the Campaign's name, the same details line as Campaign Details, and its current ROI ("Current ROI: 72.3%", or "N/A (spend is 0)"). It has one plain text field labelled "ROI goal (%)", starting with the current Goal as a percentage to one decimal (e.g. `50.0`) or empty when there is none, a "Save goal" button, and a "Cancel" link back to the Campaign's Details.

Only an Admin can open the page. A Marketer who types the address gets the existing Access Denied page, and a logged-out visitor goes to the login page. A bad ID gets the existing "Campaign not found." page with a 404, and a database failure gets the existing load-failed page. The page is sent with `no-store`, like the rest of the Campaigns controller. Submitting the form is ticket 03.

See the spec's `CampaignsController`, Set ROI Goal view and Campaign Details view decisions.

**Blocked by:** 01 (Tracer bullet: Goal Alert on Campaign Details)

**Status:** ready-for-agent

- [ ] The Campaigns controller keeps `[Authorize]` with no Role. The new SetRoiGoal GET carries `[Authorize(Roles = Admin)]` using the stored Admin Role value.
- [ ] Test (no database): the existing "Every Campaigns action needs a logged-in User and no Role" test is split. Index and Details need a logged-in User and no Role or policy. Every SetRoiGoal action needs a logged-in User and exactly the stored Admin Role value. (Ticket 03 tightens this to "exactly a GET and a POST".) The results go to the `GoalAlerts` report. The Import and Dashboard access tests are unchanged and still pass.
- [ ] The GET reads the Campaign through `GetCampaignDetailsAsync`. Found shows the form; NotFound (unknown, non-numeric, zero, negative or missing ID) shows the not-found view with a 404; Failed shows the load-failed view.
- [ ] The form shows "Set ROI goal", the Campaign's name, the details line (Channel · dates · "ROI Goal: " Goal, from `ChannelDisplay` and `KpiFormatter`), the current ROI, the field starting with the current Goal or empty, "Save goal", and "Cancel" linking to the Campaign's Details.
- [ ] The field is a plain text input, not `type="number"`, and the form includes the anti-forgery token.
- [ ] On Campaign Details, the details line and the "Set ROI goal" button share one row, with the text on the left and the button on the right. The button shows only when the logged-in User has the Admin Role and links to that Campaign's Set ROI Goal address. The Goal Alert stays below this row.
- [ ] Quick check (developer): as the Admin, the button shows and opens the form for the right Campaign; as the Marketer, there's no button, and typing `/Campaigns/SetRoiGoal/{id}` shows Access Denied.

## Comments
