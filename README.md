# Clean Architecture - proyecto de aprendizaje

Este repositorio es un proyecto didáctico para aprender y experimentar con los principios de Clean Architecture usando .NET 10. La aplicación gestiona cervezas y permite observar cómo se separan el dominio, los casos de uso, la persistencia y los mecanismos de entrada/salida.

No pretende ser una plantilla de producción: incluye operaciones duplicadas deliberadamente para comparar distintas formas de mapear y presentar los datos. Mantener variantes ayuda a aprender sus diferencias; en una aplicación real normalmente se elegiría un flujo coherente y se retirarían las alternativas que ya no se necesitan.

## Estructura

- **EnterpriseLayer**: entidades y reglas de dominio. `Beer` contiene los datos de la cerveza y comportamiento propio del dominio; `Sale` y `Concept` representan una venta y sus conceptos, y `Sale` calcula el total.
- **ApplicationLayer**: contratos y casos de uso. Define abstracciones como `IRepository<T>`, los contratos especializados `IBeerRepository` e `ISaleRepository`, `IMapper<TRequest, TResponse, TEntity>` e `IPresenter<TEntity, TOutput>`. `AddBeerUseCase` valida los datos y coordina la comprobación de duplicados; `GenerateSaleUseCase` valida los conceptos y coordina la creación de ventas, mientras que `GetSalesUseCase` obtiene ventas por ID, todas las ventas o por intervalo de fechas.
- **InterfaceAdapters-Data**: contexto de Entity Framework Core, configuración de persistencia con PostgreSQL (Npgsql) y migraciones Code First. `Sale` y `Concept` se mapean directamente a las tablas `Sale` y `Concept`; los DTO siguen separados de las entidades persistidas.
- **InterfaceAdapters-Repository**: implementación de los contratos de repositorio usando el contexto de datos; consulta si ya existe una cerveza con el mismo nombre y estilo y persiste/consulta ventas y sus conceptos.
- **InterfaceAdapters-Mappers**: conversión entre los DTO de petición/respuesta y las entidades de dominio.
- **InterfaceAdapters-Models**: modelos de petición y respuesta que pueden compartirse entre distintos adaptadores de entrada. `CreateBeerRequest` y `SaleRequest` no incluyen IDs de entidades raíz; `BeerResponse` y `SaleResponse` incluyen el ID generado.
- **InterfaceAdapters-Presenters**: transformación de entidades a modelos de presentación. `BeerPresenter` produce una vista resumida y `BeerDetailPresenter` añade detalles derivados de la entidad, como el color y un mensaje según la graduación.
- **InterfaceAdapters-Adapters**: puerto para el servicio externo y adaptador que transforma los DTO externos en entidades `Post` para la aplicación.
- **Frameworks-API**: API HTTP, configuración de dependencias y composición de las implementaciones. Su middleware convierte las excepciones de validación de la aplicación en respuestas HTTP 400. También configura el cliente HTTP tipado para el servicio externo y expone `GET /posts`.
- **FrameworksDrivers-Console**: host ejecutable de consola que configura sus dependencias y PostgreSQL, ejecuta el caso de uso de listado y escribe las cervezas presentadas en la consola.
- **FrameworksDrivers-ExternalService**: implementación HTTP del servicio externo; obtiene y deserializa publicaciones.

En el Explorador de soluciones, los proyectos se agrupan visualmente bajo `Application Business Rules`, `Enterprise Business Rules`, `Interface Adapters` y `Frameworks & Drivers`. Estas carpetas no cambian su ubicación física ni sus referencias.

El flujo del POST con mapper es: API recibe `CreateBeerRequest` → `AddBeerUseCase` valida nombre y graduación, y comprueba duplicidad por nombre/estilo → `BeerMapper` convierte el DTO en `Beer` → el repositorio guarda la entidad → el mapper crea `BeerResponse` con el ID generado.

El flujo de ventas es: API recibe `SaleRequest` con una lista de conceptos → `GenerateSaleUseCase` valida que haya conceptos y que cada ID de cerveza, cantidad y precio unitario sean positivos → `SaleMapper` crea `Sale` y sus `Concept` → `ISaleRepository` persiste las entidades de dominio mapeadas directamente por EF Core → el mapper devuelve `SaleResponse` con el ID generado. `Sale.Total` se calcula a partir de los conceptos. Las búsquedas con `IRepositorySearch<Sale, Sale>` aplican en SQL los predicados que EF Core pueda traducir.

## Endpoints y variantes didácticas

La API mantiene rutas con operaciones similares que ilustran enfoques distintos:

- `GET /beers`: lista usando el presenter resumido (`BeerViewModel`).
- `GET /beers/raw`: lista sin aplicar presenter y devuelve entidades de dominio.
- `GET /beers/{id}`: obtiene una cerveza por ID usando el presenter resumido.
- `GET /beers/raw/{id}`: consulta por ID sin presenter y convierte la entidad a `BeerResponse`.
- `GET /beersDetails`: lista usando `BeerDetailPresenter` (`BeerDetailViewModel`).
- `GET /beerDetail/{id}`: obtiene una cerveza por ID usando `BeerDetailPresenter`.
- `GET /posts`: obtiene publicaciones del servicio externo y las transforma a entidades de aplicación.
- `POST /sales`: crea una venta; recibe `SaleRequest` con `concepts` (cada concepto contiene `idBeer`, `quantity` y `unitPrice`) y devuelve `SaleResponse` con el ID generado.
- `GET /sales/{id}`: obtiene una venta y sus conceptos por ID; devuelve 404 si no existe.
- `GET /sales`: obtiene todas las ventas con sus conceptos.
- `GET /sales/total-greater-than?total={total}`: busca ventas cuyo total sea estrictamente mayor que el valor indicado. Usa `IRepositorySearch<Sale, Sale>` mediante `GetSalesUseCase.ExecuteAsync`.
- `GET /sales/date-range?startDate={startDate}&endDate={endDate}`: obtiene ventas cuya fecha está entre los límites inclusivos. Envía fechas parseables por .NET, por ejemplo `2026-01-01T00:00:00Z`; responde 400 si `startDate` es posterior a `endDate`.
- `POST /beers`: crea una cerveza a partir de `CreateBeerRequest`, con mapeo y validación del nombre realizados directamente en la API.
- `POST /beers/mapper/`: crea una cerveza mediante `CreateBeerRequest`, `BeerMapper` y `AddBeerUseCase`; valida nombre y graduación, comprueba que no exista otra con el mismo nombre y estilo, y devuelve `BeerResponse` con el ID generado.

Las rutas duplicadas son experimentos didácticos para comparar mapeo directo, presenters y casos de uso. Los flujos no son equivalentes: por ejemplo, la comprobación de duplicados está en `AddBeerUseCase`, por lo que actualmente solo se aplica a `/beers/mapper/`. Las respuestas también varían entre entidades, DTOs y view models.

En desarrollo, OpenAPI y Scalar están habilitados. La documentación interactiva de Scalar se encuentra en `/scalar/v1`.

## Requisitos

- .NET SDK 10.
- PostgreSQL accesible en `localhost:5432` (base de datos `CleanArchitectureBeers`, usuario `postgres`).
- La contraseña se configura localmente mediante `ConnectionStrings__DefaultConnection`; no se guarda en los archivos versionados. En PowerShell, antes de ejecutar la API, la consola o EF:

```powershell
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=5432;Database=CleanArchitectureBeers;Username=postgres;Password=<tu-contraseña>"
```

La conexión predeterminada sin contraseña está en los `appsettings.json` de ambos hosts. La variable de entorno la sustituye al ejecutar la aplicación.

## Migraciones Code First

Las migraciones se mantienen en `InterfaceAdapters-Data/Migrations`. Tras modificar el modelo, crea y aplica una migración desde la raíz, después de configurar la variable de entorno de conexión:

```powershell
dotnet ef migrations add <NombreMigracion> --project InterfaceAdapters-Data\InterfaceAdapters-Data.csproj --startup-project Frameworks-API\Frameworks-API.csproj --output-dir Migrations
dotnet ef database update --project InterfaceAdapters-Data\InterfaceAdapters-Data.csproj --startup-project Frameworks-API\Frameworks-API.csproj
```

## Compilar y ejecutar

Desde la carpeta raíz del repositorio:

```powershell
dotnet restore CleanArchitecture.slnx
dotnet build CleanArchitecture.slnx
dotnet run --project Frameworks-API\Frameworks-API.csproj --launch-profile http
```

El perfil HTTP inicia la API en `http://localhost:5044`. Para usar HTTPS, ejecuta el perfil `https`:

```powershell
dotnet run --project Frameworks-API\Frameworks-API.csproj --launch-profile https
```

Este perfil también expone HTTP en el puerto 5044 y HTTPS en `https://localhost:7111`. Los perfiles no abren el navegador automáticamente; se puede visitar `http://localhost:5044/scalar/v1` para abrir Scalar en el perfil HTTP.

También se puede abrir `CleanArchitecture.slnx` en Visual Studio, establecer `Frameworks-API` como proyecto de inicio y ejecutar con el perfil `http` o `https`.

### Ejecutar el host de consola

`FrameworksDrivers-Console` es otro host ejecutable independiente. Lee su cadena `DefaultConnection` desde `FrameworksDrivers-Console/appsettings.json`, consulta las cervezas usando el caso de uso y el presenter registrados, e imprime los resultados. Para ejecutarlo desde la raíz:

```powershell
dotnet run --project FrameworksDrivers-Console\FrameworksDrivers-Console.csproj
```

Asegúrate de configurar la variable `ConnectionStrings__DefaultConnection` con la contraseña válida antes de iniciar la API o el host de consola. En la API, `BaseUrlPosts` configura la URL base del servicio externo usado por `GET /posts`.
