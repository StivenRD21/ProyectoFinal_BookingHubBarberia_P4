# Guía de ejecución y pruebas para el profesor

Esta guía permite compilar y probar BookingHub en Windows usando una base local. Así, la evaluación no depende de credenciales de Azure ni modifica datos de producción. La solución tiene una API compartida y tres clientes: Blazor, WinForms y Android.

## 1. Requisitos

- Windows 10 u 11.
- Git.
- .NET 10 SDK.
- SQL Server Express con LocalDB o una instancia local de SQL Server; SQL Server Management Studio (SSMS) facilita la preparación de la base.
- Android Studio, Android SDK y JDK 21 para compilar y ejecutar Android.
- Un emulador Android creado desde Android Studio (recomendado) o un dispositivo físico.

## 2. Obtener el proyecto y verificar pruebas automatizadas

Clonar el repositorio y abrir PowerShell en su carpeta raíz:

```powershell
git clone https://github.com/Wilmert12/ProyectoFinal_BookingHubBarberia_P4.git
Set-Location .\ProyectoFinal_BookingHubBarberia_P4
```

Restaurar, compilar y ejecutar las pruebas .NET:

```powershell
dotnet restore .\BookingHub.slnx
dotnet build .\BookingHub.slnx --configuration Release --no-restore
dotnet test .\BookingHub.slnx --configuration Release --no-build -m:1
```

El proyecto incluye pruebas unitarias y una prueba de integración HTTP. La compilación de Android se valida aparte en el paso 6.

## 3. Crear una base de datos local

En SSMS, conectarse a `(localdb)\MSSQLLocalDB` y ejecutar:

```sql
IF DB_ID(N'BookingHubBarberia_BD_API') IS NULL
    CREATE DATABASE [BookingHubBarberia_BD_API];
GO
```

Seleccionar `BookingHubBarberia_BD_API` como base activa y ejecutar, en este orden:

1. `src\BookingHub.Infrastructure\Database\Schema.sql`
2. `src\BookingHub.Infrastructure\Database\DatosIniciales.sql`

El primer script crea las tablas; el segundo agrega estados, métodos de pago, servicios, productos, clientes y usuarios de muestra. Ejecutar los scripts una sola vez en una base vacía. No ejecutar el esquema sobre una base que ya tenga tablas.

Configurar la API para usar LocalDB y crear una clave JWT de desarrollo. Estos valores quedan en User Secrets y no se guardan en el repositorio:

```powershell
$connection = "Server=(localdb)\MSSQLLocalDB;Database=BookingHubBarberia_BD_API;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
dotnet user-secrets set "ConnectionStrings:BookingHubConnection" $connection --project .\src\BookingHub.API\BookingHub.API.csproj

$jwt = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
dotnet user-secrets set "Jwt:Clave" $jwt --project .\src\BookingHub.API\BookingHub.API.csproj
```

Si SQL Server usa otra instancia, sustituir `(localdb)\MSSQLLocalDB` por su nombre en `$connection`. El servidor de base de datos debe estar iniciado antes de ejecutar la API.

### Cuentas para las pruebas de personal

El script de datos contiene usuarios de muestra, pero el repositorio no documenta sus contraseñas en texto claro y no se debe adivinar una. Antes de la demostración, el equipo debe entregar al profesor por un canal privado:

- Una cuenta de **Recepción o Admin** válida para WinForms.
- Una cuenta de **Barbero** válida para probar la agenda móvil.

El equipo debe comprobar previamente que ambas credenciales funcionan contra la base local preparada. No incluir contraseñas en este archivo ni en GitHub. Las pruebas de registro y reserva de clientes no requieren una cuenta de personal.

## 4. Iniciar la API

Con la base de datos lista, abrir una terminal PowerShell en la raíz y ejecutar:

```powershell
dotnet run --project .\src\BookingHub.API\BookingHub.API.csproj --launch-profile https
```

Dejar esta terminal abierta. La API escucha en:

- HTTPS: `https://localhost:7109`
- HTTP: `http://localhost:5058`
- Documentación de endpoints: `https://localhost:7109/scalar`

Si el navegador muestra un error de certificado local, ejecutar una vez:

```powershell
dotnet dev-certs https --trust
```

Comprobar que Scalar carga antes de iniciar los clientes. Si la API indica que no puede conectarse a SQL Server, revisar que la instancia esté iniciada, que los scripts se ejecutaron y que el valor de `ConnectionStrings:BookingHubConnection` apunta a la base correcta.

## 5. Probar los clientes de escritorio y web

Mantener la API ejecutándose y abrir terminales PowerShell separadas desde la raíz.

### Blazor

```powershell
dotnet run --project .\src\BookingHub.Blazor\BookingHub.Blazor.csproj --launch-profile http
```

Abrir `http://localhost:5200`. Rutas principales:

- `/catalogo`: catálogo público.
- `/registro`: registro de cliente.
- `/reservar`: reserva de cita.
- `/mis-citas`: consulta de citas con número de cliente y teléfono.
- `/ingresar` y `/mi-agenda`: acceso y agenda del personal.

### WinForms

```powershell
dotnet run --project .\src\BookingHub.WinForms\BookingHub.WinForms.csproj
```

Iniciar sesión con la cuenta válida de Recepción/Admin entregada por el equipo. Revisar **Agenda**, **Caja**, **Clientes**, **Catálogo**, **Personal**, **Horarios** y **Reportes**. El contenido de algunos módulos depende del rol de la cuenta.

## 6. Compilar y ejecutar Android

### Opción recomendada: emulador y API local

1. Abrir Android Studio y seleccionar **File > Open**.
2. Abrir la carpeta `src\BookingHub.Android`.
3. Esperar a que termine la sincronización de Gradle. Si Android Studio solicita un JDK, seleccionar JDK 21.
4. En Android Studio, crear o iniciar un emulador desde **Tools > Device Manager**.
5. En `src\BookingHub.Android\local.properties`, conservar cualquier línea `sdk.dir` existente y agregar:

   ```properties
   bookinghubApiBaseUrl=http://10.0.2.2:5058/
   ```

   `10.0.2.2` es la dirección que el emulador Android usa para llegar al `localhost` de Windows. Esta configuración es para la variante **debug** y no debe subirse a Git.
6. Seleccionar la variante **debug** y presionar **Run** (o `Shift+F10`). La API local debe continuar ejecutándose.

También se puede compilar el APK debug desde PowerShell:

```powershell
Set-Location .\src\BookingHub.Android
.\gradlew.bat --no-daemon :app:assembleDebug
```

El APK queda en `app\build\outputs\apk\debug\app-debug.apk`. Android Studio puede instalarlo en el emulador; también se puede instalar con `adb install -r .\app\build\outputs\apk\debug\app-debug.apk`.

La variante **release** usa por defecto la URL publicada de Azure, no la dirección local del emulador. Para esta demostración local, ejecutar **debug**. El workflow de CI compila Debug y Release, pero no publica ni distribuye APK.

## 7. Guion de prueba funcional recomendado

Usar datos de prueba y una fecha futura. En los pasos siguientes, guardar el teléfono utilizado; la API lo usa para comprobar la identidad del cliente.

### A. Reserva Android y verificación cruzada

1. En Android, abrir **Registro** y crear un cliente nuevo con nombre y teléfono de prueba.
2. En **Inicio**, anotar el **Número de cliente** que muestra la aplicación. No es un usuario ni una contraseña.
3. Abrir **Catálogo** y **Barberos** para comprobar que se cargan los datos iniciales.
4. Abrir **Reservar**, seleccionar un servicio activo, un barbero, una fecha futura y una hora que aparezca disponible. Completar la reserva.
5. Abrir **Mis Citas** en Android y comprobar que aparece la nueva cita. Anotar su ID, fecha, hora y estado.
6. En Blazor, abrir `/mis-citas`, escribir el número de cliente y el mismo teléfono, y pulsar **Buscar**. Debe aparecer la misma cita.
7. En WinForms, entrar con Recepción/Admin y consultar **Agenda** para esa fecha. Debe aparecer la cita compartida.
8. Como prueba opcional, cancelar la cita desde Android antes de que comience y volver a consultar en Blazor y WinForms. Debe reflejarse el estado cancelado y liberarse el horario.

### B. Reserva desde Blazor

1. En `/catalogo`, confirmar que se ven los servicios.
2. En `/registro`, registrar otro cliente de prueba o usar **Ya soy cliente** si corresponde.
3. En `/reservar`, seleccionar servicio, barbero, fecha y hora disponible.
4. En `/mis-citas`, consultar la cita con el ID de cliente y teléfono.
5. Confirmar que también aparece en **Agenda** de WinForms y en **Mis Citas** de Android del mismo perfil, si está usando ese perfil.

### C. Operación de personal

1. Iniciar WinForms con la cuenta de Recepción/Admin proporcionada por el equipo.
2. En **Agenda**, localizar la cita de prueba y revisar sus acciones disponibles.
3. En Android, entrar en **Acceso para barberos** con la cuenta de Barbero proporcionada.
4. Abrir **Mi agenda**, seleccionar la fecha de la cita y comprobar que solo aparece la agenda correspondiente al barbero autenticado.
5. Si se cambia el estado de una cita, volver a consultar la agenda y confirmar que el nuevo estado se muestra.

No ejecutar cobros reales ni probar con citas de otras personas. Para una demostración aislada, se recomienda usar la base local creada en el paso 3.

## 8. Qué hacer si algo no carga

- **API/SQL:** confirmar que Scalar abre y que la terminal de la API no muestra errores de conexión a la base.
- **Blazor o WinForms:** confirmar que la API está escuchando en `https://localhost:7109` y que el certificado HTTPS local está confiado.
- **Android emulador:** usar `http://10.0.2.2:5058/` en `local.properties`, seleccionar **debug**, sincronizar Gradle y volver a ejecutar.
- **Android físico:** `10.0.2.2` no aplica; se necesita la IP LAN del equipo, permitir el puerto en el firewall y configurar la API para escuchar en la interfaz de red.
- **Cita no aparece:** verificar que los clientes usan la misma API/base de datos, que se eligió una hora ofrecida por disponibilidad y que `/mis-citas` recibió el número de cliente y teléfono correctos.
- **Login de personal:** confirmar con el equipo las credenciales de prueba; no inferir contraseñas a partir de los datos de muestra.

## 9. Lista previa a la evaluación

- [ ] SQL Server inicia y la base local tiene esquema y datos iniciales.
- [ ] El equipo comprobó las credenciales de Recepción/Admin y Barbero y se las entregó al profesor en privado.
- [ ] La API abre Scalar sin errores.
- [ ] Blazor abre en `http://localhost:5200`.
- [ ] WinForms inicia y permite el acceso con la cuenta de prueba.
- [ ] Android debug se ejecuta en el emulador y apunta a la API local.
- [ ] Se puede registrar un cliente, reservar una cita y verla desde otro cliente.
- [ ] Se tiene a mano el teléfono de prueba, el número de cliente y las credenciales de personal para la demostración.
