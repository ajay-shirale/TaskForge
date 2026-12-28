# ⚒️ TaskForge

**Team task & project management — built with ASP.NET Core, EF Core and Angular.**

TaskForge is a full-stack showcase application: a JWT-secured ASP.NET Core Web API
with a clean service layer, EF Core data access (SQLite for zero-setup local runs,
SQL Server in production), and a standalone-component Angular client with a kanban
board, dashboard analytics and route-guarded auth.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Web_API-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Angular](https://img.shields.io/badge/Angular-17-DD0031?style=for-the-badge&logo=angular&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core-8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-2022-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Azure](https://img.shields.io/badge/Azure-Ready-0078D4?style=for-the-badge&logo=microsoftazure&logoColor=white)
![Tests](https://img.shields.io/badge/xUnit-11_tests_passing-2EA44F?style=for-the-badge)

---

## ✨ Features

- **JWT authentication** — register/login with ASP.NET Identity password hashing,
  role claims, `[Authorize]` endpoints, and per-user data isolation (ownership checks
  on every project/task operation).
- **Projects** — full CRUD with completion stats (total/done tasks, completion %).
- **Tasks** — full CRUD, status workflow (`Todo → InProgress → Review → Done`),
  priorities, due dates with overdue detection, filtering by status/priority,
  full-text search, and server-side pagination.
- **Dashboard** — aggregate summary: counts by status, overdue tasks,
  completion percentage, upcoming deadlines.
- **Kanban board** — Angular UI with status columns and one-click task moves.
- **Production-minded API** — DTOs with data-annotation validation, global
  exception middleware returning RFC 7807 ProblemDetails, Swagger/OpenAPI with
  JWT bearer support, CORS locked to the Angular origin, health endpoint.
- **Tested** — xUnit service tests (auth, ownership isolation, filtering,
  pagination, dashboard maths) against EF Core InMemory.

## 🏗️ Architecture

```mermaid
flowchart LR
    subgraph Client["Angular 17 Client"]
        UI["Standalone components<br/>Dashboard · Projects · Kanban"]
        INT["JWT interceptor<br/>+ route guard"]
        UI --> INT
    end
    subgraph Api["ASP.NET Core Web API (.NET 8)"]
        CTRL["Controllers<br/>Auth · Projects · Tasks · Dashboard"]
        SVC["Service layer<br/>interfaces + DI"]
        EF["EF Core 8<br/>code-first models"]
        CTRL --> SVC --> EF
    end
    INT -- "HTTPS + Bearer JWT" --> CTRL
    EF --> SQLITE[("SQLite<br/>local dev")]
    EF --> SQL[("SQL Server<br/>Docker / Azure")]
```

## 🛠️ Tech stack

| Layer | Technology |
| --- | --- |
| Backend | C# · ASP.NET Core Web API (.NET 8) · JWT Bearer auth |
| Data | Entity Framework Core 8 · SQLite (dev) · SQL Server (prod) |
| Frontend | Angular 17 standalone components · RxJS · TypeScript |
| Testing | xUnit · EF Core InMemory |
| DevOps | Docker · docker-compose · Azure-ready configuration |

## 📸 Screenshots

> _Screenshots coming soon — run the app locally (2 minutes, below) to see the
> dashboard, projects grid and kanban board in the navy/violet/cyan theme._

| Dashboard | Kanban board |
| --- | --- |
| _placeholder_ | _placeholder_ |

## 🚀 Run it locally

### 1. API (zero setup — SQLite)

```bash
cd src/TaskForge.Api
dotnet run --urls http://localhost:5080
```

On first run the API creates `taskforge.db` and seeds a demo account with two
projects and realistic tasks. Swagger UI: <http://localhost:5080/swagger>

**Demo account:** `demo@taskforge.dev` / `Demo@123`

### 2. Angular client

```bash
cd client
npm install
npm start          # http://localhost:4200
```

The client talks to `http://localhost:5080/api` (see
`client/src/environments/environment.ts`).

### 3. Tests

```bash
dotnet test
```

### 4. SQL Server instead of SQLite

Set the provider in `src/TaskForge.Api/appsettings.json` (or via environment
variables — recommended for real deployments):

```jsonc
"Database": { "Provider": "SqlServer" },
"ConnectionStrings": {
  "SqlServer": "Server=localhost,1433;Database=TaskForgeDb;User Id=sa;Password=...;TrustServerCertificate=True"
}
```

### 5. Docker (API + SQL Server)

```bash
docker compose up --build
# API → http://localhost:5080  ·  Swagger → http://localhost:5080/swagger
```

> ⚠️ Before any real deployment, override `Jwt:Key` and the SQL Server password
> via environment variables / Azure Key Vault — the values in this repo are
> development-only defaults.

## 🔌 API endpoints

| Method | Route | Auth | Description |
| --- | --- | --- | --- |
| `POST` | `/api/auth/register` | — | Create account, returns JWT |
| `POST` | `/api/auth/login` | — | Sign in, returns JWT |
| `GET` | `/api/auth/me` | ✅ | Current user profile |
| `GET` | `/api/projects` | ✅ | List my projects with stats |
| `POST` | `/api/projects` | ✅ | Create project |
| `GET` | `/api/projects/{id}` | ✅ | Get project |
| `PUT` | `/api/projects/{id}` | ✅ | Update project |
| `DELETE` | `/api/projects/{id}` | ✅ | Delete project + its tasks |
| `GET` | `/api/projects/{id}/tasks?status=&priority=&search=&page=&pageSize=` | ✅ | Filtered, paginated tasks |
| `POST` | `/api/projects/{id}/tasks` | ✅ | Create task |
| `PUT` | `/api/tasks/{id}` | ✅ | Update task (incl. kanban moves) |
| `DELETE` | `/api/tasks/{id}` | ✅ | Delete task |
| `GET` | `/api/dashboard` | ✅ | Summary counts, overdue, upcoming |
| `GET` | `/health` | — | Health check |

## 📁 Project structure

```
TaskForge/
├── src/TaskForge.Api/
│   ├── Controllers/     # Auth, Projects, Tasks, Dashboard
│   ├── Services/        # Business logic behind interfaces (DI)
│   ├── Data/            # EF Core DbContext + demo seeder
│   ├── Models/          # User, Project, TaskItem, enums
│   ├── Dtos/            # Request/response contracts + validation
│   ├── Middleware/      # Global exception → ProblemDetails
│   └── Program.cs       # DI, JWT, CORS, Swagger, provider switch
├── tests/TaskForge.Tests/   # xUnit service tests
├── client/                  # Angular 17 standalone app
│   └── src/app/
│       ├── core/            # Auth service, JWT interceptor, guard, API service
│       └── pages/           # Login, Register, Dashboard, Projects, Board
├── Dockerfile
└── docker-compose.yml
```

## 🎯 What this demonstrates

- Designing a **layered ASP.NET Core API** (controllers → services → EF Core)
  with dependency injection throughout.
- **Secure multi-user data isolation** — every query is ownership-scoped;
  covered by tests.
- **EF Core code-first modelling** with relationships, indexes, cascade rules,
  and a provider switch (SQLite ↔ SQL Server) driven purely by configuration.
- **Real-world API concerns**: JWT lifecycle, validation, ProblemDetails errors,
  pagination, filtering/search, Swagger with bearer auth, CORS, health checks.
- **Modern Angular**: standalone components, functional interceptor + guard,
  typed API layer, reactive forms-free template forms with clean state handling.
- **Azure-ready**: configuration via environment variables, containerised with
  Docker, deployable to Azure App Service + Azure SQL as-is.

---

Built by **Ajay Shirale** — Full Stack .NET Developer, Pune ·
[Portfolio](https://ajayshirale.netlify.app) ·
[LinkedIn](https://www.linkedin.com/in/ajay-shirale) ·
[GitHub](https://github.com/ajay-shirale)

MIT licensed — see [LICENSE](LICENSE).
