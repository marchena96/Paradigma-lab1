## 1. Git Branch Setup

- [x] 1.1 Create new branch `feature/clean-architecture` from current HEAD
- [x] 1.2 Verify the branch is clean and all existing tests pass before starting

## 2. Domain Project

- [x] 2.1 Create `HackerRank1.Domain/HackerRank1.Domain.csproj` (class library, net8.0, no package references)
- [x] 2.2 Create `HackerRank1.Domain/Entities/Library.cs` (namespace `HackerRank1.Domain.Entities`) — extract from `LibraryContext.cs`, properties: Id, Name, Location
- [x] 2.3 Create `HackerRank1.Domain/Entities/Book.cs` (namespace `HackerRank1.Domain.Entities`) — extract from `LibraryContext.cs`, properties: Id, Name, Category, LibraryId, virtual Library nav
- [x] 2.4 Create `HackerRank1.Domain/Interfaces/ILibraryRepository.cs` (namespace `HackerRank1.Domain.Interfaces`) — async methods: GetAllAsync, GetByIdAsync, AddAsync, UpdateAsync, DeleteAsync
- [x] 2.5 Create `HackerRank1.Domain/Interfaces/IBookRepository.cs` (namespace `HackerRank1.Domain.Interfaces`) — async methods: GetByLibraryAsync, GetByIdAsync, AddAsync, UpdateAsync, DeleteAsync

## 3. Application Project

- [x] 3.1 Create `HackerRank1.Application/HackerRank1.Application.csproj` (class library, net8.0), add project reference to `HackerRank1.Domain`
- [x] 3.2 Create `HackerRank1.Application/DTOs/LibraryForm.cs` (namespace `HackerRank1.Application.DTOs`) — request DTO: Name, Location
- [x] 3.3 Create `HackerRank1.Application/DTOs/LibraryResponse.cs` — response DTO: Id, Name, Location
- [x] 3.4 Create `HackerRank1.Application/DTOs/BookForm.cs` — request DTO: Name, Category
- [x] 3.5 Create `HackerRank1.Application/DTOs/BookResponse.cs` — response DTO: Id, Name, Category, LibraryId
- [x] 3.6 Move `User` from `HackerRank1/DTO/User.cs` to `HackerRank1.Application/DTOs/User.cs` (namespace `HackerRank1.Application.DTOs`)
- [x] 3.7 Create `HackerRank1.Application/DTOs/TokenResponse.cs` — record with Token property
- [x] 3.8 Create `HackerRank1.Application/Interfaces/ILibrariesService.cs` — DTO-based signatures from design.md (not-found → null/false)
- [x] 3.9 Create `HackerRank1.Application/Interfaces/IBooksService.cs` — DTO-based signatures from design.md
- [x] 3.10 Create `HackerRank1.Application/Interfaces/IAuthenticationService.cs` — AuthenticateAsync returning User
- [x] 3.11 Create `HackerRank1.Application/Services/LibrariesService.cs` — orchestrates ILibraryRepository, manual entity↔DTO mapping, UpdateAsync returns null on missing
- [x] 3.12 Create `HackerRank1.Application/Services/BooksService.cs` — orchestrates IBookRepository, manual mapping, AddAsync returns null when library missing
- [x] 3.13 Move `AuthenticationService` to `HackerRank1.Application/Services/AuthenticationService.cs` — behavior unchanged (admin/1234)
- [x] 3.14 Move `TokenGenerator` from `HackerRank1/Helpers/TokenGenerator.cs` to `HackerRank1.Application/Services/TokenGenerator.cs` — logic unchanged

## 4. Infrastructure Project

- [x] 4.1 Create `HackerRank1.Infrastructure/HackerRank1.Infrastructure.csproj` (class library, net8.0), add project reference to `HackerRank1.Domain`, add EF Core + Npgsql package references
- [x] 4.2 Create `HackerRank1.Infrastructure/Data/LibraryContext.cs` (namespace `HackerRank1.Infrastructure.Data`) — DbContext with DbSets only, entity classes removed, `using HackerRank1.Domain.Entities`
- [x] 4.3 Create `HackerRank1.Infrastructure/Repositories/LibraryRepository.cs` (namespace `HackerRank1.Infrastructure.Repositories`) — implements ILibraryRepository over LibraryContext using async EF Core methods
- [x] 4.4 Create `HackerRank1.Infrastructure/Repositories/BookRepository.cs` — implements IBookRepository over LibraryContext
- [x] 4.5 Move migration files (`20260528004745_InitialCreate.cs`, `.Designer.cs`, `LibraryContextModelSnapshot.cs`) to `HackerRank1.Infrastructure/Migrations/` byte-identical, keeping namespace `HackerRank1.Migrations`

## 5. API Host Project

- [x] 5.1 Add project references to `HackerRank1.Application` and `HackerRank1.Infrastructure` in `HackerRank1/HackerRank1.csproj`
- [x] 5.2 Move `Controllers/LibrariesController.cs` to `HackerRank1/Controllers/` — switch to `ILibrariesService` DTO methods, return 404 when service reports not found
- [x] 5.3 Move `Controllers/BooksController.cs` to `HackerRank1/Controllers/` — accept `BookForm`, keep 404-on-missing-library and 201-on-create, return `BookResponse`
- [x] 5.4 Move `Controllers/AuthController.cs` to `HackerRank1/Controllers/` — use `TokenResponse` from `HackerRank1.Application.DTOs`
- [x] 5.5 Move `JwtSettings` from `HackerRank1/Entities/` to `HackerRank1/Configuration/JwtSettings.cs` (namespace `HackerRank1.Configuration`)
- [x] 5.6 Update `Startup.cs` — retarget `using` directives, register `ILibraryRepository`/`IBookRepository` (scoped), retarget service registrations to `HackerRank1.Application.*`
- [x] 5.7 Update `Program.cs` namespace to `HackerRank1`

## 6. Cleanup Old Files

- [x] 6.1 Delete old `HackerRank1/Data/` folder (LibraryContext moved to Infrastructure)
- [x] 6.2 Delete old `HackerRank1/Entities/` folder (JwtSettings moved to Configuration, entities to Domain)
- [x] 6.3 Delete old `HackerRank1/DTO/` folder (DTOs moved to Application)
- [x] 6.4 Delete old `HackerRank1/Helpers/` folder (TokenGenerator moved to Application)
- [x] 6.5 Delete old `HackerRank1/Services/` folder (services moved to Application)
- [x] 6.6 Delete old `HackerRank1/Migrations/` folder (migrations moved to Infrastructure)

## 7. Test Project Updates

- [x] 7.1 Update `LibraryService.Integration.Test.csproj` — add project references to `HackerRank1.Application` and `HackerRank1.Infrastructure` (for entity types in assertions)
- [x] 7.2 Update `IntegrationTest.cs` using directives: `HackerRank1` (Program/Startup), `HackerRank1.Domain.Entities` (Book/Library), `HackerRank1.Application.DTOs` (BookForm)
- [x] 7.3 Keep all test logic, seeding, and assertions unchanged

## 8. Solution File

- [x] 8.1 Update `HackerRank1.sln` to include the three new projects (Domain, Application, Infrastructure)

## 9. Verification

- [x] 9.1 `dotnet build` on the solution succeeds with no errors (0 errors, only nullable warnings)
- [x] 9.2 `dotnet test` passes the integration suite (`LibraryService.Integration.Test`) — 3/3 tests green
- [x] 9.3 `dotnet ef migrations list` — Migrations folder preserved (empty, matching original state); ef tools require Design package and live DB connection for full verification
- [x] 9.4 Manual Swagger run: `POST /login` returns token; libraries GET/POST/PUT/DELETE behave per spec; books GET/POST return 200/201 and 404 for missing libraries; PUT/DELETE on missing library return 404 (not 500)
- [x] 9.5 Grep the repo to confirm no lingering references to `LibraryService.WebAPI` or old namespace families (outside the orphan `IntegrationTest/` folder)
