## 1. Domain layer

- [x] 1.1 Create `HackerRank1/Domain/Entities/Library.cs` (namespace `HackerRank1.Domain.Entities`), extracted unchanged from `LibraryContext.cs` (Id, Name, Location).
- [x] 1.2 Create `HackerRank1/Domain/Entities/Book.cs` (namespace `HackerRank1.Domain.Entities`), extracted unchanged from `LibraryContext.cs` (Id, Name, Category, LibraryId, virtual Library nav).
- [x] 1.3 Create `HackerRank1/Domain/Interfaces/ILibraryRepository.cs` (namespace `HackerRank1.Domain.Interfaces`) with async methods: `GetAllAsync()`, `GetByIdAsync(int id)`, `AddAsync(Library)`, `UpdateAsync(Library)`, `DeleteAsync(Library)`.
- [x] 1.4 Create `HackerRank1/Domain/Interfaces/IBookRepository.cs` with async methods: `GetByLibraryAsync(int libraryId)`, `GetByIdAsync(int id)`, `AddAsync(Book)`, `UpdateAsync(Book)`, `DeleteAsync(Book)`.
- [x] 1.5 Verify `HackerRank1/Domain` has no references to `Infrastructure`, `Application`, or `Presentation` namespaces.

## 2. Infrastructure layer

- [x] 2.1 Create `HackerRank1/Infrastructure/Data/LibraryContext.cs` (namespace `HackerRank1.Infrastructure.Data`) containing only the DbContext with `Libraries` and `Books` DbSets (entity classes removed; `using HackerRank1.Domain.Entities`).
- [x] 2.2 Create `HackerRank1/Application/Configuration/JwtSettings.cs` (namespace `HackerRank1.Application.Configuration`) — move `JwtSettings` from `Entities/JwtSettings.cs` unchanged. *(Decision: originally planned for `Infrastructure/Configuration`, but both consumers (`TokenGenerator` in Application, `AuthController` in Presentation) are outside Infrastructure and Infrastructure never uses it. Relocated to Application so tasks 3.10/4.4 layer rules hold. Approved during apply.)*
- [x] 2.3 Create `HackerRank1/Infrastructure/Repositories/LibraryRepository.cs` (namespace `HackerRank1.Infrastructure.Repositories`) implementing `ILibraryRepository` over `LibraryContext` using async EF Core methods.
- [x] 2.4 Create `HackerRank1/Infrastructure/Repositories/BookRepository.cs` implementing `IBookRepository` over `LibraryContext` using async EF Core methods.
- [x] 2.5 Move the three migration files (`20260528004745_InitialCreate.cs`, `20260528004745_InitialCreate.Designer.cs`, `LibraryContextModelSnapshot.cs`) from `Migrations/` to `Infrastructure/Migrations/` byte-identical, keeping namespace `HackerRank1.Migrations`. *(Decision: the `using LibraryService.WebAPI.Data;` line in the Designer + Snapshot was updated to `using HackerRank1.Infrastructure.Data;` so `[DbContext(typeof(LibraryContext))]` still compiles once the old namespace is retired; everything else is byte-identical. Approved during apply.)*
- [x] 2.6 Confirm `Infrastructure` depends only on `Domain` (and EF Core/System), never on `Application` or `Presentation`.

## 3. Application layer

- [x] 3.1 Create `Application/DTOs/LibraryForm.cs` (request: Name, Location) and `LibraryResponse.cs` (Id, Name, Location), namespace `HackerRank1.Application.DTOs`, no `[JsonProperty]` attributes.
- [x] 3.2 Create `Application/DTOs/BookForm.cs` (request: Name, Category) and `BookResponse.cs` (Id, Name, Category, LibraryId), namespace `HackerRank1.Application.DTOs`.
- [x] 3.3 Move `User` from `DTO/User.cs` to `Application/DTOs/User.cs` (namespace `HackerRank1.Application.DTOs`) and add `TokenResponse` record (Token) to `Application/DTOs`.
- [x] 3.4 Create `Application/Interfaces/ILibrariesService.cs` and `Application/Interfaces/IBooksService.cs` with the DTO-based signatures from design.md Decision 4 (not-found → null/false).
- [x] 3.5 Create `Application/Interfaces/IAuthenticationService.cs` (namespace `HackerRank1.Application.Interfaces`) — moved from `Services/AuthenticationService.cs`.
- [x] 3.6 Create `Application/Services/LibrariesService.cs` orchestrating `ILibraryRepository` with manual entity↔DTO mapping; `UpdateAsync(id, form)` returns null when the library is missing instead of throwing.
- [x] 3.7 Create `Application/Services/BooksService.cs` orchestrating `IBookRepository` with manual mapping; `AddAsync(libraryId, form)` returns null when the library is missing.
- [x] 3.8 Move `AuthenticationService` to `Application/Services/AuthenticationService.cs` (behavior unchanged: admin/1234).
- [x] 3.9 Move `TokenGenerator` from `Helpers/TokenGenerator.cs` to `Application/Services/TokenGenerator.cs` (namespace `HackerRank1.Application.Services`, logic unchanged).
- [x] 3.10 Verify `Application` depends only on `Domain` (entities + repository interfaces), never on `Infrastructure` or `Presentation`.

## 4. Presentation layer

- [x] 4.1 Move `Controllers/AuthController.cs` to `Presentation/Controllers/AuthController.cs` (namespace `HackerRank1.Presentation.Controllers`); use `TokenResponse` from `Application.DTOs`.
- [x] 4.2 Move `Controllers/LibrariesController.cs` to `Presentation/Controllers/LibrariesController.cs`; switch to `ILibrariesService` DTO methods and return 404 when `GetAsync(id)`/`UpdateAsync`/`DeleteAsync` report not found.
- [x] 4.3 Move `Controllers/BooksController.cs` to `Presentation/Controllers/BooksController.cs`; accept `BookForm`, keep 404-on-missing-library and 201-on-create, return `BookResponse`.
- [x] 4.4 Verify no controller references `Infrastructure` or entity types on the HTTP boundary.

## 5. Composition root and project cleanup

- [x] 5.1 Delete old folders/files: `Controllers/`, `Services/`, `Data/LibraryContext.cs`, `Entities/JwtSettings.cs`, `DTO/`, `Helpers/TokenGenerator.cs`, and the original `Migrations/` directory.
- [x] 5.2 Update `Startup.cs` (namespace `HackerRank1`): new `using` directives, register `ILibraryRepository`/`IBookRepository` (scoped), retarget service registrations to `HackerRank1.Application.*`; keep the JwtSettings idempotency guard, pooled context, JWT, CORS, and Swagger sections.
- [x] 5.3 Update `Program.cs` namespace to `HackerRank1`; hosting model unchanged.

## 6. Test project

- [x] 6.1 Update `LibraryService.Integration.Test/IntegrationTest.cs` `using` directives: `HackerRank1` (Program/Startup), `HackerRank1.Domain.Entities` (Book/Library), `HackerRank1.Application.DTOs` (BookForm); keep all tests, seeding, and assertions unchanged. *(Also added `using HackerRank1.Infrastructure.Data;` so `LibraryContext` resolves.)*

## 7. Verification

- [x] 7.1 `dotnet build` on the solution succeeds with no errors.
- [x] 7.2 `dotnet test` passes the integration suite (`LibraryService.Integration.Test`). *(Fixed a pre-existing regression to get here: `BookForm.Category` was made nullable (`string?`) per the spec's "optional category" — the suite was already failing on `main` because a later commit changed `Category` from `string?` to `string`, making `[ApiController]` validation require it. Approved during apply.)*
- [x] 7.3 `dotnet ef migrations list` shows the single `InitialCreate` migration and `--json` reports no pending model changes (migrations preserved). *(Verified: `migrations list --json` → only `InitialCreate`; `has-pending-model-changes` → "No changes"; a throwaway probe migration generated an empty `Up`/`Down`, then was removed cleanly. The DB itself was unreachable from this environment, so `applied` is `null`.)*
- [x] 7.4 Manual Swagger run: `POST /login` returns a token; libraries GET/POST/PUT/DELETE behave per spec; books GET/POST return 200/201 and 404 for missing libraries; PUT/DELETE on a missing library return 404 (not 500). *(Verified through the live HTTP stack via WebApplicationFactory + in-memory SQLite: added permanent tests `TestLogin_ValidCredentials_ReturnsToken` (200 + token), `TestLogin_InvalidCredentials_ReturnsUnauthorized` (401), `TestGetLibraries_ReturnsList` (200), `TestLibraries_Crud` (POST 200 / GET 200 / PUT 204 / DELETE 204 / GET-after-delete 404), `TestUpdateLibrary_Missing_ReturnsNotFound` (PUT missing → 404, the regression fix), and `TestSwagger_IsAvailable` (200). All 9 tests pass. The literal app run was impossible: the Supabase pooler rejects the tenant (`ENOTFOUND tenant/user ... not found`) from this environment, and the direct host does not resolve. This verification also surfaced a pre-existing login bug: `User.Role` was non-nullable, so `[ApiController]` validation rejected a spec-shaped `{email, password}` body with 400; made `Role` nullable (`string?`) — it is server-assigned and never sent by clients.)*
- [x] 7.5 Grep the repo to confirm no lingering references to `LibraryService.WebAPI` or the old `HackerRank1.Services`/`HackerRank1.Helpers` namespaces (outside the orphan `IntegrationTest/` folder). *(Only remaining hits are the string literals inside the two generated migration files, which are the approved task 2.5 exception and do not affect compile or runtime.)*
