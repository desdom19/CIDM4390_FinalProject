# Goal Alert Notes

**How goals are saved:**
```mermaid
flowchart TD
    A[Someone opens the Set ROI goal page: button or typed address] --> B{Logged in?}
    B -->|No| C[Login page]
    B -->|Yes| D{Role?}
    D -->|Marketer| E[Access denied page]
    D -->|Admin| F[Set ROI goal form]
    F -->|types a percentage and clicks Save goal| G[Remove spaces and one trailing percent sign]
    G --> H{Is it a number?}
    H -->|No| I["Error: Enter an ROI goal as a number."]
    H -->|Yes| J{More than one decimal place?}
    J -->|Yes| K["Error: Enter the goal with at most one decimal place."]
    J -->|No| L{Between -100 and 1,000?}
    L -->|No| M["Error: Enter a goal between -100 and 1,000."]
    L -->|Yes| N["Divide by 100 and save in roi_goal, DECIMAL(7,3)"]
    N --> O[Back to Campaign Details with ROI goal saved.]
    I --> F
    K --> F
    M --> F
```

Note: The ROI goal is stored as a ratio within the database in order to be able to be compared directly to the ROI which is stored as a ratio.

**How the alerts work:**
- The alerts first check to see if a goal has been inputted by the admin. If not, a "No goal set" gray alert is shown on the campaign details page of that campaign. If a goal is set, but the campaign's spend is 0, a "Zero spend" gray alert is shown on the campaign details page since no ROI is able to be calculated and compared against any goal set. If a campaign has an ROI goal and spend above 0, the ROI goal set by the admin and the ROI are rounded to one decimal of a percent. The ROI goal is then subtracted from the campaign's ROI to account for its difference. If there is no difference between a campaign's ROI and ROI goal, a green alert of "On target" is shown on the campaign details page. If the goal is a lower percentage than that of the ROI, an "Above goal by N points" green alert is shown, while a goal higher than that of the ROI displays a "Below goal by N points" red alert.


**Key takeaways:**
- Hiding the "Set ROI goal" button is not enough to deter a marketer from typing in the address directly and changing the ROI goal. With the page checking the user's role, the ROI goal form page is locked down and effectively denies access to a marketer attempting to bypass the authorization.
- Rounding both the ROI and the ROI goal to one decimal of a percent prevents an alert that may look like a broken feature to a user. For example, an unrounded ROI of 75.32655…% that subtracts a goal of 75.3% from it gives a gap number of .02655 points above goal. That .02655 would go on to round to 0.0 and prompt an alert of "Above goal by 0.0 points" (green), which would make no sense to the user reading it. Rounding both numbers first allows an ROI of 75.32655…% to round to 75.3% which compared to an ROI goal of 75.3% would prompt an "On target" (green) alert that is much more understandable to a user.
- Checks are crucial on any form expecting user input. The following invalid user input could quietly store bad entries or stop them and show a confusing error to users:
    - A non-numerical value could prompt an error page that confuses the user. A non-numerical value could also be stored as a 0 in the database which would make ROI and ROI goal comparisons incorrect
    - A number with more than one decimal place (e.g., 33.33) becomes a ratio that is only kept up to 3 decimals per the database requirements. The ratio 0.3333 is quietly rounded to 0.333, so 33.3% is saved instead of the 33.33% the user typed. The user would have no idea as the database accepts this bad entry.
    - An overly large numerical value (e.g., 3000) would become an overly large ratio. Although the database would accept it, it would create large calculation gaps between the ROI and ROI goal that are non-sensible.

**How the alerts were checked:**
- A row count was run on both results and campaigns in campaign_analytics to verify the clean sample data CSV was imported in the database (240 results and 8 campaigns).
- Six goals were set for six of the campaigns using the Set ROI goal form. The goal numbers were set to show four of the five alerts in the real data (the only alert left out was the zero spend alert which was instead tested with automated tests). Two campaigns were left without goals to account for the no goal set alert.
- A SQL query was run to verify that the goals were being saved as ratios.

```sql
SELECT campaign_id, campaign_name, roi_goal
  FROM campaign_analytics.campaigns
 ORDER BY campaign_name;
```

- Each campaign alert was checked within its own campaign details page. Additionally, a separate SELECT query for each campaign showed the alert it would show. All 8 matched.
- Invalid user input was verified against (e.g., typing abc as a goal).
- Access was verified against (e.g., a marketer typing the ROI goal form address directly).