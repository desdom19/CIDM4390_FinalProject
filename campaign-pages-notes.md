# Campaign Pages Notes

**Page flow:**

```mermaid
flowchart TD
    A[Login page] -->|log in| B[Dashboard]
    B -->|nav bar| C[Campaigns page]
    C -->|click a campaign| D[Campaign Details page]
    D -->|Back to Campaigns| C
    D -->|bad ID| E[Campaign not found message]
    E -->|Back to Campaigns| C
    D -->|database error| I[Campaign couldn't load message]
    B -->|nav bar| F{Click Import CSV: which role?}
    F -->|admin| G[Import CSV page]
    F -->|marketer| H[Access denied page]
    H -->|Return to Dashboard| B
```

**Key takeaways:**
- There are three different outcomes for the Campaign Details page: the campaign is found, the campaign isn't found, or the database fails. Separating these outcomes into three different pages prevents a database failure from looking like a campaign isn't found. A database failure is not shown as zero tiles or as "not found"; the failure can't pretend to stem from a real data issue.
- A campaign can display 0 across its tile for two different reasons: no data was imported or the campaign simply didn't have any movement within it. For a user to be able to tell the difference, a row count is verified for each campaign. If the row count is = 0 (the campaign has no data imported), a note is shown on the page such as "No Daily Results yet for this Campaign."
- Separate manual queries (SELECT queries for each campaign) make for a stronger check. The app has its own SQL query that determines each campaign's tiles, but those queries weren't reused for the manual verification. Writing different queries ensures that the same results are verified by using a different method and that a bug in the app's query couldn't give the same wrong answer twice and look like a match.

**How each campaign's tiles were verified manually:**
- Each campaign's tiles were verified manually by running the following SQL queries per campaign:

```sql
USE campaign_analytics;
```

**Awareness Banner Display**

```sql
SELECT c.campaign_id, ch.channel_name, c.start_date, c.end_date, c.roi_goal,
       SUM(r.spend)       AS total_spend,
       SUM(r.revenue)     AS total_revenue,
       SUM(r.leads)       AS total_leads,
       SUM(r.impressions) AS total_impressions,
       SUM(r.clicks)      AS total_clicks,
       ROUND((SUM(r.revenue) - SUM(r.spend)) / NULLIF(SUM(r.spend), 0) * 100, 1)
                          AS roi_percent
  FROM campaigns c
  JOIN channels ch     ON ch.channel_id = c.channel_id
  LEFT JOIN results r  ON r.campaign_id = c.campaign_id
 WHERE c.campaign_name = 'Awareness Banner Display'
 GROUP BY c.campaign_id, ch.channel_name, c.start_date, c.end_date, c.roi_goal;
```

**Back to School Social**

```sql
SELECT c.campaign_id, ch.channel_name, c.start_date, c.end_date, c.roi_goal,
       SUM(r.spend)       AS total_spend,
       SUM(r.revenue)     AS total_revenue,
       SUM(r.leads)       AS total_leads,
       SUM(r.impressions) AS total_impressions,
       SUM(r.clicks)      AS total_clicks,
       ROUND((SUM(r.revenue) - SUM(r.spend)) / NULLIF(SUM(r.spend), 0) * 100, 1)
                          AS roi_percent
  FROM campaigns c
  JOIN channels ch     ON ch.channel_id = c.channel_id
  LEFT JOIN results r  ON r.campaign_id = c.campaign_id
 WHERE c.campaign_name = 'Back to School Social'
 GROUP BY c.campaign_id, ch.channel_name, c.start_date, c.end_date, c.roi_goal;
```

**Brand Keywords Search**

```sql
SELECT c.campaign_id, ch.channel_name, c.start_date, c.end_date, c.roi_goal,
       SUM(r.spend)       AS total_spend,
       SUM(r.revenue)     AS total_revenue,
       SUM(r.leads)       AS total_leads,
       SUM(r.impressions) AS total_impressions,
       SUM(r.clicks)      AS total_clicks,
       ROUND((SUM(r.revenue) - SUM(r.spend)) / NULLIF(SUM(r.spend), 0) * 100, 1)
                          AS roi_percent
  FROM campaigns c
  JOIN channels ch     ON ch.channel_id = c.channel_id
  LEFT JOIN results r  ON r.campaign_id = c.campaign_id
 WHERE c.campaign_name = 'Brand Keywords Search'
 GROUP BY c.campaign_id, ch.channel_name, c.start_date, c.end_date, c.roi_goal;
```

**Cart Reminder Email**

```sql
SELECT c.campaign_id, ch.channel_name, c.start_date, c.end_date, c.roi_goal,
       SUM(r.spend)       AS total_spend,
       SUM(r.revenue)     AS total_revenue,
       SUM(r.leads)       AS total_leads,
       SUM(r.impressions) AS total_impressions,
       SUM(r.clicks)      AS total_clicks,
       ROUND((SUM(r.revenue) - SUM(r.spend)) / NULLIF(SUM(r.spend), 0) * 100, 1)
                          AS roi_percent
  FROM campaigns c
  JOIN channels ch     ON ch.channel_id = c.channel_id
  LEFT JOIN results r  ON r.campaign_id = c.campaign_id
 WHERE c.campaign_name = 'Cart Reminder Email'
 GROUP BY c.campaign_id, ch.channel_name, c.start_date, c.end_date, c.roi_goal;
```

**Competitor Keywords Search**

```sql
SELECT c.campaign_id, ch.channel_name, c.start_date, c.end_date, c.roi_goal,
       SUM(r.spend)       AS total_spend,
       SUM(r.revenue)     AS total_revenue,
       SUM(r.leads)       AS total_leads,
       SUM(r.impressions) AS total_impressions,
       SUM(r.clicks)      AS total_clicks,
       ROUND((SUM(r.revenue) - SUM(r.spend)) / NULLIF(SUM(r.spend), 0) * 100, 1)
                          AS roi_percent
  FROM campaigns c
  JOIN channels ch     ON ch.channel_id = c.channel_id
  LEFT JOIN results r  ON r.campaign_id = c.campaign_id
 WHERE c.campaign_name = 'Competitor Keywords Search'
 GROUP BY c.campaign_id, ch.channel_name, c.start_date, c.end_date, c.roi_goal;
```

**Fall Newsletter Email**

```sql
SELECT c.campaign_id, ch.channel_name, c.start_date, c.end_date, c.roi_goal,
       SUM(r.spend)       AS total_spend,
       SUM(r.revenue)     AS total_revenue,
       SUM(r.leads)       AS total_leads,
       SUM(r.impressions) AS total_impressions,
       SUM(r.clicks)      AS total_clicks,
       ROUND((SUM(r.revenue) - SUM(r.spend)) / NULLIF(SUM(r.spend), 0) * 100, 1)
                          AS roi_percent
  FROM campaigns c
  JOIN channels ch     ON ch.channel_id = c.channel_id
  LEFT JOIN results r  ON r.campaign_id = c.campaign_id
 WHERE c.campaign_name = 'Fall Newsletter Email'
 GROUP BY c.campaign_id, ch.channel_name, c.start_date, c.end_date, c.roi_goal;
```

**Influencer Promo Social**

```sql
SELECT c.campaign_id, ch.channel_name, c.start_date, c.end_date, c.roi_goal,
       SUM(r.spend)       AS total_spend,
       SUM(r.revenue)     AS total_revenue,
       SUM(r.leads)       AS total_leads,
       SUM(r.impressions) AS total_impressions,
       SUM(r.clicks)      AS total_clicks,
       ROUND((SUM(r.revenue) - SUM(r.spend)) / NULLIF(SUM(r.spend), 0) * 100, 1)
                          AS roi_percent
  FROM campaigns c
  JOIN channels ch     ON ch.channel_id = c.channel_id
  LEFT JOIN results r  ON r.campaign_id = c.campaign_id
 WHERE c.campaign_name = 'Influencer Promo Social'
 GROUP BY c.campaign_id, ch.channel_name, c.start_date, c.end_date, c.roi_goal;
```

**Retargeting Display**

```sql
SELECT c.campaign_id, ch.channel_name, c.start_date, c.end_date, c.roi_goal,
       SUM(r.spend)       AS total_spend,
       SUM(r.revenue)     AS total_revenue,
       SUM(r.leads)       AS total_leads,
       SUM(r.impressions) AS total_impressions,
       SUM(r.clicks)      AS total_clicks,
       ROUND((SUM(r.revenue) - SUM(r.spend)) / NULLIF(SUM(r.spend), 0) * 100, 1)
                          AS roi_percent
  FROM campaigns c
  JOIN channels ch     ON ch.channel_id = c.channel_id
  LEFT JOIN results r  ON r.campaign_id = c.campaign_id
 WHERE c.campaign_name = 'Retargeting Display'
 GROUP BY c.campaign_id, ch.channel_name, c.start_date, c.end_date, c.roi_goal;
```

- The row counts came back as 240 results and 8 campaigns, so the clean CSV was loaded and nothing was emptied.
- All 8 queries matched the expected figures.







