-- Widens campaigns.roi_goal from DECIMAL(6,2) to DECIMAL(7,3) in campaign_analytics and
-- campaign_analytics_test, so a one-decimal percentage Goal is stored exactly (75.3% -> 0.753).
-- Approved by the developer on 2026-11-30 (goal-alerts ticket 01). Run as root, in PowerShell:
--   Get-Content .scratch\goal-alerts\alter-roi-goal-decimal-7-3.sql | & "C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe" -u root -p -t
-- or open it in MySQL Workbench and run it all.

-- 1. Before: the type, and how many Campaigns already have a Goal. Both counts should be 0.
SELECT TABLE_SCHEMA, COLUMN_TYPE, NUMERIC_SCALE, IS_NULLABLE
  FROM information_schema.COLUMNS
 WHERE TABLE_SCHEMA IN ('campaign_analytics', 'campaign_analytics_test')
   AND TABLE_NAME = 'campaigns'
   AND COLUMN_NAME = 'roi_goal';

SELECT 'campaign_analytics' AS db, COUNT(roi_goal) AS goals_set FROM campaign_analytics.campaigns
UNION ALL
SELECT 'campaign_analytics_test', COUNT(roi_goal) FROM campaign_analytics_test.campaigns;

-- 2. Safety stop: if any Campaign in either database has a Goal, this statement fails on purpose
--    ("Subquery returns more than 1 row"). The command-line client then stops before the ALTERs.
--    In Workbench, check that this statement succeeded before going on.
SELECT IF(
    (SELECT COUNT(roi_goal) FROM campaign_analytics.campaigns)
  + (SELECT COUNT(roi_goal) FROM campaign_analytics_test.campaigns) = 0,
    'OK: no Goals set, safe to widen',
    (SELECT 1 UNION ALL SELECT 2)) AS safety_check;

-- 3. The change. Only the column's type changes; it stays nullable, and every NULL stays NULL.
ALTER TABLE campaign_analytics.campaigns      MODIFY roi_goal DECIMAL(7,3) NULL;
ALTER TABLE campaign_analytics_test.campaigns MODIFY roi_goal DECIMAL(7,3) NULL;

-- 4. After: both should say decimal(7,3), NUMERIC_SCALE 3, IS_NULLABLE YES; goals_set still 0.
SELECT TABLE_SCHEMA, COLUMN_TYPE, NUMERIC_SCALE, IS_NULLABLE
  FROM information_schema.COLUMNS
 WHERE TABLE_SCHEMA IN ('campaign_analytics', 'campaign_analytics_test')
   AND TABLE_NAME = 'campaigns'
   AND COLUMN_NAME = 'roi_goal';

SELECT 'campaign_analytics' AS db, COUNT(roi_goal) AS goals_set FROM campaign_analytics.campaigns
UNION ALL
SELECT 'campaign_analytics_test', COUNT(roi_goal) FROM campaign_analytics_test.campaigns;
