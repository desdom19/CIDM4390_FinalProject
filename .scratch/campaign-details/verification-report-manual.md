# Verification report: manual Campaign List and Campaign Details check

- Date: 2026-11-29
- Database: `campaign_analytics` (the real database, read only; only the developer touched it)
- Checked by: the developer, in the running app and with the per-Campaign queries (`manual-campaign-queries.sql`)
- Ticket: `.scratch/campaign-details/issues/04-final-manual-check.md`

Filled in by the agent from the figures and screenshots the developer gave.

## Row counts

| Check | Expected (clean file only) | Actual | Result |
|---|---|---|---|
| `SELECT COUNT(*) FROM results` | 240 | 240 | match |
| `SELECT COUNT(*) FROM campaigns` | 8 | 8 | match |

The clean sample CSV was already loaded, so `results` and `campaigns` were not emptied and nothing was re-imported.

## Manual queries against the expected figures

The developer ran one SELECT per Campaign and reported that every figure matches. Every Campaign is dated 2026-09-01 to 2026-09-30 and has no ROI Goal (`roi_goal` is NULL).

| Campaign | Channel | Spend | Revenue | Leads | Impressions | Clicks | ROI % | Result |
|---|---|---|---|---|---|---|---|---|
| Awareness Banner Display | display | 5829.42 | 3898.44 | 65 | 1874633 | 3416 | -33.1 | match |
| Back to School Social | social | 6769.47 | 11664.35 | 234 | 753383 | 7410 | 72.3 | match |
| Brand Keywords Search | search | 8509.33 | 25259.79 | 565 | 143179 | 7958 | 196.8 | match |
| Cart Reminder Email | email | 1158.94 | 4006.47 | 132 | 46525 | 2051 | 245.7 | match |
| Competitor Keywords Search | search | 9942.47 | 17431.79 | 233 | 141387 | 4212 | 75.3 | match |
| Fall Newsletter Email | email | 1716.25 | 3327.36 | 110 | 86001 | 2519 | 93.9 | match |
| Influencer Promo Social | social | 6980.82 | 5490.88 | 107 | 507112 | 4135 | -21.3 | match |
| Retargeting Display | display | 4349.43 | 10999.23 | 184 | 1442963 | 6181 | 152.9 | match |

## Campaign List, as the Marketer

| Check | Expected | Seen | Result |
|---|---|---|---|
| Campaigns link opens the Campaign List | yes | yes (`/Campaigns`, "Logged in as marketer") | match |
| Order | Awareness Banner Display, Back to School Social, Brand Keywords Search, Cart Reminder Email, Competitor Keywords Search, Fall Newsletter Email, Influencer Promo Social, Retargeting Display | same order | match |
| Each Campaign's dates | Sep 1, 2026 – Sep 30, 2026 | Sep 1, 2026 – Sep 30, 2026 on all 8 | match |
| Each Campaign has a View details button | yes | yes, all 8 | match |

![Campaign List as the Marketer](images/MarketerViewCampaigns.png)

## Campaign Details pages, against the queries

Two Campaign Details pages were checked by screenshot, one per Role. Expected details line: the Channel, "Sep 1, 2026 – Sep 30, 2026", "ROI Goal: Not set".

| Campaign | Address and Role | Expected details line and tiles (Spend, Revenue, Leads, Impressions, Clicks, ROI) | Seen | Result | Screenshot |
|---|---|---|---|---|---|
| Brand Keywords Search | `/Campaigns/Details/59`, Marketer | Search · Sep 1, 2026 – Sep 30, 2026 · ROI Goal: Not set · $8,509.33 · $25,259.79 · 565 · 143,179 · 7,958 · 196.8% | same | match | `images/MarketerViewCampaignDetails.png` |
| Awareness Banner Display | `/Campaigns/Details/57`, Admin | Display · Sep 1, 2026 – Sep 30, 2026 · ROI Goal: Not set · $5,829.42 · $3,898.44 · 65 · 1,874,633 · 3,416 · -33.1% | same | match | `images/AdminViewCampaignDetails.png` |

Both pages show the Back to Campaigns button.

![Brand Keywords Search as the Marketer](images/MarketerViewCampaignDetails.png)

![Awareness Banner Display as the Admin](images/AdminViewCampaignDetails.png)

## As the Admin

| Check | Expected | Seen | Result |
|---|---|---|---|
| Campaign List opens | yes | yes, same 8 Campaigns A→Z with the same dates | match |
| A Campaign Details page opens | yes | yes, Awareness Banner Display with all six tiles | match |

![Campaign List as the Admin](images/AdminViewCampaigns.png)

The Admin's Campaign Details screenshot is shown in the section above.

## Bad Campaign IDs

| Address | Expected | Seen | Result | Screenshot |
|---|---|---|---|---|
| `/Campaigns/Details/abc` | "Campaign not found." with a Back to Campaigns button | "Campaign not found." with a Back to Campaigns button (as the Admin) | match | below |

![Campaign not found for /Campaigns/Details/abc](images/BadAddressExample.png)

## Logged out

| Address | Expected | Seen | Result | Screenshot |
|---|---|---|---|---|
| `/Campaigns` | goes to the login page | `/Account/Login?ReturnUrl=%2FCampaigns` | match | below |

![Logged out, /Campaigns goes to the login page](images/LoggedOutViewCampaigns.png)

## Not checked here

Skipped by the developer in the manual check:

- The Campaign Details pages of the other six Campaigns (Back to School Social, Cart Reminder Email, Competitor Keywords Search, Fall Newsletter Email, Influencer Promo Social, Retargeting Display). Their figures were checked by the manual queries above and by the automated tests in `verification-report-tests.md`.
- Clicking Back to Campaigns to return to the list.
- `/Campaigns/Details/999`, `/Campaigns/Details/0` and the bare `/Campaigns/Details`. These cases (an ID past the highest, 0, and no ID) are covered by the automated tests.
- The 404 status code on the not-found page: a page screenshot can't show it. `CampaignsController` sets it (`StatusCodes.Status404NotFound`).
- Opening a Campaign Details address while logged out. The automated test checks that every Campaigns action needs a logged-in User.

The empty Campaign List, the "no Daily Results" note, the ROI N/A case and the database-error messages are covered only by the automated tests in `verification-report-tests.md`. No made-up rows went into the real database, and it was never emptied.
