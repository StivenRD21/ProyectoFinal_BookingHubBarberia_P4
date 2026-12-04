# BookingHub / CerquilloApp

[![SonarCloud Quality Gate](https://sonarcloud.io/api/project_badges/measure?project=TesisEnel_UASD_BookingHubBarberia_P4_2026_03&metric=alert_status)](https://sonarcloud.io/project/overview?id=TesisEnel_UASD_BookingHubBarberia_P4_2026_03)

Último análisis público de SonarCloud: **24 de noviembre de 2026 (14:49 UTC)**.

Solución para la administración de una barbería: API ASP.NET Core, clientes Blazor WebAssembly y WinForms, aplicación Android y pruebas unitarias.

## Requisitos

- .NET 10 SDK.
- SQL Server y una base de datos cuya estructura corresponda al modelo de `BookingHubContext`.
- Windows para ejecutar el cliente WinForms.
- Android Studio y Android SDK para compilar o ejecutar la aplicación móvil.

## Configuración de la API

La API toma la cadena de conexión `ConnectionStrings:BookingHubConnection`. Configúrala localmente con User Secrets para no guardar credenciales en el repositorio:

```powershell
dotnet user-secrets set "ConnectionStrings:BookingHubConnection" "<cadena-de-conexion>" --project .\src\BookingHub.API\BookingHub.API.csproj
```

Para una base nueva, crea una base vacía llamada `BookingHubBarberia_BD_API` y ejecuta `src\BookingHub.Infrastructure\Database\Schema.sql` una sola vez sobre ella desde SSMS o `sqlcmd`; el script crea las tablas, relaciones e índices del modelo EF Core e incluye el valor predeterminado y la restricción de rango de la comisión. Configura la cadena de conexión para usar esa misma base y, si necesitas datos de ejemplo, ejecuta después `DatosIniciales.sql` (que selecciona ese nombre de base). La migración incremental `Migraciones\2026-11-21_comision_barberos.sql` es para bases existentes que aún no tienen esa columna; no la ejecutes sobre una base creada con `Schema.sql`.

## Compatibilidad del contrato de servicios

Los seis servicios CRUD implementan `Aplicada1.Core.IServiceResult<TDto, int>`. `AgendaBarberoService`, `CatalogosService`, `DisponibilidadService`, `ReporteService` y `ReservaService` siguen pendientes: exponen flujos especializados que no corresponden a las operaciones CRUD de ese contrato. No se añadieron operaciones CRUD artificiales; hace falta un contrato de resultados compatible o un cambio arquitectónico acordado.

## Restaurar, compilar y probar

Desde la raíz del repositorio:

```powershell
dotnet restore .\BookingHub.slnx
dotnet build .\BookingHub.slnx --configuration Release --no-restore
dotnet test .\BookingHub.slnx --configuration Release --no-build
```

Para ejecutar solo las pruebas unitarias de Application:

```powershell
dotnet test .\tests\BookingHub.Application.UnitTests\BookingHub.Application.UnitTests.csproj --configuration Release
```

## Ejecutar localmente

Inicia primero la API:

```powershell
dotnet run --project .\src\BookingHub.API\BookingHub.API.csproj --launch-profile http
```

La API queda en `http://localhost:5058`; su documentación interactiva está en `http://localhost:5058/scalar`.

En otra terminal, inicia el cliente web:

```powershell
dotnet run --project .\src\BookingHub.Blazor\BookingHub.Blazor.csproj --launch-profile http
```

Blazor queda en `http://localhost:5200`. El cliente de escritorio se inicia en Windows con:

```powershell
dotnet run --project .\src\BookingHub.WinForms\BookingHub.WinForms.csproj
```

La aplicación Android y sus instrucciones de configuración están en `src\BookingHub.Android\README.md`.

## CI y análisis de calidad

El workflow `Build solution` restaura, compila y ejecuta las pruebas en cada push o pull request a `main`. Inicia el análisis de SonarCloud únicamente si el secreto de repositorio `SONAR_TOKEN` está configurado; si falta, el log indica explícitamente que el análisis se omitió. El último run público disponible omitió SonarCloud por no tener ese secreto, aunque el build y las pruebas sí finalizaron correctamente.
