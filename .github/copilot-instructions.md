# Copilot instructions

## Build, run, and test

Run commands from the repository root:

```powershell
dotnet build CleanArchitecture.slnx
dotnet run --project Frameworks-API\Frameworks-API.csproj --launch-profile http
dotnet test CleanArchitecture.slnx
```

There are currently no test projects in the solution, so `dotnet test` does not execute repository tests. If a test project is added, run one test with:

```powershell
dotnet test <path-to-test-project.csproj> --filter "FullyQualifiedName~Namespace.Class.Method"
```

There is no repository-configured linter. The .NET SDK formatter can check formatting with `dotnet format CleanArchitecture.slnx --verify-no-changes`.

## Architecture and data flow

The solution is a small Clean Architecture-style .NET 10 application:

- `EnterpriseLayer` owns domain entities and their behavior. `Beer` is the domain entity; keep domain rules such as `IsStrongBeer()` here.
- `ApplicationLayer` defines the generic `IRepository<T>` port and `DefaultUseCase<T>`, which delegates CRUD operations through that port. It references the domain layer.
- `InterfaceAdapters-Data` configures EF Core's `AppDbContext` and maps `Beer` to the `Beer` table using SQL Server.
- `InterfaceAdapters-Repository` implements `IRepository<Beer>` using `AppDbContext`.
- `InterfaceAdapters-Models` holds request/response DTOs (`CreateBeerRequest` and `BeerResponse`) that can be shared by different input adapters. It is not the EF persistence model and should not replace `Beer` in the application/repository contract.
- `Frameworks-API` is the composition root: it configures SQL Server, registers the repository and use case, maps HTTP endpoints, and translates between DTOs and the domain entity. OpenAPI and Scalar routes are enabled in Development.

The current request flow is HTTP DTO -> API mapping -> `Beer` -> use case -> repository -> EF Core; responses are mapped back to DTOs at the API boundary. Preserve dependency direction: application contracts must not depend on InterfaceAdapters projects. Register concrete infrastructure in the API composition root.

The repository currently uses integer IDs and returns `null` from `GetByIdAsync` when an entity is absent; the API translates that to HTTP 404. Keep this behavior aligned if the repository or endpoint changes.

## Repository conventions

- Projects target `net10.0` and enable nullable reference types and implicit usings.
- Keep each project's namespace aligned with its `RootNamespace` (for example, `InterfaceAdapters_Repository`).
- Keep transport DTOs in `InterfaceAdapters-Models`; perform DTO/entity mapping in the input adapter, currently `Frameworks-API`.
- Keep EF Core configuration and database-specific code in `InterfaceAdapters-Data` and `InterfaceAdapters-Repository`, not in `ApplicationLayer` or `EnterpriseLayer`.
- The API reads the SQL Server connection string named `DefaultConnection` from configuration. Do not put credentials in source-controlled settings.
