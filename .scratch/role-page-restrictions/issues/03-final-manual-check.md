# 03: Final manual check

**What to build:** The developer checks by hand, in the running app, the redirects the automated tests can't reach: the Access Denied page and its message, an Admin importing a CSV, and a logged-out visitor being sent to the login page. Each check gets a screenshot in `.scratch/role-page-restrictions/images/`, and the results are written up in a manual verification report, as in earlier PBIs.

**Blocked by:** 01 (Tracer bullet: Admin-only Import and the Access Denied page), 02 (Automated Role access tests and verification report)

**Status:** ready-for-human

- [ ] Logged in as the Admin, the Dashboard page opens
- [ ] Logged in as the Admin, the Import CSV page opens and importing `campaign_results_clean.csv` succeeds
- [ ] Logged in as the Marketer, the Dashboard page opens
- [ ] Logged in as the Marketer, following the Import CSV link shows the Access Denied page with exactly: "This page requires the Admin Role. Log in as an authorized User or ask your team Admin to upgrade your Role."
- [ ] Logged out, opening the Import CSV page goes to the login page
- [ ] Each check above has a screenshot in `images/`
- [ ] `verification-report-manual.md` records each check and its result
