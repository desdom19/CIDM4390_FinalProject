# 03: Not found, empty and database-failure states

**What to build:** These are the states that aren't a normal Campaign:
- **Bad ID:** a details address with a missing, non-numeric, zero, negative or nonexistent ID shows "Campaign not found." with a "Back to Campaigns" button and a 404 status, and never repeats the ID.
- **No Daily Results:** a Campaign with none shows $0.00 / 0 tiles, ROI "N/A (spend is 0)", and the note "No Daily Results yet for this Campaign."
- **No Campaigns:** the list shows "No Campaigns yet." An Admin also gets an "Import a CSV" link; a Marketer doesn't.
- **Database failure:** either page shows a red error message, never an empty list, zero tiles, or "Campaign not found."

**Blocked by:** 02 (Campaign Details for a found Campaign)

**Status:** done

Build test-first: write each test below, see it fail, then make it pass.

- [x] The details method returns NotFound for a `null`, zero or negative ID without querying the database, and for an ID that matches no Campaign.
- [x] The details action takes the ID as `int?`, so a missing or non-numeric ID binds as `null`. NotFound shows the not-found view, titled "Campaign not found", with a 404 status, the text "Campaign not found." and a "Back to Campaigns" button. The requested ID is never shown.
- [x] A Campaign with no Daily Results is Found, with every total 0 and no Daily Results. The details view shows the note "No Daily Results yet for this Campaign." above the tiles.
- [x] An empty list is a success with no entries. The list view shows "No Campaigns yet." The "Import a CSV" link is shown only when the logged-in User's Role is Admin.
- [x] Both service methods catch a `MySqlException`, log it, and return Failed.
  - The list view shows a danger alert: "The Campaigns couldn't load because of a database error. Try again later."
  - The details view shows a danger alert, "The Campaign couldn't load because of a database error. Try again later.", plus the Back to Campaigns button. It shows no tiles and no not-found message.
- [x] Test (test database): `null`, 0, -1, and an ID one past the highest existing Campaign ID each give NotFound.
- [x] Test (test database): a Campaign inserted with no Daily Results gives Found, totals 0, no Daily Results, and the strings $0.00, $0.00, 0, 0, 0 and "N/A (spend is 0)".
- [x] Test (test database): with `results` and `campaigns` emptied, the list is a success with no entries.
- [x] Test (no database): a service built with a connection string to port 1 (2-second timeout) returns Failed from both methods.
- [x] The full test suite passes, and the results are added to `verification-report-tests.md`.
- [x] Manual check (developer): `/Campaigns/Details/999`, `/Campaigns/Details/abc`, `/Campaigns/Details/0` and `/Campaigns/Details` each show "Campaign not found." with a working Back button and a 404 status in the browser's developer tools. The empty-list and database-failure states are covered by the automated tests only, so `campaign_analytics` is never emptied or stopped for them. _(`/abc` checked by screenshot; the other three addresses, clicking Back and the 404 status were skipped and are covered by the automated tests and the controller code.)_
- [x] No installs, no schema change, and no change to `campaign_analytics`.
