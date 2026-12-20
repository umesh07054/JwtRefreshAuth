# JwtRefreshAuth

JwtRefreshAuth is an ASP.NET Core Web API that demonstrates authentication and authorization using JSON Web Tokens (JWT), database-backed refresh tokens, and Google OAuth 2.0 ID-token sign-in.

## Features

- User registration and username/password login
- Short-lived JWT access tokens
- Refresh-token issuance and rotation
- Google sign-in with automatic local user creation
- Role-based authorization claims
- Protected product CRUD read endpoints
- Entity Framework Core with SQL Server
- Swagger/OpenAPI documentation in the development environment
- CORS support for `http://localhost:4200`

## Technology Stack

- .NET 11
- ASP.NET Core Web API
- ASP.NET Core Identity-less JWT authentication
- Google.Apis.Auth
- Entity Framework Core 11
- SQL Server
- Swagger/OpenAPI

## API Endpoints

| Method | Endpoint | Authorization | Description |
| --- | --- | --- | --- |
| `POST` | `/api/Authorize/register` | Anonymous | Register a local user |
| `POST` | `/api/Authorize/login` | Anonymous | Login with username and password |
| `POST` | `/api/Authorize/refresh` | Anonymous | Exchange a refresh token for a new access/refresh-token pair |
| `POST` | `/api/GoogleAuth/login` | Anonymous | Validate a Google ID token and login or register the user |
| `GET` | `/api/Product` | Authenticated | Get all products |
| `GET` | `/api/Product/{id}` | Authenticated | Get a product by ID |

## Prerequisites

- .NET 11 SDK
- SQL Server
- A Google OAuth 2.0 Web application client ID
- Visual Studio 2026 or another compatible IDE

## Configuration

Update `appsettings.Development.json` or, preferably, use environment variables or .NET user secrets. The API uses the following configuration keys:

```json
{
  "JwtSettings": {
    "SecurityKey": "replace-with-a-long-random-secret",
    "Issuer": "MyAPIAuthServer",
    "Audience": "MyApiClients",
    "AccessTokenExpirationMinutes": 1,
    "RefreshTokenExpirationDays": 7
  },
  "GoogleAuth": {
    "ClientId": "your-google-oauth-web-client-id"
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=JwtAuthDemo;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

For user secrets:

```powershell
dotnet user-secrets init
dotnet user-secrets set "JwtSettings:SecurityKey" "replace-with-a-long-random-secret"
dotnet user-secrets set "GoogleAuth:ClientId" "your-google-oauth-web-client-id"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "your-sql-server-connection-string"
```

Do not commit real secrets or SQL credentials to source control.

## Database Setup

Apply the existing EF Core migrations:

```powershell
dotnet ef database update
```

If the EF Core CLI is not installed:

```powershell
dotnet tool install --global dotnet-ef
```

## Run the API

Restore dependencies and start the application:

```powershell
dotnet restore
dotnet run
```

The launch URL is defined in `Properties/launchSettings.json`. In Development mode, open the Swagger UI at the `/swagger` URL shown in the application output.

Example login request:

```http
POST /api/Authorize/login
Content-Type: application/json

{
  "username": "demo-user",
  "password": "demo-password",
  "role": "User"
}
```

The response contains `accessToken` and `refreshToken` values. Send the access token as a bearer token:

```http
Authorization: Bearer <access-token>
```

## Google Login Request

```http
POST /api/GoogleAuth/login
Content-Type: application/json

{
  "idToken": "google-id-token"
}
```

## Project Structure

```text
Controllers/       API controllers for authorization, Google login, and products
Data/              EF Core application database context
Migrations/        Database migrations
Model/             User, product, token, and refresh-token models
Service/           JWT and Google token service
Properties/        ASP.NET Core launch settings
```

## Security Notes

- Store JWT signing keys and database credentials outside source control.
- Use HTTPS in deployed environments.
- Replace the sample JWT key before running in any shared or production environment.
- Add password hashing and stronger refresh-token expiry checks before production use.

## License

This project is currently without an explicit license.
