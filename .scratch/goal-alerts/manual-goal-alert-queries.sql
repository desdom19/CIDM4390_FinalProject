-- Manual Goal Alert checks for PBI 10 (issue #20), ticket 04.
-- Run against the REAL database, campaign_analytics, by the developer only.
--
-- Every statement in this file is a read-only SELECT. It holds no UPDATE and
-- no DELETE: the six Goals are set only through the app's Set ROI Goal form,
-- and the cleanup SQL lives commented out in verification-report-manual.md.
--
-- Each Campaign has its own SELECT, deliberately NOT the app's query in
-- CampaignService or its Goal Alert module, so a mistake there can't hide
-- itself here. Each SELECT gives:
--   campaign_id          the ID in /Campaigns/Details/{id} and /Campaigns/SetRoiGoal/{id}
--   roi_goal             the stored ratio (e.g. 1.500, -0.100, 0.753), NULL when no Goal
--   goal_percent         roi_goal x 100, rounded to one decimal
--   roi_percent          (revenue - spend) / spend x 100, rounded to one decimal;
--                        NULL when total spend is 0
--   expected_goal_alert  the Goal Alert the page should show, worked out from the two
--                        rounded percentages, in the spec's order: No goal set, then
--                        Zero spend, then On target / Above goal / Below goal.
--
-- MySQL's ROUND on a DECIMAL rounds half away from zero, as the page does.

USE campaign_analytics;

-- ---------------------------------------------------------------------------
-- Read-only row counts. The clean sample CSV holds 240 Daily Results and
-- 8 Campaigns. If these differ, stop: re-importing needs separate approval.
-- ---------------------------------------------------------------------------
SELECT COUNT(*) AS daily_result_count FROM results;
SELECT COUNT(*) AS campaign_count     FROM campaigns;

-- ---------------------------------------------------------------------------
-- One SELECT per Campaign, A to Z. Expected once the six Goals are set:
--
--   Campaign                    roi_goal  goal %  ROI %   Goal Alert
--   Awareness Banner Display    -0.100    -10.0   -33.1   Below goal by 23.1 points
--   Back to School Social        1.000    100.0    72.3   Below goal by 27.7 points
--   Brand Keywords Search        1.500    150.0   196.8   Above goal by 46.8 points
--   Cart Reminder Email          NULL      NULL   245.7   No goal set
--   Competitor Keywords Search   0.753     75.3    75.3   On target
--   Fall Newsletter Email        NULL      NULL    93.9   No goal set
--   Influencer Promo Social      0.000      0.0   -21.3   Below goal by 21.3 points
--   Retargeting Display          1.000    100.0   152.9   Above goal by 52.9 points
--
-- Before the Goals are set, every roi_goal is NULL and every alert is "No goal set".
-- ---------------------------------------------------------------------------

-- Awareness Banner Display
SELECT campaign_id, campaign_name, roi_goal, goal_percent, roi_percent,
       CASE
         WHEN roi_goal IS NULL           THEN 'No goal set'
         WHEN roi_percent IS NULL        THEN 'Zero spend'
         WHEN roi_percent = goal_percent THEN 'On target'
         WHEN roi_percent > goal_percent
           THEN CONCAT('Above goal by ', FORMAT(roi_percent - goal_percent, 1), ' points')
         ELSE CONCAT('Below goal by ', FORMAT(goal_percent - roi_percent, 1), ' points')
       END AS expected_goal_alert
  FROM (SELECT c.campaign_id, c.campaign_name, c.roi_goal,
               ROUND(c.roi_goal * 100, 1) AS goal_percent,
               ROUND((SUM(r.revenue) - SUM(r.spend)) / NULLIF(SUM(r.spend), 0) * 100, 1) AS roi_percent
          FROM campaigns c
          LEFT JOIN results r ON r.campaign_id = c.campaign_id
         WHERE c.campaign_name = 'Awareness Banner Display'
         GROUP BY c.campaign_id, c.campaign_name, c.roi_goal) AS campaign_roi;

-- Back to School Social
SELECT campaign_id, campaign_name, roi_goal, goal_percent, roi_percent,
       CASE
         WHEN roi_goal IS NULL           THEN 'No goal set'
         WHEN roi_percent IS NULL        THEN 'Zero spend'
         WHEN roi_percent = goal_percent THEN 'On target'
         WHEN roi_percent > goal_percent
           THEN CONCAT('Above goal by ', FORMAT(roi_percent - goal_percent, 1), ' points')
         ELSE CONCAT('Below goal by ', FORMAT(goal_percent - roi_percent, 1), ' points')
       END AS expected_goal_alert
  FROM (SELECT c.campaign_id, c.campaign_name, c.roi_goal,
               ROUND(c.roi_goal * 100, 1) AS goal_percent,
               ROUND((SUM(r.revenue) - SUM(r.spend)) / NULLIF(SUM(r.spend), 0) * 100, 1) AS roi_percent
          FROM campaigns c
          LEFT JOIN results r ON r.campaign_id = c.campaign_id
         WHERE c.campaign_name = 'Back to School Social'
         GROUP BY c.campaign_id, c.campaign_name, c.roi_goal) AS campaign_roi;

-- Brand Keywords Search
SELECT campaign_id, campaign_name, roi_goal, goal_percent, roi_percent,
       CASE
         WHEN roi_goal IS NULL           THEN 'No goal set'
         WHEN roi_percent IS NULL        THEN 'Zero spend'
         WHEN roi_percent = goal_percent THEN 'On target'
         WHEN roi_percent > goal_percent
           THEN CONCAT('Above goal by ', FORMAT(roi_percent - goal_percent, 1), ' points')
         ELSE CONCAT('Below goal by ', FORMAT(goal_percent - roi_percent, 1), ' points')
       END AS expected_goal_alert
  FROM (SELECT c.campaign_id, c.campaign_name, c.roi_goal,
               ROUND(c.roi_goal * 100, 1) AS goal_percent,
               ROUND((SUM(r.revenue) - SUM(r.spend)) / NULLIF(SUM(r.spend), 0) * 100, 1) AS roi_percent
          FROM campaigns c
          LEFT JOIN results r ON r.campaign_id = c.campaign_id
         WHERE c.campaign_name = 'Brand Keywords Search'
         GROUP BY c.campaign_id, c.campaign_name, c.roi_goal) AS campaign_roi;

-- Cart Reminder Email
SELECT campaign_id, campaign_name, roi_goal, goal_percent, roi_percent,
       CASE
         WHEN roi_goal IS NULL           THEN 'No goal set'
         WHEN roi_percent IS NULL        THEN 'Zero spend'
         WHEN roi_percent = goal_percent THEN 'On target'
         WHEN roi_percent > goal_percent
           THEN CONCAT('Above goal by ', FORMAT(roi_percent - goal_percent, 1), ' points')
         ELSE CONCAT('Below goal by ', FORMAT(goal_percent - roi_percent, 1), ' points')
       END AS expected_goal_alert
  FROM (SELECT c.campaign_id, c.campaign_name, c.roi_goal,
               ROUND(c.roi_goal * 100, 1) AS goal_percent,
               ROUND((SUM(r.revenue) - SUM(r.spend)) / NULLIF(SUM(r.spend), 0) * 100, 1) AS roi_percent
          FROM campaigns c
          LEFT JOIN results r ON r.campaign_id = c.campaign_id
         WHERE c.campaign_name = 'Cart Reminder Email'
         GROUP BY c.campaign_id, c.campaign_name, c.roi_goal) AS campaign_roi;

-- Competitor Keywords Search
SELECT campaign_id, campaign_name, roi_goal, goal_percent, roi_percent,
       CASE
         WHEN roi_goal IS NULL           THEN 'No goal set'
         WHEN roi_percent IS NULL        THEN 'Zero spend'
         WHEN roi_percent = goal_percent THEN 'On target'
         WHEN roi_percent > goal_percent
           THEN CONCAT('Above goal by ', FORMAT(roi_percent - goal_percent, 1), ' points')
         ELSE CONCAT('Below goal by ', FORMAT(goal_percent - roi_percent, 1), ' points')
       END AS expected_goal_alert
  FROM (SELECT c.campaign_id, c.campaign_name, c.roi_goal,
               ROUND(c.roi_goal * 100, 1) AS goal_percent,
               ROUND((SUM(r.revenue) - SUM(r.spend)) / NULLIF(SUM(r.spend), 0) * 100, 1) AS roi_percent
          FROM campaigns c
          LEFT JOIN results r ON r.campaign_id = c.campaign_id
         WHERE c.campaign_name = 'Competitor Keywords Search'
         GROUP BY c.campaign_id, c.campaign_name, c.roi_goal) AS campaign_roi;

-- Fall Newsletter Email
SELECT campaign_id, campaign_name, roi_goal, goal_percent, roi_percent,
       CASE
         WHEN roi_goal IS NULL           THEN 'No goal set'
         WHEN roi_percent IS NULL        THEN 'Zero spend'
         WHEN roi_percent = goal_percent THEN 'On target'
         WHEN roi_percent > goal_percent
           THEN CONCAT('Above goal by ', FORMAT(roi_percent - goal_percent, 1), ' points')
         ELSE CONCAT('Below goal by ', FORMAT(goal_percent - roi_percent, 1), ' points')
       END AS expected_goal_alert
  FROM (SELECT c.campaign_id, c.campaign_name, c.roi_goal,
               ROUND(c.roi_goal * 100, 1) AS goal_percent,
               ROUND((SUM(r.revenue) - SUM(r.spend)) / NULLIF(SUM(r.spend), 0) * 100, 1) AS roi_percent
          FROM campaigns c
          LEFT JOIN results r ON r.campaign_id = c.campaign_id
         WHERE c.campaign_name = 'Fall Newsletter Email'
         GROUP BY c.campaign_id, c.campaign_name, c.roi_goal) AS campaign_roi;

-- Influencer Promo Social
SELECT campaign_id, campaign_name, roi_goal, goal_percent, roi_percent,
       CASE
         WHEN roi_goal IS NULL           THEN 'No goal set'
         WHEN roi_percent IS NULL        THEN 'Zero spend'
         WHEN roi_percent = goal_percent THEN 'On target'
         WHEN roi_percent > goal_percent
           THEN CONCAT('Above goal by ', FORMAT(roi_percent - goal_percent, 1), ' points')
         ELSE CONCAT('Below goal by ', FORMAT(goal_percent - roi_percent, 1), ' points')
       END AS expected_goal_alert
  FROM (SELECT c.campaign_id, c.campaign_name, c.roi_goal,
               ROUND(c.roi_goal * 100, 1) AS goal_percent,
               ROUND((SUM(r.revenue) - SUM(r.spend)) / NULLIF(SUM(r.spend), 0) * 100, 1) AS roi_percent
          FROM campaigns c
          LEFT JOIN results r ON r.campaign_id = c.campaign_id
         WHERE c.campaign_name = 'Influencer Promo Social'
         GROUP BY c.campaign_id, c.campaign_name, c.roi_goal) AS campaign_roi;

-- Retargeting Display
SELECT campaign_id, campaign_name, roi_goal, goal_percent, roi_percent,
       CASE
         WHEN roi_goal IS NULL           THEN 'No goal set'
         WHEN roi_percent IS NULL        THEN 'Zero spend'
         WHEN roi_percent = goal_percent THEN 'On target'
         WHEN roi_percent > goal_percent
           THEN CONCAT('Above goal by ', FORMAT(roi_percent - goal_percent, 1), ' points')
         ELSE CONCAT('Below goal by ', FORMAT(goal_percent - roi_percent, 1), ' points')
       END AS expected_goal_alert
  FROM (SELECT c.campaign_id, c.campaign_name, c.roi_goal,
               ROUND(c.roi_goal * 100, 1) AS goal_percent,
               ROUND((SUM(r.revenue) - SUM(r.spend)) / NULLIF(SUM(r.spend), 0) * 100, 1) AS roi_percent
          FROM campaigns c
          LEFT JOIN results r ON r.campaign_id = c.campaign_id
         WHERE c.campaign_name = 'Retargeting Display'
         GROUP BY c.campaign_id, c.campaign_name, c.roi_goal) AS campaign_roi;
