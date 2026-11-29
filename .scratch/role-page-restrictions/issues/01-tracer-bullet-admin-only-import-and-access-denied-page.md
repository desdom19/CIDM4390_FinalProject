# 01: Tracer bullet: Admin-only Import and the Access Denied page

**What to build:** Only an Admin can use the Import CSV page. A logged-in Marketer who opens Import CSV, by the nav bar link or by typing its address, is sent to a new Access Denied page instead. The page shows a danger-styled box with the message "This page requires the Admin Role. Log in as an authorized User or ask your team Admin to upgrade your Role." and a "Return to Dashboard" button that takes them to the Dashboard. An import sent by a Marketer, even one sent without the form, is refused the same way and adds no Daily Results. An Admin opens Import CSV and imports exactly as before. Logged-out visitors are unaffected: Dashboard and Import CSV still go to the login page. Home and Privacy stay open. See the spec's Implementation Decisions.

**Blocked by:** None (can start immediately)

**Status:** ready-for-agent

- [ ] The whole Import controller requires the `admin` Role, so both the page (GET) and the import submit (POST) are covered
- [ ] The Role on the Import restriction comes from the existing Role-to-text mapping for `Role.Admin`, not a separately typed string
- [ ] The Dashboard still requires a logged-in User and no particular Role, so a Marketer can open it
- [ ] Cookie authentication's access-denied path points at a new Access Denied action on the Account controller
- [ ] The Access Denied action is open to anyone, so the redirect to it can't loop
- [ ] When nobody is logged in, opening the Access Denied page redirects to the login page
- [ ] For a logged-in User, the Access Denied page responds `403 Forbidden`
- [ ] The Access Denied page ignores any `ReturnUrl`
- [ ] The Access Denied page is sent with `no-store`, like the Dashboard and Import pages
- [ ] The browser tab title is "Access denied"
- [ ] The page shows one danger-styled box holding exactly: "This page requires the Admin Role. Log in as an authorized User or ask your team Admin to upgrade your Role."
- [ ] Under the message is a "Return to Dashboard" button that links to the Dashboard page
- [ ] The nav bar is unchanged: the Import CSV link stays visible to everyone
- [ ] A logged-out visitor opening Dashboard or Import CSV still goes to the login page
- [ ] No package is installed and no database change is made; if either turns out to be needed, stop and ask the developer
- [ ] The app builds and the existing tests still pass
