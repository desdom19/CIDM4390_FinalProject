# How ASP.NET Core cookie authentication works

**Login cookie description:**
- Name: .AspNetCore.Cookies
- Expiry: No expiry date and is deleted when the browser closes
- HttpOnly Setting: On

**What a salt is:**
- A salt is random data added to a password before it goes through the hashing function. The salt isn't secret and is stored together with the hash, which is how the app can check the password at login.

**Why two users with the same password get different hashes:**
- As mentioned above, each password gets a random value added to it prior to hashing. This process allows each user to get a different password hash as each gets a random salt before hashing even occurs. This helps stop cyberattackers from spotting users that share a password, or from using precomputed tables of hashes.

**Why cookie authentication with my own users table was chosen:**
- ASP.NET Core Identity brings in EF Core and its own set of tables. Additionally, it provides other features such as registration, password reset, lockout, and two-factor login. The app's small size (only two seeded users) and use of plain SQL did not warrant using ASP.NET Core Identity. Instead, a simple cookie plus the users table was a better fit for what was in scope for this project. The only feature borrowed from ASP.NET Core Identity was PasswordHasher<T>, which utilizes the random salt added to a password prior to hashing.

## Sources
- [Use cookie authentication without ASP.NET Core Identity](https://learn.microsoft.com/aspnet/core/security/authentication/cookie)
- [Exploring the ASP.NET Core Identity PasswordHasher](https://andrewlock.net/exploring-the-asp-net-core-identity-passwordhasher)