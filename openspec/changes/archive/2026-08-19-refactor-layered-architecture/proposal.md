## Why

The API is functional but unstructured: entities are defined inside the `LibraryContext.cs` file, two competing namespaces coexist (`HackerRank1.*` for the auth stack, `LibraryService.WebAPI.*` for everything else), controllers accept and return persistence entities directly while the existing DTOs go unused, and error handling is inconsistent (e.g. `PUT api/libraries/{id}` on a missing library raises a `SingleAsync` exception and returns 500 instead of 404). This makes the wire contract impossible to stabilize, persistence impossible to swap, and the codebase hard to extend.

## What Changes

- Reorganize `HackerRank1/` into four layers (folders + namespaces), keeping a single project: `Presentation`, `Application`, `Domain`, `Infrastructure`.
- Move `Book` and `Library` entities into `Domain/Entities` (POCO shape unchanged). Move `LibraryContext` into `Infrastructure/Data` and the existing migrations into `Infrastructure/Migrations` (files preserved as-is).
- Introduce repository interfaces in `Domain` and concrete EF Core implementations in `Infrastructure`. Application services orchestrate repositories; controllers depend only on application-level abstractions and DTOs.
- Add request/response DTOs for libraries and books so controllers no longer expose persistence entities. JSON field names (`id`, `name`, `category`, `libraryId`, `location`) stay identical to today, so the on-the-wire contract is preserved.
- Retire the `HackerRank1.*` namespace: the auth stack (`User`, `JwtSettings`, `TokenGenerator`, `AuthenticationService`, `AuthController`) moves into the layered namespaces. `HackerRank1.Domain|Application|Infrastructure|Presentation` become the only namespaces.
- Make missing-resource handling consistent: controllers return 404 on any operation targeting a nonexistent library/book (fixes the current 500 on `PUT`).
- Update `Startup.cs`/`Program.cs` DI registrations and the `LibraryService.Integration.Test` project so the solution still builds and tests stay green.
- Keep unchanged: all endpoints and routes, status codes, JSON shapes, Swagger, JWT login behavior, the `InitialCreate` migration and DB schema, and the stack (`.NET 8`, EF Core 8, Npgsql, Supabase/PostgreSQL).

> Note on stack: the requirement text says ".NET 6 / EF Core 6" but the repository targets `net8.0` with EF Core 8.0.2, Npgsql 8.0.2, and JwtBearer 8.0.16. Downgrading would break packages and existing functionality, so the refactor keeps `.NET 8 / EF Core 8` (requirement: "ensure the project builds successfully" and "do not delete working functionality").

## Capabilities

### New Capabilities
- `library-management`: the HTTP API contract for libraries, books, and JWT login — endpoints, request/response DTO shapes, status codes, no persistence-entity exposure, and consistent 404 handling for missing resources.

### Modified Capabilities
- None. `openspec/specs` is currently empty; this change introduces the first spec for the project.

## Impact

- **`HackerRank1/`**: widespread file moves and namespace renames across `Controllers/`, `Services/`, `Data/`, `Entities/`, `DTO/`, `Helpers/`, `Migrations/`. No file content behavior changes beyond the 404 fix and DTO wiring.
- **`HackerRank1/Startup.cs` / `Program.cs`**: DI registrations retarget the new types; hosting model stays legacy (`UseStartup`).
- **`LibraryService.Integration.Test/`**: `using` directives and DTO references updated to the new namespaces so the suite still builds and passes. Note: the README lists `IntegrationTest.cs` as "read-only" (inherited from the original challenge); the refactor requires a minimal update to that file's imports, superseding the note.
- **`IntegrationTest/` (net6.0)**: untouched — it is not referenced by the `.sln` and is out of scope.
- **Dependencies**: none added or removed; no mapping library introduced (manual mapping).
- **`openspec/specs/`**: gains a first `library-management` capability spec when this change is archived.
