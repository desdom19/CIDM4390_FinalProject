# 02: Automated Role access tests and verification report

**What to build:** Automated tests that fail if the Role restrictions are removed or weakened by accident. Like the existing login-logout access test, they read the controllers' access attributes by reflection: no HTTP calls, no database, no packages. Their results go to a verification report in this feature's folder, as in earlier PBIs. See the spec's Testing Decisions.

**Blocked by:** 01 (Tracer bullet: Admin-only Import and the Access Denied page)

**Status:** ready-for-agent

- [ ] A test checks that every Import action, GET and POST, requires the `admin` Role
- [ ] A test checks that the Role named on the Import controller equals the stored value for `Role.Admin`, so a casing typo such as `Admin` fails
- [ ] A test checks that every Dashboard action requires a logged-in User and no particular Role
- [ ] A test checks that the Access Denied action does not require a logged-in User
- [ ] The existing login-logout access test is left as it is and still passes
- [ ] A role-page-restrictions report feature is added to the existing verification report fixture
- [ ] Running the tests writes `verification-report-tests.md` in `.scratch/role-page-restrictions/`, listing each check and its result
- [ ] Expected outcomes come from the spec and this ticket, not from reading the code
- [ ] All tests pass
