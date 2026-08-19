## Why

The Library API codebase concentrates all concerns (entities, DbContext, controllers, services, DTOs, migrations, auth) inside a single `HackerRank1` project with two competing namespace families (`HackerRank1.*` and `LibraryService.WebAPI.*`). Entities are defined inside `LibraryContext.cs`, DTOs are barely used (controllers accept and return persistence entities directly), services call `LibraryContext` directly, and error handling is inconsistent (e.g. `PUT api/libraries/{id}` on a missing library throws a `SingleAsync` exception and returns 500 instead of 404). There is no enforced dependency direction — any layer can reference any other. This makes the wire contract impossible to stabilize, persistence impossible to swap, and the codebase hard to extend or test in isolation.

This change converts the project to **Clean Architecture** using **separate .csproj projects per layer**, enforcing the dependency rule at compile time. This is distinct from the existing `refactor-layered-architecture` change (which uses folder-based layers within a single project and relies on convention-only boundaries). This change targets a new branch and replaces that approach.

## What Changes

- Split the single `HackerRank1` project into four .csproj projects following the Clean Architecture dependency rule:
  - `HackerRank1.Domain` — entities, repository interfaces, domain exceptions. Zero external dependencies.
  - `HackerRank1.Application` — application services, DTOs, service interfaces. Depends only on Domain.
  - `HackerRank1.Infrastructure` — EF Core DbContext, repository implementations, migrations. Depends only on Domain (implements its interfaces) and EF Core.
  - `HackerRank1` (API host) — controllers, Startup/Program, JWT config. Depends on Application and Infrastructure.
- Retire the `LibraryService.WebAPI.*` namespace family. All namespaces become `HackerRank1.<Layer>.<Subfolder>`.
- Move `Book` and `Library` entities into `HackerRank1.Domain`. Move `LibraryContext` and migrations into `HackerRank1.Infrastructure`.
- Introduce repository interfaces in Domain and concrete EF Core implementations in Infrastructure.
- Application services orchestrate repositories; controllers depend only on application-level abstractions and DTOs.
- Add proper request/response DTOs for libraries and books so controllers no longer expose persistence entities. JSON wire contract stays identical.
- Make missing-resource handling consistent: controllers return 404 on any operation targeting a nonexistent library/book (fixes the current 500 on PUT).
- Update DI registrations in `Startup.cs` and the `LibraryService.Integration.Test` project.
- Keep unchanged: all endpoints, routes, status codes, JSON shapes, Swagger, JWT login behavior, migrations/schema, and the stack (.NET 8, EF Core 8, Npgsql, Supabase/PostgreSQL).

> Note on stack: the README says ".NET 6" but the repository targets `net8.0` with EF Core 8.0.2. This refactor keeps .NET 8.

## Capabilities

### New Capabilities
- None. This is a pure structural refactor. No new behavior is introduced.

### Modified Capabilities
- None. The wire contract, endpoint behavior, and status codes are unchanged.

> This change declares `skip_specs: true` because it is a pure refactor — no spec-level behavior changes. All existing behavior (endpoints, status codes, JSON shapes, auth, Swagger) is preserved exactly.

## Impact

- **Solution structure**: `HackerRank1.sln` gains two new projects (`HackerRank1.Domain`, `HackerRank1.Application`, `HackerRank1.Infrastructure`) and the existing `HackerRank1` project becomes the API host.
- **`HackerRank1/`**: controllers, Startup, Program, JWT config stay; everything else moves to other projects.
- **New `HackerRank1.Domain/`**: entities (`Book`, `Library`), repository interfaces (`ILibraryRepository`, `IBookRepository`).
- **New `HackerRank1.Application/`**: services, DTOs, service interfaces, auth service.
- **New `HackerRank1.Infrastructure/`**: `LibraryContext`, repository implementations, migrations.
- **Test project**: `LibraryService.Integration.Test` project references updated to match new project structure; `using` directives updated.
- **Dependencies**: no new packages added to the solution (EF Core stays in Infrastructure, JwtBearer stays in API host).
- **Wire contract**: completely unchanged — same endpoints, same JSON, same status codes.
- **Database**: no schema changes, no new migrations.
