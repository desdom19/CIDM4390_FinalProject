# Campaign Performance Analytics

A web app that shows how marketing campaigns perform. Import campaign data
from a CSV file, see spend, revenue and ROI on a dashboard, and get alerts
when a campaign is above or below its ROI goal.

## Features
- CSV import with row-by-row validation (admin only, files up to 5 MB)
- Dashboard with KPI tiles and an ROI-by-channel bar chart
- Campaigns list and campaign detail pages
- Goal alerts: Below goal, Above goal, On target, No goal set, Zero spend
- Login and logout, with admin and marketer roles (sessions end after 30 minutes idle)

## Tech stack
- ASP.NET Core MVC (.NET 10), C#
- MySQL 8.0 with MySqlConnector 3.0 (plain SQL, no ORM)
- CsvHelper for CSV parsing
- Cookie authentication with hashed passwords (see [ADR 0001](docs/adr/0001-cookie-auth-over-identity.md))
- Bootstrap 5.3
- xUnit tests

## Repository layout
| Folder / file | What it holds |
|---|---|
| `CampaignPerformanceAnalytics/` | The web app (controllers, services, views) |
| `CampaignPerformanceAnalytics.Tests/` | xUnit tests, run against the test database |
| `database/` | SQL script that creates the app database |
| `sample-data/` | Sample CSV files: one clean, one with errors |
| `docs/adr/` | Architecture decision records |
| `.scratch/` | Specs, issues, SQL scripts and verification reports for each PBI |
| `*-notes.md`, `*-flow.md` | Knowledge artifacts (listed below) |

## Getting started

### Prerequisites
- .NET 10 SDK
- MySQL 8.0, running on `localhost:3306`

### 1. Create the databases
The app uses two databases:
- `campaign_analytics`: the app database
- `campaign_analytics_test`: the test database, used only by `dotnet test`

First, replace `CHANGE_PASS` in `database/create-app-database.sql` with your
own password for the app's MySQL login. Don't commit that change.

Then run these scripts as root, in this order, from the repo root:
```powershell
$mysql = "C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe"
Get-Content database\create-app-database.sql | & $mysql -u root -p
Get-Content .scratch\csv-import\setup-test-database.sql | & $mysql -u root -p
Get-Content .scratch\login-logout\create-users-table.sql | & $mysql -u root -p
Get-Content .scratch\goal-alerts\alter-roi-goal-decimal-7-3.sql | & $mysql -u root -p -t
```
| Script | What it does |
|---|---|
| `create-app-database.sql` | Creates `campaign_analytics` with its tables, the four channels and the `campaign_app_user` login |
| `setup-test-database.sql` | Copies the app database's tables into `campaign_analytics_test` and seeds the same four channels |
| `create-users-table.sql` | Adds the `users` table to both databases |
| `alter-roi-goal-decimal-7-3.sql` | Widens `roi_goal` to `DECIMAL(7,3)` in both databases |

You can also open each script in MySQL Workbench and run it.

### 2. Set the secrets
Secrets are stored with .NET User Secrets, not in the repo. Run these from
the repo root.

App:
```powershell
cd CampaignPerformanceAnalytics
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=campaign_analytics;User ID=campaign_app_user;Password=<your password>"
dotnet user-secrets set "Seed:AdminPassword" "<choose a password>"
dotnet user-secrets set "Seed:MarketerPassword" "<choose a password>"
cd ..
```

Tests:
```powershell
dotnet user-secrets set "ConnectionStrings:TestConnection" "Server=localhost;Port=3306;Database=campaign_analytics_test;User ID=campaign_app_user;Password=<your password>" --project CampaignPerformanceAnalytics.Tests
```
In both connection strings, use the password you put in place of `CHANGE_PASS`
in step 1. Never commit your passwords.

### 3. Run
```powershell
dotnet run --project CampaignPerformanceAnalytics
```
Open the URL shown in the terminal (`http://localhost:5085` by default). The
terminal should print `Connected successfully! Authenticated as: campaign_app_user@localhost`.

On startup the app adds two accounts if they are missing, using the seed
passwords from step 2:

| Username | Role |
|---|---|
| `admin` | Admin |
| `marketer` | Marketer |

The app never changes an existing account. If an account is missing and its
seed password isn't set, startup stops and names the missing key.

### 4. Test
```powershell
dotnet test CampaignPerformanceAnalytics.Tests
```
Tests use the separate `campaign_analytics_test` database. As a guard, every
test fails unless the `TestConnection` string names exactly
`campaign_analytics_test`, so the tests can never touch the app database.
Tests empty and refill that database's tables, and they run one at a time.

## Using the app
| Page | Logged out | Marketer | Admin |
|---|---|---|---|
| Home | ✅ | ✅ | ✅ |
| Dashboard | ❌ | ✅ | ✅ |
| Campaigns and Campaign Details | ❌ | ✅ | ✅ |
| Import CSV | ❌ | ❌ | ✅ |
| Set ROI Goal | ❌ | ❌ | ✅ |

Full table: [role-page-access-table.md](role-page-access-table.md).

### CSV format
One header row, then one row per campaign per day:
```
campaign_name,channel,date,spend,impressions,clicks,leads,revenue
Awareness Banner Display,display,2026-09-01,220.79,67637,126,4,258.22
```
- `channel` is one of `display`, `email`, `search`, `social`
- `date` is `YYYY-MM-DD`
- `spend` and `revenue` are plain decimals, no `$` or commas
- `impressions`, `clicks` and `leads` are whole numbers

Sample files:
- [sample-data/campaign_results_clean.csv](sample-data/campaign_results_clean.csv): imports with no errors
- [sample-data/campaign_results_errors.csv](sample-data/campaign_results_errors.csv): has bad rows, to see validation

## How it works
Controller → service → SQL → view. Each controller calls a service, the
service runs plain SQL through MySqlConnector, and the controller passes the
result to a Razor view.

```mermaid
flowchart LR
    Browser --> Controller --> Service --> MySQL[(MySQL)]
    Service --> Controller --> View --> Browser
```

ROI is always computed from totals, (revenue − spend) ÷ spend, never as an
average of campaign ROIs.

Diagrams for each feature:
- [Data schema (ER diagram)](data-schema-notes.md)
- [Login and logout flow](login-logout-flow.md)
- [ROI-by-channel data flow](roi-by-channel-data-flow.md)
- [Campaign pages](campaign-pages-notes.md)
- [Goal alerts](goal-alerts-notes.md)

## Project documents
- [GLOSSARY.md](GLOSSARY.md)
- [Architecture decisions](docs/adr/)
- Knowledge artifacts:
  - [setup-notes.md](setup-notes.md)
  - [data-schema-notes.md](data-schema-notes.md)
  - [csv-import-notes.md](csv-import-notes.md)
  - [dashboard-tiles-creation-notes.md](dashboard-tiles-creation-notes.md)
  - [roi-by-channel-data-flow.md](roi-by-channel-data-flow.md)
  - [core-authentication-and-hashing-notes.md](core-authentication-and-hashing-notes.md)
  - [login-logout-flow.md](login-logout-flow.md)
  - [role-page-access-table.md](role-page-access-table.md)
  - [campaign-pages-notes.md](campaign-pages-notes.md)
  - [goal-alerts-notes.md](goal-alerts-notes.md)
