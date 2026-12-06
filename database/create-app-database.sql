-- Creates the campaign_analytics database from scratch: the channels, campaigns
-- and results tables, the four Channels, and the campaign_app_user login.
-- Run as root (MySQL Workbench, or in PowerShell from the repo root:
--   Get-Content database\create-app-database.sql | & "C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe" -u root -p -t
-- ). Safe to run again: nothing that already exists is changed.
--
-- Run this first. Then run, in this order:
--   .scratch\csv-import\setup-test-database.sql      (copies these tables into campaign_analytics_test)
--   .scratch\login-logout\create-users-table.sql     (adds the users table)
--   .scratch\goal-alerts\alter-roi-goal-decimal-7-3.sql (widens roi_goal to DECIMAL(7,3))
--
-- Replace CHANGE_PASS with your own password, here and in the connection string
-- in User Secrets. Never commit the real password.

CREATE DATABASE IF NOT EXISTS campaign_analytics;

-- The default collation ignores case, so the import matches "Search" to "search"
-- and "summer sale" to "Summer Sale".

CREATE TABLE IF NOT EXISTS campaign_analytics.channels (
    channel_id   INT AUTO_INCREMENT PRIMARY KEY,
    channel_name VARCHAR(50) NOT NULL
);

-- roi_goal starts as DECIMAL(6,2) and must allow NULL: an import never sets a Goal.
-- alter-roi-goal-decimal-7-3.sql widens it afterward.
CREATE TABLE IF NOT EXISTS campaign_analytics.campaigns (
    campaign_id   INT AUTO_INCREMENT PRIMARY KEY,
    campaign_name VARCHAR(100) NOT NULL,
    start_date    DATE NOT NULL,
    end_date      DATE NOT NULL,
    roi_goal      DECIMAL(6,2) NULL,
    channel_id    INT NOT NULL,
    FOREIGN KEY (channel_id) REFERENCES campaign_analytics.channels (channel_id)
);

CREATE TABLE IF NOT EXISTS campaign_analytics.results (
    result_id   INT AUTO_INCREMENT PRIMARY KEY,
    result_date DATE NOT NULL,
    spend       DECIMAL(10,2) NOT NULL,
    impressions INT NOT NULL,
    clicks      INT NOT NULL,
    leads       INT NOT NULL,
    revenue     DECIMAL(10,2) NOT NULL,
    campaign_id INT NOT NULL,
    FOREIGN KEY (campaign_id) REFERENCES campaign_analytics.campaigns (campaign_id)
);

-- The four Channels, lowercase, matching the CSV's channel values.
-- Each is added only if it isn't there yet.
INSERT INTO campaign_analytics.channels (channel_name)
SELECT name FROM (
    SELECT 'display' AS name
    UNION ALL SELECT 'email'
    UNION ALL SELECT 'search'
    UNION ALL SELECT 'social'
) AS seed
WHERE NOT EXISTS (
    SELECT 1 FROM campaign_analytics.channels c WHERE c.channel_name = seed.name
);

-- The app's login. It reads, imports (INSERT) and sets ROI Goals (UPDATE);
-- it never deletes, creates or changes tables.
CREATE USER IF NOT EXISTS 'campaign_app_user'@'localhost' IDENTIFIED BY 'CHANGE_PASS';

GRANT SELECT, INSERT, UPDATE
    ON campaign_analytics.* TO 'campaign_app_user'@'localhost';

-- Checks: three tables, four Channels, roi_goal IS_NULLABLE = YES, and the grant.
SHOW TABLES FROM campaign_analytics;
SELECT * FROM campaign_analytics.channels;
SELECT COLUMN_NAME, COLUMN_TYPE, IS_NULLABLE
  FROM information_schema.COLUMNS
 WHERE TABLE_SCHEMA = 'campaign_analytics'
   AND TABLE_NAME = 'campaigns'
   AND COLUMN_NAME = 'roi_goal';
SHOW GRANTS FOR 'campaign_app_user'@'localhost';
