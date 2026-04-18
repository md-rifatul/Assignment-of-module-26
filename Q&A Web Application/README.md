# Q&A Web Application

A Stack Overflow-style web application built with ASP.NET Core 8, Razor Pages, Entity Framework Core, and JWT authentication.

## Features

- User registration and login with JWT token issuance
- Ask, edit, and delete questions
- Post, edit, delete, and accept answers
- Add, edit, and delete comments on questions or answers
- Upvote/downvote questions and answers
- Tag-based question organization
- Seeded demo data for quick testing

## Tech Stack

- ASP.NET Core 8 (`net8.0`)
- Razor Pages + MVC Controllers
- Entity Framework Core (SQL Server)
- Layered architecture (`Entities`, `DAL`, `BLL`, web app)
- JWT Bearer authentication

## Project Structure

```text
Q&A Web Application/
├── Controllers/               # API endpoints
├── Pages/                     # Razor Pages UI
├── QAWebApp.Entities/         # Domain models
├── QAWebApp.DAL/              # DbContext, migrations, repositories
├── QAWebApp.BLL/              # DTOs and business services
├── Program.cs                 # App startup and DI
├── appsettings.json           # Connection string and JWT config
└── QAWebApp.sln               # Solution file
```

## Prerequisites

- .NET 8 SDK
- SQL Server (SQLEXPRESS, LocalDB, or full SQL Server)

## Getting Started

1. **Clone and open the project**

   ```powershell
   git clone <your-repo-url>
   cd "Q&A Web Application"
   ```

2. **Configure database connection**

   Update `ConnectionStrings:DefaultConnection` in `appsettings.json` if needed:

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=.\\SQLEXPRESS;Database=qa_application;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```

3. **Restore dependencies**

   ```powershell
   dotnet restore
   ```

4. **Apply migrations**

   ```powershell
   dotnet ef database update
   ```

5. **Run the application**

   ```powershell
   dotnet run
   ```

   Default URLs:
   - `http://localhost:5000`
   - `https://localhost:5001`

> Note: `Program.cs` also calls `context.Database.Migrate()` on startup, so pending migrations are applied when the app launches.

## Demo Account (Seed Data)

The database seeds a demo user:

- Username: `demo`
- Password: `Demo@123`
- Email: `demo@example.com`

It also seeds:
- default tags (`csharp`, `aspnet`, `sql`, `ef-core`, etc.)
- one sample question
- one accepted sample answer

## Authentication

- JWT is configured in `appsettings.json` under `Jwt`.
- Login/Register endpoints return a token.
- Send token in protected requests:

```http
Authorization: Bearer <your-token>
```

## API Endpoints

Base route: `/api`

### Auth
- `POST /api/auth/register`
- `POST /api/auth/login`

### Questions
- `POST /api/questions` (auth)
- `PUT /api/questions/{id}` (auth, owner)
- `DELETE /api/questions/{id}` (auth, owner)

### Answers
- `POST /api/answers` (auth)
- `PUT /api/answers/{id}` (auth, owner)
- `DELETE /api/answers/{id}` (auth, owner)
- `POST /api/answers/{id}/accept` (auth, question owner)

### Comments
- `POST /api/comments` (auth)
- `PUT /api/comments/{id}` (auth, owner)
- `DELETE /api/comments/{id}` (auth, owner)

### Votes
- `POST /api/vote` (auth)

## Configuration

### `appsettings.json`

- `ConnectionStrings:DefaultConnection` - SQL Server connection
- `Jwt:Key` - signing key (change in production)
- `Jwt:Issuer`
- `Jwt:Audience`

## Run in Development

Use hot reload:

```powershell
dotnet watch run
```

## Production Notes

Before deployment:

- Replace `Jwt:Key` with a strong secret
- Use a production SQL Server connection string
- Keep HTTPS enabled
- Store sensitive config in environment variables or a secret manager

## Additional Documentation

- Detailed HTML documentation: `Documentation.html`
