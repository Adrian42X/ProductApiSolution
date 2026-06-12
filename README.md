# Product API Solution

A RESTful backend API solution built with .NET 8 and Clean Architecture principles, designed for scalability, maintainability, and industry best practices.

---

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Framework | .NET 8 with C# |
| API | ASP.NET Core Web API |
| Database | SQL Server with Entity Framework Core |
| Authentication | JWT with refresh token rotation |
| Validation | FluentValidation |
| Mapping | AutoMapper |
| Testing | xUnit, Moq, WebApplicationFactory |
| Documentation | Swagger / OpenAPI (Swashbuckle) |
| Containerization | Docker + Docker Compose |
| Logging | Microsoft.Extensions.Logging (structured) |

---

## Project Structure

```
ProductApiSolution/
├── src/
│   ├── API/                        # ASP.NET Core Web API
│   │   ├── Controllers/            # ProductsController, ItemsController, AuthController
│   │   ├── Filters/                # ValidationFilter
│   │   ├── Middleware/             # ExceptionMiddleware
│   │   ├── Extensions/             # ServiceExtensions (DI registration)
│   │   ├── Program.cs
│   │   └── appsettings.json
│   ├── Application/                # Application logic layer
│   │   ├── DTOs/                   # Request/response data transfer objects
│   │   ├── Interfaces/             # Service and repository contracts
│   │   ├── Mapping/                # AutoMapper profiles
│   │   ├── Services/               # ProductService, ItemService, AuthService
│   │   └── Validators/             # FluentValidation rules
│   ├── Domain/                     # Core domain layer
│   │   ├── Entities/               # Product, Item, RefreshToken
│   │   ├── Enums/                  # ProductStatus
│   │   ├── Events/                 # ProductCreatedEvent
│   │   └── Exceptions/             # NotFoundException, ValidationException
│   └── Infrastructure/             # Data access and external concerns
│       ├── Data/
│       │   ├── Configurations/     # EF Core entity configurations
│       │   ├── Repositories/       # ProductRepository, ItemRepository, RefreshTokenRepository
│       │   ├── ApplicationDbContext.cs
│       │   ├── UnitOfWork.cs
│       │   └── DatabaseSeeder.cs
│       ├── Identity/               # JwtTokenService
│       └── Logging/                # LoggerAdapter
├── tests/
│   ├── API.Tests/                  # Integration tests (WebApplicationFactory)
│   ├── Application.Tests/          # Unit tests (services)
│   └── Infrastructure.Tests/       # Unit tests (repositories)
├── docker-compose.yml
└── README.md
```

---

## Environment Setup

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) or SQL Server Express
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) *(optional — for containerized setup)*
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or VS Code

### Local Setup (without Docker)

1. **Clone the repository**
   ```bash
   git clone <your-repo-url>
   cd ProductApiSolution
   ```

2. **Configure the database connection**

   Open `API/appsettings.json` and update the connection string:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=YOUR_SERVER;Database=SolutionAssessmentDB;Trusted_Connection=True;TrustServerCertificate=True"
   }
   ```

3. **Configure JWT settings**
   ```json
   "Jwt": {
     "Key": "YourSuperSecretKeyThatIsAtLeast32Chars!",
     "Issuer": "ProductApi",
     "Audience": "ProductApiUsers",
     "ExpiryMinutes": "60",
     "RefreshTokenExpiryDays": "7"
   }
   ```
   > **Important:** Replace `Key` with a strong random secret in production. Never commit secrets to source control.

4. **Apply migrations and seed the database**

   Migrations are applied automatically on startup via `DatabaseSeeder`. Alternatively, run manually:
   ```bash
   dotnet ef database update --project src\Infrastructure --startup-project API
   ```

5. **Run the API**
   ```bash
   dotnet run --project API
   ```

6. **Open Swagger UI**

   Navigate to `https://localhost:{port}/swagger`

### Docker Setup

```bash
docker-compose up --build
```

The API will be available at `http://localhost:5000` and Swagger at `http://localhost:5000/swagger`.

---

## Authentication Flow

The API uses **JWT Bearer authentication** with a **refresh token rotation** strategy.

```
┌─────────┐         ┌─────────────┐         ┌──────────────┐
│ Client  │         │     API     │         │   Database   │
└────┬────┘         └──────┬──────┘         └──────┬───────┘
     │                     │                        │
     │  POST /auth/login   │                        │
     │────────────────────>│                        │
     │                     │  Store refresh token   │
     │                     │───────────────────────>│
     │  { accessToken,     │                        │
     │    refreshToken }   │                        │
     │<────────────────────│                        │
     │                     │                        │
     │  GET /products      │                        │
     │  Authorization:     │                        │
     │  Bearer {token}     │                        │
     │────────────────────>│                        │
     │  200 OK             │                        │
     │<────────────────────│                        │
     │                     │                        │
     │  POST /auth/refresh │                        │
     │  { refreshToken }   │                        │
     │────────────────────>│  Revoke old token      │
     │                     │───────────────────────>│
     │                     │  Store new token       │
     │                     │───────────────────────>│
     │  { new accessToken, │                        │
     │    new refreshToken}│                        │
     │<────────────────────│                        │
     │                     │                        │
     │  POST /auth/revoke  │                        │
     │  { refreshToken }   │                        │
     │────────────────────>│  Mark token revoked    │
     │                     │───────────────────────>│
     │  204 No Content     │                        │
     │<────────────────────│                        │
```

### Token Lifecycle

| Token | Expiry | Purpose |
|-------|--------|---------|
| Access Token | 60 minutes | Authenticate API requests |
| Refresh Token | 7 days | Obtain new access tokens |

### Authorization Levels

| Operation | Required Role |
|-----------|--------------|
| GET (read) | Any authenticated user |
| POST / PUT / DELETE | Admin only |

---

## API Endpoints

### Authentication
| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/v1/auth/login` | Get access + refresh tokens | No |
| POST | `/api/v1/auth/refresh` | Rotate refresh token | No |
| POST | `/api/v1/auth/revoke` | Revoke refresh token (logout) | Yes |

### Products
| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/v1/products?page=1&pageSize=10` | Get paged list of products | User |
| GET | `/api/v1/products/{id}` | Get product by ID | User |
| POST | `/api/v1/products` | Create product | Admin |
| PUT | `/api/v1/products/{id}` | Update product | Admin |
| DELETE | `/api/v1/products/{id}` | Delete product | Admin |
| GET | `/api/v1/products/{id}/items` | Get items for a product | User |

### Items
| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/v1/items?page=1&pageSize=10` | Get paged list of items | User |
| GET | `/api/v1/items/{id}` | Get item by ID | User |
| POST | `/api/v1/items` | Create item | Admin |
| PUT | `/api/v1/items/{id}` | Update item | Admin |
| DELETE | `/api/v1/items/{id}` | Delete item | Admin |

---

## Running Tests

```bash
# Run all tests
dotnet test

# Run specific project
dotnet test tests/Application.Tests
dotnet test tests/Infrastructure.Tests
dotnet test tests/API.Tests
```

---

## Deployment

### Environment Variables (Production)

Override `appsettings.json` values using environment variables:

```bash
ConnectionStrings__DefaultConnection="Server=...;Database=...;"
Jwt__Key="your-production-secret-key"
Jwt__Issuer="ProductApi"
Jwt__Audience="ProductApiUsers"
Jwt__ExpiryMinutes="15"
Jwt__RefreshTokenExpiryDays="7"
```

### Docker Deployment

```bash
# Build and start all services
docker-compose up --build -d

# View logs
docker-compose logs -f

# Stop all services
docker-compose down
```

### Database Migrations in Production

Migrations are applied automatically on startup. To run manually:

```bash
dotnet ef database update --project src\Infrastructure --startup-project API
```

---

## Security Considerations

- JWT access tokens are short-lived (60 min default, 15 min recommended for production)
- Refresh tokens are rotated on every use — old tokens are invalidated immediately
- All endpoints are protected with JWT authentication
- Write operations require `Admin` role
- FluentValidation on all input DTOs
- Global exception middleware prevents stack trace leakage
- Security headers on all responses (X-Frame-Options, CSP, etc.)
- CORS policy configured
- HTTPS enforced
