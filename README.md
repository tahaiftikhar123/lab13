# ASP.NET Core MVC Two-Factor Authentication Microservice

This is a working ASP.NET Core MVC project that demonstrates two-factor authentication with Google Authenticator.

## Demo Login

- Username: `admin`
- Password: `Password@123`

## How to Run

1. Open `TwoFactorAuthMvc.csproj` in Visual Studio.
2. Press `Ctrl + F5`, or run this command in the project folder:

```powershell
dotnet run --urls http://localhost:5088
```

3. Open `http://localhost:5088`.
4. Login with the demo account.
5. Scan the QR code using Google Authenticator.
6. Enter the 6 digit code to enable 2FA.
7. The protected dashboard opens only after password and OTP verification.

## Main Files

- `Program.cs` configures MVC, sessions, cookie authentication, data protection, and services.
- `Controllers/AuthController.cs` handles login, 2FA setup, 2FA verification, dashboard access, and logout.
- `Services/TotpService.cs` implements RFC 6238 TOTP generation and validation.
- `Services/InMemoryUserStore.cs` stores the demo user and 2FA secret in memory.
- `Views/Auth/*.cshtml` contains the login, setup, verification, and dashboard pages.

## Note

The user store is in memory for assignment/demo use. In a production system, replace it with ASP.NET Core Identity and a database.
