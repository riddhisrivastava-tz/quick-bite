# Step 1: Backend Base Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** A running, tested, empty QuickBite API that later steps add features to.

**Architecture:** Four projects (Domain, Application, Infrastructure, Api) with references pointing inwards, plus unit and integration test projects. No business features and no business endpoints yet.

**Tech Stack:** .NET 10, EF Core 10 + Npgsql, Scalar, xUnit, Testcontainers, Docker Compose.

**Spec:** [quickbite-design.md](../specs/quickbite-design.md)

## Global Constraints

- PostgreSQL 17 on host port 5433. API on http://localhost:5080.
- Every error is `ProblemDetails`; no try/catch in controllers.
- Page starts at 1; page size defaults to 10, maximum 50.
- Only endpoints the stories need. Step 1 adds none.
- Warnings are errors.

## Review Focus

- A huge page number must return an empty page, not overflow into a 500 (Task 3).
- A caller sending `Accept: text/html` must still get a readable error (Task 2).
- An unexpected error must not leak its message (Task 2).
- An unknown URL must return `ProblemDetails`, not an empty body (Task 2).
- A missing connection string must stop startup with a clear message (Task 1).

---

### Task 1: Solution, database and startup

**Files:** `docker-compose.yml`, `.gitignore`, `README.md`, `backend/` solution files, `Infrastructure/DependencyInjection.cs`, `Infrastructure/Persistence/QuickBiteDbContext.cs`, `Api/Program.cs`; test `UnitTests/Architecture/DependencyRuleTests.cs`

**Produces:** `AddInfrastructure(this IServiceCollection, string? connectionString)`, `QuickBiteDbContext`

- [ ] Test: Domain references no other project, EF Core or ASP.NET; Application does not reference Infrastructure, EF Core or ASP.NET
- [ ] Test: `AddInfrastructure` with a blank connection string throws `InvalidOperationException` naming `ConnectionStrings:QuickBite`
- [ ] Implement; Development startup applies migrations and logs that the database is ready
- [ ] `docker compose up -d --wait`, `dotnet run`, open `/scalar`

### Task 2: Error handling

**Files:** `Domain/Common/DomainExceptions.cs`, `Api/ErrorHandling/GlobalExceptionHandler.cs`; test `IntegrationTests/ErrorHandlingTests.cs` with a test-only controller

**Produces:** `NotFoundException(string)`, `ConflictException(string)`, `BusinessRuleException(string)`, all deriving from `DomainException`

- [ ] Tests: the three exceptions give 404, 409 and 422 with their message in `detail`; any other exception gives 500 without its message; unknown URL gives a 404 `ProblemDetails`; `Accept: text/html` still gets JSON
- [ ] Implement with `IExceptionHandler`; log unexpected errors at Error level

### Task 3: Paging

**Files:** `Application/Common/PagedResult.cs`, `Infrastructure/Persistence/PagingExtensions.cs`, `Api/Common/PageQuery.cs`; tests `UnitTests/Common/PagingTests.cs`, `IntegrationTests/PagingExtensionsTests.cs`

**Produces:** `PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)` with `TotalPages`; `ToPagedResultAsync<T>(this IQueryable<T>, int page, int pageSize, CancellationToken)`; `PageQuery { Page = 1, PageSize = 10 }`

- [ ] Unit tests: total pages for 0, 10, 11 and 25 items at size 10 are 0, 1, 2 and 3; page 0, size 0 and size 51 are invalid
- [ ] Integration tests on 25 rows in PostgreSQL: page 1 has rows 1-10, page 3 has 21-25, page 4 is empty, page `int.MaxValue` is empty
- [ ] Implement

### Task 4: Check and hand over

- [ ] Full build and tests, manual run against Docker, README steps followed as written, commit
