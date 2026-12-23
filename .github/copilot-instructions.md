# Copilot instructions

## Build, run, test, and format

Run commands from the repository root:

```powershell
dotnet restore CleanArchitecture.slnx
dotnet build CleanArchitecture.slnx
dotnet run --project Frameworks-API\Frameworks-API.csproj --launch-profile http
dotnet run --project Frameworks-API\Frameworks-API.csproj --launch-profile https
dotnet run --project FrameworksDrivers-Console\FrameworksDrivers-Console.csproj
dotnet test CleanArchitecture.slnx
dotnet format CleanArchitecture.slnx --verify-no-changes
```

The launch profiles use `http://localhost:5044` and `https://localhost:7111`; Scalar is available at `/scalar/v1` in Development. There are currently no test projects, so `dotnet test` has no repository tests to execute. For a single test after adding a test project:

```powershell
dotnet test <path-to-test-project.csproj> --filter "FullyQualifiedName~Namespace.Class.Method"
```

No separate linter is configured; `dotnet format ... --verify-no-changes` is the available formatting check.

## Architecture and data flow

This is a learning project implementing Clean Architecture ideas in a .NET 10 beer API. Duplicate routes and implementations are deliberate experiments; preserve their differences unless a task explicitly asks to consolidate them.

- `EnterpriseLayer` owns domain entities and behavior. `Beer` is persisted and includes the `IsStrongBeer()` domain operation. `Sale` and `Concept` model sales; `Sale.Total` is calculated from concept prices.
- `ApplicationLayer` contains the use cases and ports `IRepository<T>`, `IBeerRepository`, `ISaleRepository`, `IPresenter<TEntity,TOutput>`, and `IMapper<TRequest,TResponse,TEntity>`. Keep these ports free of references to adapter projects. `DefaultUseCase<TEntity,TOutput>` offers raw entity retrieval plus single-item and collection retrieval through a presenter. `AddBeerUseCase<TRequest,TResponse>` maps a request to `Beer`, validates name and alcohol range, checks name/style duplicates through `IBeerRepository`, persists, then maps the entity to a response DTO. `GenerateSaleUseCase<TRequest,TResponse>` validates sale concepts and persists a sale; `GetSalesUseCase<TRequest,TResponse>` retrieves a sale by ID, all sales, or sales in a date range.
- `InterfaceAdapters-Data` owns EF Core `AppDbContext`; it uses Npgsql for PostgreSQL, with Code First migrations stored in `InterfaceAdapters-Data/Migrations`. It maps `Beer` to the `Beer` table and maps domain `Sale` and `Concept` entities directly to the `Sale` and `Concept` tables. `Concept.Price` is calculated by the domain and ignored by EF; the sale date maps to the `CreationDate` column.
- `InterfaceAdapters-Repository` implements the application repository ports using EF Core. `GetByIdAsync` returns null for a missing ID; `ExistsByNameAndStyleAsync` checks for an existing beer by name and style; `SaleRepository` persists domain sales and executes supported `IRepositorySearch<Sale, Sale>` predicates in SQL.
- `InterfaceAdapters-Mappers` implements the application mapper port. `BeerMapper` creates a `Beer` from `CreateBeerRequest` (which has no ID) and maps the saved entity to `BeerResponse` (which includes the generated ID).
- `InterfaceAdapters-Presenters` implements presenter ports. `BeerPresenter` and `BeerDetailPresenter` map `Beer` to distinct list/detail view models.
- `InterfaceAdapters-Models` contains reusable transport DTOs such as `CreateBeerRequest`, `BeerResponse`, `SaleRequest`, and `SaleResponse`. They are transport models, not EF entities. `SaleRequest` contains `SaleConceptRequest` entries (`IdBeer`, `Quantity`, `UnitPrice`); `SaleResponse` includes generated sale ID, date, total, and concept responses.
- `Frameworks-API` is an executable composition root. It configures PostgreSQL via Npgsql, registers repositories, mappers, presenters, and use cases, installs `ExceptionMiddleware`, and maps HTTP routes. Sales DI includes `ISaleRepository` → `SaleRepository`, `IMapper<SaleRequest,SaleResponse,Sale>` → `SaleMapper`, `GenerateSaleUseCase<SaleRequest,SaleResponse>`, and `GetSalesUseCase<SaleRequest,SaleResponse>`. OpenAPI and Scalar are enabled in Development. It also registers `PostService` as a typed `HttpClient`, with its base URL read from `BaseUrlPosts`, and exposes `GET /posts` through `GetPostUseCase`.
- `FrameworksDrivers-Console` is a separate executable host. It configures PostgreSQL and dependency injection, invokes `DefaultUseCase<Beer, BeerViewModel>`, and writes presented beers to standard output. Run it with `dotnet run --project FrameworksDrivers-Console\FrameworksDrivers-Console.csproj`.
- `InterfaceAdapters-Adapters` defines the external-service client contract/DTO and maps external post DTOs to the domain `Post` entity through `PostExternalServiceAdapter`.
- `FrameworksDrivers-ExternalService` implements the HTTP client for the external posts endpoint; keep URL and HTTP/JSON details in this outer framework/driver project.

The solution groups projects visually under Application Business Rules, Enterprise Business Rules, Interface Adapters, and Frameworks & Drivers. These `.slnx` folders do not change project paths or dependency references.

Dependency direction is inward: the domain has no project dependencies; application references the domain; adapters implement application ports; the API references and composes implementations. Keep EF Core and PostgreSQL details outside the domain and application projects. `IBeerRepository` is declared in `ApplicationLayer`; its EF Core implementation belongs in `InterfaceAdapters-Repository`.

The mapper-based POST flow is `CreateBeerRequest` -> `AddBeerUseCase` (validation and duplicate check) -> `BeerMapper` -> `Beer` -> repository/EF Core -> `BeerResponse` with the generated ID. The direct POST maps and validates in the API and currently has a different validation path. `ExceptionMiddleware` translates application `ValidationException` to HTTP 400.

Current endpoint flows include:

- `GET /posts` invokes `GetPostUseCase`, which requests `Post` entities through `IExternalServiceAdapter<Post>`; the adapter maps the external DTOs returned by the HTTP service.
- `GET /beers` uses `BeerPresenter`; `GET /beers/raw` bypasses presenters and returns domain entities.
- `GET /beers/{id}` uses `BeerPresenter`; `GET /beers/raw/{id}` retrieves without a presenter and maps to `BeerResponse`.
- `GET /beerDetail/{id}` and `GET /beersDetails` use `BeerDetailPresenter` for detail/list view models.
- `POST /beers` maps `CreateBeerRequest` directly in the API; `POST /beers/mapper/` uses `CreateBeerRequest`, `BeerMapper`, and `AddBeerUseCase` to return `BeerResponse` with the generated ID.
- `POST /sales` uses `SaleRequest`, `GenerateSaleUseCase`, `SaleMapper`, and `ISaleRepository`; it returns `SaleResponse` with the generated ID.
- `GET /sales/{id}` returns one sale with its concepts or 404; `GET /sales` returns all sales; `GET /sales/date-range?startDate=...&endDate=...` filters by inclusive date bounds and returns 400 for a reversed range.
- `GET /sales/total-greater-than?total=...` searches for sales where `Sale.Total` is strictly greater than the supplied amount using `GetSalesUseCase.ExecuteAsync` and `IRepositorySearch<Sale, Sale>`.

These routes intentionally compare mapping and presentation styles. Response shapes and validation behavior differ; in particular, duplicate checking currently occurs in the mapper-based use case, not the direct POST. Do not silently consolidate or make them equivalent as incidental cleanup.

## Codebase-specific conventions

- All projects target `net10.0`, enable nullable reference types and implicit usings, and generally use namespaces matching their project `RootNamespace`.
- Keep reusable transport DTOs in `InterfaceAdapters-Models`, presenter output view models in `InterfaceAdapters-Presenters/ViewModels`, and mapping implementations in `InterfaceAdapters-Mappers`.
- Repositories and EF Core operate on domain entities; do not pass transport DTOs into the persistence layer. Sales map `Sale` and `Concept` directly with EF Core; maintain the existing `Sale`/`Concept` table names, `CreationDate` column, and shadow key/foreign key for concepts.
- IDs are integer keys generated by PostgreSQL. Creation request DTOs must not include an ID for the entity being created; after `SaveChangesAsync`, map the persisted entity to the response so the generated ID is returned. Sale concept requests do include `IdBeer` to identify the referenced beer.
- Both executable hosts use PostgreSQL connection string `DefaultConnection` (`Host=localhost;Port=5432;Database=CleanArchitectureBeers;Username=postgres`). Supply the password locally via `ConnectionStrings__DefaultConnection`; never commit credentials. Keep schema changes in EF Core Code First migrations under `InterfaceAdapters-Data/Migrations`. The API reads `BaseUrlPosts` for the external posts service and registers its `HttpClient` with that base URL.
