# Verification report: manual role-based page restrictions check

- Date: 11/29/2026
- Database: `campaign_analytics` (the real database; only the developer touched it)
- Checked by: the developer, in the running app
- Ticket: `.scratch/role-page-restrictions/issues/03-final-manual-check.md`

## Browser checks

### 1. Admin opens the Dashboard

| Check | Expected | Seen | Result |
|---|---|---|---|
| Log in as `admin`, open `/Dashboard` | the Dashboard page opens |  ![Admin opens the Dashboard](images/AdminAccessDashboard.png)| Verified |

### 2. Admin imports a CSV

| Check | Expected | Seen | Result |
|---|---|---|---|
| Logged in as `admin`, open `/Import` | the Import CSV page opens | ![Admin opens Import CSV](images/AdminImportOpen.png)| Verified |
| Import `campaign_results_clean.csv` | the import succeeds and shows its results |![Admin imports CSV](images/AdminAccessImport.png)| Verified |

### 3. Marketer opens the Dashboard

| Check | Expected | Seen | Result |
|---|---|---|---|
| Log in as `marketer`, open `/Dashboard` | the Dashboard page opens | ![Marketer opens the Dashboard](images/MarketerAccessDashboard.png) | Verified |

### 4. Marketer follows the Import CSV link

| Check | Expected | Seen | Result |
|---|---|---|---|
| Click Import CSV in the nav bar | the Access Denied page (`/Account/AccessDenied`) | ![Marketer denied Import CSV access](images/MarketerDeniedAccessImport.png)| Verified |


### 7. Logged out, Import goes to the login page

| Check | Expected | Seen | Result |
|---|---|---|---|
| Log out, type `/Import` in the address bar | goes to the login page | ![Logged out users do not have access to Dashboard or Import CSV](images/NoAccessToDashOrImport.png)| Verified |

