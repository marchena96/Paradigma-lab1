## Context

See proposal.md (Why) for motivation. Current state shaping the design:

- Single project `HackerRank1/` (net8.0, EF Core 8.0.2, Npgsql 8.0.2) with all concerns in one assembly.
- Two coexisting namespace families: `HackerRank1.*` (auth stack) and `LibraryService.WebAPI.*` (everything else).
- `Book`/`Library` entities declared inside `Data/LibraryContext.cs`; `JwtSettings` alone in `Entities/`.
- Services call `LibraryContext` directly; no repository abstraction.
- DTOs (`BookForm`, `LibraryForm`) barely used; controllers accept and return raw entities.
- `LibrariesService.Update` uses `SingleAsync` (throws → 500) when the library is missing.
- Tests use `WebApplicationFactory<Program>` with SQLite in-memory, import `LibraryService.WebAPI.*`.
- The `.sln` references `HackerRank1` and `LibraryService.Integration.Test`; orphan `IntegrationTest/` (net6.0) out of scope.

## Goals / Non-Goals

**Goals:**
- Split into four .csproj projects with compile-time enforced dependency rule: Domain, Application, Infrastructure, API host.
- Domain contains entities and repository interfaces with zero external package dependencies.
- Application contains service interfaces, DTOs, and service implementations depending only on Domain.
- Infrastructure contains DbContext, repository implementations, and migrations depending only on Domain + EF Core.
- API host contains controllers, Startup/Program, and JWT configuration depending on Application and Infrastructure.
- Introduce repository pattern with interface in Domain, implementation in Infrastructure.
- Controllers depend only on application-level DTOs; persistence entities never cross the HTTP boundary.
- Fix inconsistent 404 handling (PUT on missing library returns 404, not 500).
- Preserve wire contract, Swagger, JWT login, migrations/schema, and existing integration tests.

**Non-Goals:**
- Real user store / password hashing / enforcing `[Authorize]` on endpoints (auth stays as-is).
- Removing the orphan `IntegrationTest/` folder (out of scope).
- Adding a mapping library (AutoMapper, Mapster) — manual mapping.
- Changing the target framework or database provider.
- Modifying the database schema or generating new migrations.

## Decisions

### 1. Four separate .csproj projects (not single-project folder-based)

The core distinction from the existing `refactor-layered-architecture` change. Four projects:

```
HackerRank1.Domain/
  Entities/
    Book.cs
    Library.cs
  Interfaces/
    ILibraryRepository.cs
    IBookRepository.cs

HackerRank1.Application/
  Services/
    LibrariesService.cs
    BooksService.cs
    AuthenticationService.cs
    TokenGenerator.cs
  Interfaces/
    ILibrariesService.cs
    IBooksService.cs
    IAuthenticationService.cs
  DTOs/
    LibraryForm.cs
    LibraryResponse.cs
    BookForm.cs
    BookResponse.cs
    User.cs
    TokenResponse.cs

HackerRank1.Infrastructure/
  Data/
    LibraryContext.cs
  Repositories/
    LibraryRepository.cs
    BookRepository.cs
  Migrations/
    (existing files preserved)

HackerRank1/ (API host)
  Controllers/
    LibrariesController.cs
    BooksController.cs
    AuthController.cs
  Startup.cs
  Program.cs
  Configuration/
    JwtSettings.cs
```

- *Trade-off:* More project files and solution complexity, but compile-time enforcement of the dependency rule. In a single-project approach, a developer can accidentally reference any layer from anywhere — only code review catches it. With projects, the compiler catches it.

### 2. Project reference graph

```
HackerRank1.Domain          → (nothing)
HackerRank1.Application     → HackerRank1.Domain
HackerRank1.Infrastructure  → HackerRank1.Domain, EF Core packages
HackerRank1 (API)           → HackerRank1.Application, HackerRank1.Infrastructure
```

- *Alternative:* put EF Core in Application too — rejected, would leak persistence into the application layer.
- *Alternative:* have Infrastructure reference Application — rejected, would violate the dependency rule.

### 3. Unified root namespace `HackerRank1.*`

Retire `LibraryService.WebAPI.*`. All namespaces become `HackerRank1.<Layer>.<Subfolder>`:
- `HackerRank1.Domain.Entities`
- `HackerRank1.Application.Services`
- `HackerRank1.Infrastructure.Data`
- `HackerRank1.Presentation.Controllers` (or just `HackerRank1.Controllers`)

### 4. Repository pattern (interface in Domain, implementation in Infrastructure)

Domain defines `ILibraryRepository` and `IBookRepository` (async, entity-based). Infrastructure implements them over `LibraryContext`. This creates the seam that lets Application stay persistence-agnostic.

- *Alternative:* no repositories (status quo) — rejected, the dependency rule requires this abstraction boundary.

### 5. DTO-based application service contracts

Application services accept/return DTOs and signal "not found" with `null` (or `bool` for deletes). Controllers map to HTTP status codes.

- `ILibrariesService`: `GetAsync()` → `IEnumerable<LibraryResponse>`; `GetAsync(int id)` → `LibraryResponse?`; `AddAsync(LibraryForm)` → `LibraryResponse`; `UpdateAsync(int id, LibraryForm)` → `LibraryResponse?` (null = not found); `DeleteAsync(int id)` → `bool`.
- `IBooksService`: `GetAsync(int libraryId)` → `IEnumerable<BookResponse>`; `AddAsync(int libraryId, BookForm)` → `BookResponse?` (null = library not found).

### 6. Manual DTO mapping

Plain hand-written mapping between entities and DTOs. DTOs drop the decorative `[JsonProperty]` Newtonsoft attributes (ignored by System.Text.Json). Serialization uses ASP.NET Core defaults → camelCase output preserves `id`, `name`, `location`, `category`, `libraryId`.

### 7. Entity and context placement

- `Domain/Entities/Library.cs` and `Book.cs`: POCOs extracted from `LibraryContext.cs`.
- `Infrastructure/Data/LibraryContext.cs`: DbSets only; entity types declared in Domain.
- `Configuration/JwtSettings.cs`: stays in API host (it's configuration, not domain).

### 8. Migrations preserved as-is

Move the three migration files to `Infrastructure/Migrations/` byte-identical, keeping namespace `HackerRank1.Migrations`. EF Core discovers migrations by assembly/type, not folder. No schema change.

### 9. Auth stack placement

- `AuthenticationService` / `IAuthenticationService` → `Application/Services` + `Application/Interfaces`
- `TokenGenerator` (static, unchanged logic) → `Application/Services`
- `User` and `TokenResponse` record → `Application/DTOs`
- `AuthController` → API host `Controllers/`
- JWT config/validation wiring in `Startup.cs` unchanged

### 10. DI registration in Startup.cs

In the API host's `Startup.cs`:
- `AddScoped<ILibraryRepository, LibraryRepository>()`
- `AddScoped<IBookRepository, BookRepository>()`
- `AddTransient<ILibrariesService, LibrariesService>()`
- `AddTransient<IBooksService, BooksService>()`
- `AddScoped<IAuthenticationService, AuthenticationService>()`
- Keep the idempotency guard, pooled `LibraryContext`, JWT, CORS, Swagger as-is.

### 11. Test project updates

`LibraryService.Integration.Test` gets updated project references (must reference `HackerRank1` API host and transitively `HackerRank1.Domain` for entity types). `using` directives updated to new namespaces. All test logic unchanged.

### 12. Git branching strategy

Create a new branch (e.g., `feature/clean-architecture`) from the current HEAD. The existing `refactor-layered-architecture` change stays on its own branch. This change supersedes the layered approach but does not interfere with it.

## Risks / Trade-offs

- **More project overhead** → Four `.csproj` files, more references to manage. Mitigated by the project being small; the compile-time boundary enforcement outweighs the overhead.
- **Test project must reference multiple projects** → `LibraryService.Integration.Test` needs to reference the API host (for `Program`) and may need to reference Domain (for entity types in assertions). Mitigated by transitiveness of .NET project references.
- **Migration move breaks EF discovery** → Files moved byte-identical with unchanged namespace; verified by `dotnet ef migrations list` and startup `Migrate()`.
- **PUT behavior changes from 500 to 404** → Intended fix, not a regression. Called out so it is not mistaken for one.
- **Wire contract drifts between entity and DTO serialization** → DTO property names mirror entity names; integration tests confirm.
- **`Newtonsoft.Json` package reference becomes unused in API host** → Kept to honor "no dependency changes" constraint; can be removed later.

## Migration Plan

1. Create a new branch from current HEAD.
2. Add the three new .csproj projects (Domain, Application, Infrastructure).
3. Move files into their respective projects.
4. Update project references and namespace declarations.
5. Update Startup.cs DI registrations.
6. Update test project references and using directives.
7. Verify: `dotnet build` → `dotnet test` → `dotnet ef migrations list` → manual Swagger checks.
8. Rollback: `git checkout` back to the original branch.

## Open Questions

None. The .NET 6 vs .NET 8 discrepancy was resolved in the proposal. The branching strategy is decided. Remaining unknowns are deferrable to implementation.
