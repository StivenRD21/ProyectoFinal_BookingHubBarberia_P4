using BookingHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace BookingHub.Application.Persistence;

public interface IBookingHubContext : IAsyncDisposable
{
    DbSet<Barbero> Barberos { get; }
    DbSet<CatalogoItem> CatalogoItems { get; }
    DbSet<Cita> Citas { get; }
    DbSet<CitaDetalle> CitaDetalles { get; }
    DbSet<Cliente> Clientes { get; }
    DbSet<EstadosCitum> EstadosCita { get; }
    DbSet<HorariosBarbero> HorariosBarberos { get; }
    DbSet<IndisponibilidadBarbero> IndisponibilidadBarberos { get; }
    DbSet<MetodosPago> MetodosPagos { get; }
    DbSet<Pago> Pagos { get; }
    DbSet<Role> Roles { get; }
    DbSet<TiposIndisponibilidad> TiposIndisponibilidads { get; }
    DbSet<Usuario> Usuarios { get; }
    DatabaseFacade Database { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
