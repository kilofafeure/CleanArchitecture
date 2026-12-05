# Copilot instructions

## Build, run, test, and format

Run commands from the repository root:

```powershell
dotnet restore CleanArchitecture.slnx
dotnet build CleanArchitecture.slnx
dotnet run --project Frameworks-API\Frameworks-API.csproj --launch-profile http
dotnet run --project Frameworks-API\Frameworks-API.csproj --launch-profile https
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

- `EnterpriseLayer` owns domain entities and behavior. `Beer` is persisted and includes the `IsStrongBeer()` domain operation.
- `ApplicationLayer` contains the use cases and ports `IRepository<T>`, `IBeerRepository`, `IPresenter<TEntity,TOutput>`, and `IMapper<TRequest,TResponse,TEntity>`. Keep these ports free of references to adapter projects. `DefaultUseCase<TEntity,TOutput>` offers raw entity retrieval plus single-item and collection retrieval through a presenter. `AddBeerUseCase<TRequest,TResponse>` maps a request to `Beer`, validates name and alcohol range, checks name/style duplicates through `IBeerRepository`, persists, then maps the entity to a response DTO.
- `InterfaceAdapters-Data` owns EF Core `AppDbContext`; it maps the domain `Beer` entity to SQL Server's `Beer` table.
- `InterfaceAdapters-Repository` implements `IRepository<Beer>` and `IBeerRepository` using EF Core. `GetByIdAsync` returns null for a missing ID; `ExistsByNameAndStyleAsync` checks for an existing beer by name and style.
- `InterfaceAdapters-Mappers` implements the application mapper port. `BeerMapper` creates a `Beer` from `CreateBeerRequest` (which has no ID) and maps the saved entity to `BeerResponse` (which includes the generated ID).
- `InterfaceAdapters-Presenters` implements presenter ports. `BeerPresenter` and `BeerDetailPresenter` map `Beer` to distinct list/detail view models.
- `InterfaceAdapters-Models` contains reusable `CreateBeerRequest` and `BeerResponse` DTOs. They are transport models, not EF entities.
- `Frameworks-API` is the composition root. It configures SQL Server, registers repositories, mapper, presenters and use cases, installs `ExceptionMiddleware`, and maps HTTP routes. OpenAPI and Scalar are enabled in Development.

Dependency direction is inward: the domain has no project dependencies; application references the domain; adapters implement application ports; the API references and composes implementations. Keep EF Core and SQL Server details outside the domain and application projects. `IBeerRepository` is declared in `ApplicationLayer`; its EF Core implementation belongs in `InterfaceAdapters-Repository`.

The mapper-based POST flow is `CreateBeerRequest` -> `AddBeerUseCase` (validation and duplicate check) -> `BeerMapper` -> `Beer` -> repository/EF Core -> `BeerResponse` with the generated ID. The direct POST maps and validates in the API and currently has a different validation path. `ExceptionMiddleware` translates application `ValidationException` to HTTP 400.

Current alternative endpoint flows include:

- `GET /beers` uses `BeerPresenter`; `GET /beers/raw` bypasses presenters and returns domain entities.
- `GET /beers/{id}` uses `BeerPresenter`; `GET /beers/raw/{id}` retrieves without a presenter and maps to `BeerResponse`.
- `GET /beerDetail/{id}` and `GET /beersDetails` use `BeerDetailPresenter` for detail/list view models.
- `POST /beers` maps `CreateBeerRequest` directly in the API; `POST /beers/mapper/` uses `CreateBeerRequest`, `BeerMapper`, and `AddBeerUseCase` to return `BeerResponse` with the generated ID.

These routes intentionally compare mapping and presentation styles. Response shapes and validation behavior differ; in particular, duplicate checking currently occurs in the mapper-based use case, not the direct POST. Do not silently consolidate or make them equivalent as incidental cleanup.

## Codebase-specific conventions

- All projects target `net10.0`, enable nullable reference types and implicit usings, and generally use namespaces matching their project `RootNamespace`.
- Keep reusable transport DTOs in `InterfaceAdapters-Models`, presenter output view models in `InterfaceAdapters-Presenters/ViewModels`, and mapping implementations in `InterfaceAdapters-Mappers`.
- Repository and EF Core operate on `EnterpriseLayer.Beer`; do not pass transport DTOs into the persistence layer.
- IDs are integer keys generated by SQL Server. Creation request DTOs must not include an ID; after `SaveChangesAsync`, map the persisted entity to the response so the generated ID is returned.
- The API reads SQL Server connection string `DefaultConnection` from configuration. Keep machine-specific connection details and credentials out of committed configuration.
