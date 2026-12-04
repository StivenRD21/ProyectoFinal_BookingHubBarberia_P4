using BookingHub.Infrastructure.Data;
using BookingHub.Infrastructure.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BookingHub.API.IntegrationTests;

internal sealed class ApiApplicationFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public ApiApplicationFactory()
    {
        _connection.Open();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) =>
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Clave"] = new string('k', 64)
            }));

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IDbContextFactory<BookingHubContext>>();
            var options = new DbContextOptionsBuilder<BookingHubContext>()
                .UseSqlite(_connection)
                .Options;
            services.AddSingleton<IDbContextFactory<BookingHubContext>>(new SqliteContextFactory(options));
        });
    }

    public async Task InicializarBaseDeDatos()
    {
        await using var scope = Services.CreateAsyncScope();
        var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<BookingHubContext>>();
        await using var context = await factory.CreateDbContextAsync();
        await context.Database.EnsureCreatedAsync();

        var rol = new Role { Descripcion = "Barbero" };
        var usuario = new Usuario
        {
            Nombre = "Barbero de prueba",
            Email = "barbero@example.test",
            PasswordHash = "hash",
            Rol = rol
        };
        context.Barberos.Add(new Barbero
        {
            Usuario = usuario,
            Apodo = "Prueba",
            Cedula = "00100000001",
            ColorHex = "#1E88E5",
            Activo = true
        });
        context.Clientes.Add(new Cliente
        {
            Nombre = "Cliente de prueba",
            Telefono = "8091234567",
            Activo = true
        });
        context.EstadosCita.AddRange(
            new EstadosCitum { Descripcion = "Pendiente" },
            new EstadosCitum { Descripcion = "Cancelada", LiberaHorario = true });
        context.CatalogoItems.Add(new CatalogoItem
        {
            Nombre = "Corte de prueba",
            EsServicio = true,
            Precio = 400,
            DuracionMin = 30,
            Activo = true
        });
        await context.SaveChangesAsync();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
            _connection.Dispose();
    }

    private sealed class SqliteContextFactory(DbContextOptions<BookingHubContext> options)
        : IDbContextFactory<BookingHubContext>
    {
        public BookingHubContext CreateDbContext() => new SqliteBookingHubContext(options);
    }

    private sealed class SqliteBookingHubContext(DbContextOptions<BookingHubContext> options)
        : BookingHubContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var constraint in entity.GetCheckConstraints().ToList())
                    entity.RemoveCheckConstraint(constraint.ModelName);

                foreach (var property in entity.GetProperties())
                    if (property.GetDefaultValueSql() is not null)
                        property.SetDefaultValueSql("CURRENT_TIMESTAMP");
            }
        }
    }
}
