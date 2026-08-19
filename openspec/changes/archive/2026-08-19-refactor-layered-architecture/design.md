## Context

See proposal.md (Why) for motivation. Current state shaping the design:

- Single project `HackerRank1/` (net8.0, EF Core 8.0.2, Npgsql 8.0.2) with classic layering but no repositories; services call `LibraryContext` directly.
- Two coexisting namespaces: `HackerRank1.*` (auth stack) and `LibraryService.WebAPI.*` (controllers, services, data, DTOs). Mixed file-scoped and block-scoped styles.
- `Book`/`Library` entities are declared inside `Data/LibraryContext.cs`; `JwtSettings` sits alone in `Entities/`.
- DTOs (`BookForm`, `LibraryForm`) are barely used; controllers accept and return raw entities. `LibraryForm` is unused entirely.
- `LibrariesService.Update` uses `SingleAsync` (throws → 500) when the library is missing; `BooksService` has `Update`/`Delete` with no endpoints.
- Tests (`LibraryService.Integration.Test`, net8.0, xUnit + WebApplicationFactory) swap the context for in-memory SQLite and import `LibraryService.WebAPI.*`.
- The `.sln` references only `HackerRank1` and `LibraryService.Integration.Test`; `IntegrationTest/` (net6.0) is an orphan, out of scope.
- The suggested structure in the requirements implies a single project organized into layer folders, not a project split.

## Goals / Non-Goals

**Goals:**
- Split the project into Presentation / Application / Domain / Infrastructure folders with matching namespaces and inward-only dependency direction.
- Introduce repository abstractions (Domain) + EF Core implementations (Infrastructure); application services orchestrate them.
- Controllers depend only on application services and DTOs; persistence entities never cross the HTTP boundary.
- Fix the inconsistent 404 handling (notably `PUT` on a missing library).
- Preserve the wire contract, Swagger, JWT login, migrations/schema, and the existing integration tests (green).

**Non-Goals:**
- Splitting into separate .csproj projects (out of scope; would rewrite the .sln, both test projects, and every reference).
- A real user store / password hashing / enforcing `[Authorize]` on endpoints (auth behavior stays exactly as today).
- Removing the orphan `IntegrationTest/` folder or touching the `LibraryService.Integration.Test/IntegrationTest.cs` file beyond the minimal namespace/DTO fixes needed to compile.
- Adding a mapping library (e.g. AutoMapper) or changing the target framework.
- Compiler-enforced layer boundaries (e.g. project references); enforced by convention here.

## Decisions

### 1. Single project, folder-based layers (not project split)
Keep one project; add `Presentation/`, `Application/`, `Domain/`, `Infrastructure/` folders. Namespaces become `HackerRank1.<Layer>.<Subfolder>`. All files stay SDK-style auto-included; `.sln` and test project references unchanged at the project level.
- *Alternative considered:* separate projects per layer — stronger compile-time boundary enforcement, but a large structural rewrite, more churn, and it contradicts the suggested minimal structure. Rejected.
- *Trade-off:* dependency direction is enforced by convention, not the compiler. Mitigated by naming discipline and code review (see Risks).

### 2. Unified root namespace `HackerRank1.*`
Retire `LibraryService.WebAPI.*` and the existing `HackerRank1.*` split; everything lives under `HackerRank1.*` matching the assembly name. `Program.cs`/`Startup.cs` move to namespace `HackerRank1`.
- *Alternative:* keep `LibraryService.WebAPI.*` as the root. Rejected — it leaves the namespace inconsistent with the project name and does not unify anything.

### 3. Repository pattern
`Domain/Interfaces` defines `ILibraryRepository` and `IBookRepository` (async, entity-based). `Infrastructure/Repositories` implements them over `LibraryContext` with async EF methods (`AddAsync`, `SaveChangesAsync`, etc.). Repositories are registered scoped.
- *Alternative:* no repositories (status quo). Rejected — the change explicitly requires the pattern and it is the seam that lets Application stay persistence-agnostic.

### 4. DTO-based application service contracts
Application services accept/return DTOs and signal "not found" with `null` (or `false` for deletes); controllers map that to 404. This replaces the controller-side `Get(...).FirstOrDefault()` existence checks and fixes the `SingleAsync` → 500 bug.
- `ILibrariesService`: `GetAsync()` → `IEnumerable<LibraryResponse>`; `GetAsync(int id)` → `LibraryResponse?`; `AddAsync(LibraryForm)` → `LibraryResponse`; `UpdateAsync(int id, LibraryForm)` → `LibraryResponse?` (null = not found); `DeleteAsync(int id)` → `bool`.
- `IBooksService`: `GetAsync(int libraryId)` → `IEnumerable<BookResponse>`; `AddAsync(int libraryId, BookForm)` → `BookResponse?` (null = library not found). The controller still verifies library existence first (via `ILibrariesService`), preserving today's route semantics.

### 5. Manual DTO mapping
Plain hand-written mapping between entities and DTOs; no mapping library.
- DTOs drop the decorative `[JsonProperty]` Newtonsoft attributes (ignored by System.Text.Json anyway). Serialization uses ASP.NET Core defaults → camelCase output preserves `id`, `name`, `location`, `category`, `libraryId`.

### 6. Entity and context placement
- `Domain/Entities/Library.cs` and `Book.cs`: POCOs extracted unchanged from `LibraryContext.cs` (keep the `virtual Library` navigation property).
- `Infrastructure/Data/LibraryContext.cs`: DbSets only; entity types no longer declared inline.
- `Application/Configuration/JwtSettings.cs`: moved from `Entities/`. *(Revised during apply: originally planned for `Infrastructure/Configuration`, but both consumers live outside Infrastructure — `TokenGenerator` (Application) and `AuthController` (Presentation) — and Infrastructure never uses it. Placing it in Application keeps tasks 3.10 and 4.4's layer rules intact.)*

### 7. Migrations preserved as-is
Move the three files (`20260528004745_InitialCreate.cs`, `.Designer.cs`, `LibraryContextModelSnapshot.cs`) to `Infrastructure/Migrations/` **byte-identical**, keeping their namespace `HackerRank1.Migrations`. EF Core discovers migrations by assembly/type, not folder, so runtime `Migrate()` and `dotnet ef migrations list` are unaffected. No schema change; the existing Supabase tables are never touched.
- *Alternative:* regenerate migrations under a new namespace. Rejected — risks accidental `EnsureDeleted`/recreate and changes schema provenance.

### 8. Auth stack placement
`AuthenticationService`/`IAuthenticationService` → `Application/Services` + `Application/Interfaces`; `TokenGenerator` (static, unchanged logic) → `Application/Services`; `User` and the `TokenResponse` record (currently declared inline in `AuthController.cs`) → `Application/DTOs`; `AuthController` → `Presentation/Controllers`. JWT config/validation wiring in `Startup.cs` unchanged.

### 9. DI registration in `Startup.cs`
- `AddScoped<ILibraryRepository, LibraryRepository>()`, `AddScoped<IBookRepository, BookRepository>()`.
- `AddTransient<ILibrariesService, LibrariesService>()`, `AddTransient<IBooksService, BooksService>()` (existing lifetimes kept), `AddScoped<IAuthenticationService, AuthenticationService>()`.
- Keep the idempotency guard (`services.Any(... JwtSettings)`), the pooled `LibraryContext`, JWT, CORS, and Swagger sections as-is.

### 10. Test project updates
`LibraryService.Integration.Test/IntegrationTest.cs` gets updated `using` directives (`HackerRank1` for `Program`/`Startup`; `HackerRank1.Domain.Entities` for `Book`/`Library`; `HackerRank1.Application.DTOs` for `BookForm`) and deserializes into `Book` (entity) — Newtonsoft maps camelCase JSON by name, so the assertions remain valid. No test logic changes.
- *Note:* the README lists this file as "read-only" (inherited from the original challenge). The refactor requires a minimal edit; this supersedes that note.

## Risks / Trade-offs

- **Test file touched despite README "read-only" note** → The edit is limited to `using`/type-name changes; all assertions and HTTP calls stay identical. Flagged in the proposal for review.
- **Migration move breaks EF discovery** → Files are moved byte-identical with unchanged namespace; verified via `dotnet ef migrations list` and startup `Migrate()`.
- **Wire contract drifts between entity and DTO serialization** → DTO property names mirror entity names; existing integration tests (which exercise real HTTP + JSON) and manual Swagger checks confirm.
- **PUT behavior changes from 500 to 404** → Intended spec change (see spec "Consistent missing-resource handling"); called out so it is not mistaken for a regression.
- **Layer boundaries not compiler-enforced** → Mitigated by namespace naming, code review, and the small codebase; explicit non-goal.
- **`Newtonsoft.Json` package reference becomes unused in the main project** → Kept to honor the "no dependency changes" constraint; can be removed in a later cleanup change.

## Migration Plan

1. Apply changes in place; no DB migration is generated and no schema changes are applied to Supabase.
2. Verification order: `dotnet build` → `dotnet test` (integration suite) → `dotnet ef migrations list` (confirms migrations still detected, no pending changes) → run app + manual Swagger checks of `/login`, libraries CRUD (incl. PUT/DELETE 404s), and books endpoints.
3. Rollback: single `git revert` of the refactor commit; no data/DB impact since schema is untouched.

## Open Questions

None. The .NET 6 vs .NET 8 discrepancy was resolved in the proposal (keep net8.0); the read-only test file handling is decided above; remaining unknowns are deferrable to implementation.
