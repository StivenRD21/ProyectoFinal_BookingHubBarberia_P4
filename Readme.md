# BookingHub / CerquilloApp

[![SonarCloud Quality Gate](https://sonarcloud.io/api/project_badges/measure?project=Wilmert12_ProyectoFinal_BookingHubBarberia_P4&metric=alert_status)](https://sonarcloud.io/project/overview?id=Wilmert12_ProyectoFinal_BookingHubBarberia_P4)

Último análisis público de SonarCloud: **4 de diciembre de 2026 (22:32 UTC)**. El análisis reportó Quality Gate aprobado, calificaciones A en Seguridad, Fiabilidad y Mantenibilidad, cero vulnerabilidades abiertas y 1,5 % de código duplicado.

Solución para la administración de una barbería: API ASP.NET Core, clientes Blazor WebAssembly y WinForms, aplicación Android y pruebas unitarias.

## Arquitectura de proyectos

- `BookingHub.Domain` contiene las entidades de negocio y no depende de otros proyectos.
- `BookingHub.Application` contiene los casos de uso, DTOs y el contrato de persistencia `IBookingHubContextFactory`; depende de Domain, no de Infrastructure.
- `BookingHub.Infrastructure` implementa ese contrato con EF Core y SQL Server; depende de Application y Domain.
- `BookingHub.API` compone Application e Infrastructure. Blazor, WinForms y Android consumen la API.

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

Las pruebas de Application ejercitan reglas de negocio y persistencia relacional con SQLite en memoria. Las pruebas de integración de la API atraviesan HTTP y cubren el flujo de reservar, consultar y cancelar; tampoco requieren un SQL Server local:

```powershell
dotnet test .\tests\BookingHub.Application.UnitTests\BookingHub.Application.UnitTests.csproj --configuration Release
dotnet test .\tests\BookingHub.API.IntegrationTests\BookingHub.API.IntegrationTests.csproj --configuration Release
```

Para compilar las variantes Android en Windows:

```powershell
cd .\src\BookingHub.Android
.\gradlew.bat --no-daemon :app:assembleDebug :app:assembleRelease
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

Los workflows `Build solution` y `Android build` validan .NET y las variantes Android, respectivamente, en cada push o pull request a `main`. `Build solution` restaura, compila y ejecuta las pruebas; el análisis con SonarScanner de .NET se inicia solo cuando está configurado el secreto `SONAR_TOKEN`. En los pull requests desde forks, las pruebas también se ejecutan, pero GitHub restringe la publicación de anotaciones que requiere permisos de escritura. El análisis vigente de SonarCloud está enlazado en el badge superior.
