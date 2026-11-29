# PBI 8: Role-Based Page Restrictions

Status: ready-for-agent
Branch: 16-pbi-8-feature-role-based-page-restrictions
Issue: #16

## Problem Statement

Any logged-in User can import campaign data, whatever their Role. A Marketer who only means to look at the Dashboard can open the Import CSV page and import a CSV, which adds Daily Results and Campaigns that everyone then sees. Nothing stops the data behind the Dashboard from being changed by mistake. Only Admins should be able to import campaign data. Marketers should be able to view the Dashboard and nothing more.

## Solution

Access to the two protected pages now depends on the logged-in User's Role.
- **Admin:** can open the Dashboard and the Import CSV page, and can import a CSV as before.
- **Marketer:** can open the Dashboard only.
- **Marketer opening Import CSV:** whether by the nav bar link or by typing the address, the Marketer is sent to an Access Denied page. It shows a box with the message "This page requires the Admin Role. Log in as an authorized User or ask your team Admin to upgrade your Role." and a "Return to Dashboard" button that takes them to the Dashboard.
- **Marketer submitting an import:** an import sent by a Marketer, even one sent without the form, is refused the same way, and no Daily Results are added.
- **Logged-out visitors:** nothing changes. Opening the Dashboard or Import CSV page still goes to the login page. Home and Privacy stay open to everyone.

## User Stories

1. As an Admin, I want to open the Dashboard page when logged in, so that I can see campaign performance.
2. As an Admin, I want to open the Import CSV page when logged in, so that I can bring in new campaign data.
3. As an Admin, I want to import a CSV from the Import CSV page exactly as before, so that the import results, errors and rejected rows still work the way I know.
4. As an Admin, I want to be the only kind of User who can import campaign data, so that the data behind the Dashboard doesn't change by accident.
5. As a Marketer, I want to open the Dashboard page when logged in, so that I can see campaign performance.
6. As a Marketer, I want the Import CSV link to stay in the nav bar, so that the nav bar looks the same for every User.
7. As a Marketer, I want to see a box saying "This page requires the Admin Role. Log in as an authorized User or ask your team Admin to upgrade your Role." when I follow the Import CSV link, so that I know why I can't import and what to do about it.
8. As a Marketer, I want to see the same box when I type the Import CSV page's address directly, so that there is no way around the restriction.
9. As a Marketer, I want a "Return to Dashboard" button in the box, so that I can get back to my work in one click.
10. As a Marketer, I want "Return to Dashboard" to land me on the Dashboard page, so that I see campaign performance straight away.
11. As a Marketer, I want the box to be clearly styled as an error, so that I don't mistake it for an empty Import CSV page.
12. As a Marketer, I want the browser tab to say "Access denied", so that I can tell what the page is from the tab.
13. As the team, I want an import sent by a Marketer to be refused even if it doesn't come from the form, so that no Daily Results can be added by a Marketer at all.
14. As the team, I want the refusal to answer with a "403 Forbidden" status, so that a refused request shows up as a refusal in the browser's developer tools and logs.
15. As a logged-out visitor, I want opening the Import CSV page to still take me to the login page, so that I'm asked to log in before being told about Roles.
16. As a logged-out visitor, I want opening the Dashboard page to still take me to the login page, so that nothing changes for people who aren't logged in.
17. As a logged-out visitor, I want opening the Access Denied page directly to take me to the login page, so that I'm not shown a message about a Role I don't have yet.
18. As a visitor, I want Home and Privacy to stay open to everyone, so that I can read about the app before logging in.
19. As a Marketer who logs out and logs back in as the Admin, I want the Import CSV page to open, so that the box's advice to log in as an authorized User actually works.
20. As a User, I want the Access Denied page not to send me anywhere unexpected, whatever its address says, so that a crafted link can't redirect me to another site.
21. As the developer, I want the restriction placed on the whole Import controller, so that the page and the import submit are both covered and a new Import action is covered too.
22. As the developer, I want the Dashboard to need a logged-in User but no particular Role, so that a Marketer can never be locked out of the Dashboard by accident.
23. As the developer, I want the Role named on the Import restriction to be the same value stored in the users table and the login cookie, so that a capitalisation typo can't lock out the Admin too.
24. As the developer, I want an automated test that fails if the Import CSV page stops requiring the Admin Role, so that the restriction can't be removed by accident.
25. As the developer, I want an automated test that fails if the Dashboard starts requiring a Role, so that Marketers keep their access.
26. As the developer, I want an automated test that fails if the Access Denied page starts requiring a logged-in User, so that the refusal can't turn into a redirect loop.
27. As the developer, I want the test results written to a verification report in the feature folder, so that I can show the checks passed, as in earlier PBIs.
28. As the developer, I want no database change and no package installed, so that the restriction uses only what PBI 7 already put in place.

## Implementation Decisions

- **Where the Role comes from:** the Role is already stored in the users table and carried in the login cookie as `marketer` or `admin` (PBI 7). Access is checked against that cookie Role. No database change is needed.
- **Import restriction:** the whole Import controller requires the `admin` Role, so the GET page and the import POST are both refused for a Marketer. The Role text comes from the existing single mapping between a Role and its text (`Role.Admin` → `admin`), not a separately typed string, so the two can't drift apart.
- **Dashboard:** it keeps requiring a logged-in User, with no Role. Home and Privacy are unchanged.
- **Refusal path:** the cookie authentication options gain an access-denied path pointing at a new Access Denied action on the Account controller. A logged-in User refused by Role is redirected there. A logged-out visitor is still redirected to the login page, as before.
- **New Access Denied action (GET) on the Account controller:**
  - It is open to anyone, so the redirect to it can never loop.
  - If nobody is logged in, it redirects to the login page.
  - Otherwise it shows the Access Denied page with a `403 Forbidden` status.
  - Any `ReturnUrl` added by the redirect is ignored.
- **Access Denied page:**
  - The browser tab title is "Access denied".
  - It shows one danger-styled box holding exactly: "This page requires the Admin Role. Log in as an authorized User or ask your team Admin to upgrade your Role."
  - Under the message is a "Return to Dashboard" button, a plain link to the Dashboard page.
- **Nav bar:** unchanged. The Import CSV link stays visible to every visitor and every User.
- **No caching:** the Access Denied page follows the Dashboard and Import pages and is sent with `no-store`.
- **Wording:** the message uses the glossary's terms, "Role", "Log in" and "User", in place of the PBI's original "permissions", "Sign in" and "account". The developer is rewording the PBI to match. The UI, code and tickets say "Access Denied page", "Role", "log in" and "User".
- **No installs, no schema change:** no package is added and no SQL is run. If either turns out to be needed, the work stops for the developer's approval.

## Testing Decisions

- **What a good test is:** a test checks what the app allows from the outside, such as which pages need which Role. It never checks how the check is carried out. Expected outcomes come from this spec and the tickets, not from reading the code.
- **The one seam: controller attributes.** The existing controller access tests already read the `[Authorize]` and `[AllowAnonymous]` attributes by reflection, with no HTTP calls, no database and no package. New tests are added beside the existing login-logout test, which stays as it is. They check that:
  - every Import action, GET and POST, requires the `admin` Role
  - the Role named on the Import controller equals the stored value for `Role.Admin`, so a casing typo such as `Admin` fails the test
  - every Dashboard action requires a logged-in User and no Role
  - the Access Denied action does not require a logged-in User
- **Verification report:** a new report feature for role-page-restrictions is added to the existing verification report fixture. The tests write `verification-report-tests.md` in this feature folder.
- **Not automated:** the redirect to the Access Denied page, the 403 status, the box and its exact message, the "Return to Dashboard" button, the logged-out redirect from the Access Denied page, and an Admin importing a CSV. Testing those through HTTP would need the `Mvc.Testing` package, which was chosen against in PBI 7. The developer's manual check in the last ticket covers the redirect from the Import CSV link, the box and its message, and an Admin importing a CSV.
- **Prior art:**
  - The controller access tests from PBI 7, which read the access attributes
  - The verification report fixture and its report features
  - The existing CSV import tests, which already cover what an import does once it is allowed

## Out of Scope

- A Role changed by hand in the users table while that User is logged in. The cookie keeps the old Role until the User logs out or the 30-minute timeout ends.
- Any page for changing a User's Role, or for adding or managing Users
- Hiding the Import CSV link from Marketers
- Showing the logged-in User's Role in the nav bar
- Roles other than Marketer and Admin, and finer-grained access within a page
- Automated HTTP-level tests of redirects, status codes and the Access Denied page
- The `role-page-access-table.md` knowledge artifact: the developer writes this

## Further Notes

- **Tickets:** three tickets, built and verified one at a time.
  1. A first working slice: the admin-only Import controller, the access-denied path, and the Access Denied page with its message and button.
  2. The automated attribute tests and the verification report.
  3. The developer's manual check, marked `ready-for-human`. An Admin opens both pages and imports `campaign_results_clean.csv`. A Marketer opens the Dashboard, follows the Import CSV link and sees the box. A logged-out visitor opening Import goes to the login page. Each step gets a screenshot in `images/`.
- **Approvals:** the developer approves any install or database change before it happens. None are planned.
- **Committing:** the developer reviews and commits all the work, including this folder.
- **References:** see the glossary's People and access section, ADR 0001 (cookie authentication over Identity), and the PBI 7 login-logout spec.
