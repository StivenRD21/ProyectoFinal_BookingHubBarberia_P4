using Aplicada1.Core;
using BookingHub.Application.DTOs;
using BookingHub.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BookingHub.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CitaService>();
        services.AddScoped<IServiceResult<CitaDto, int>>(provider => provider.GetRequiredService<CitaService>());
        services.AddScoped<BarberoService>();
        services.AddScoped<IServiceResult<BarberoDto, int>>(provider => provider.GetRequiredService<BarberoService>());
        services.AddScoped<ClienteService>();
        services.AddScoped<IServiceResult<ClienteDto, int>>(provider => provider.GetRequiredService<ClienteService>());
        services.AddScoped<CatalogoItemService>();
        services.AddScoped<IServiceResult<CatalogoItemDto, int>>(provider => provider.GetRequiredService<CatalogoItemService>());
        services.AddScoped<PagoService>();
        services.AddScoped<IServiceResult<PagoDto, int>>(provider => provider.GetRequiredService<PagoService>());
        services.AddScoped<CatalogosService>();
        services.AddScoped<ReporteService>();
        services.AddScoped<UsuarioService>();
        services.AddScoped<IServiceResult<UsuarioDto, int>>(provider => provider.GetRequiredService<UsuarioService>());
        services.AddScoped<DisponibilidadService>();
        services.AddScoped<ReservaService>();
        services.AddScoped<AgendaBarberoService>();
        services.AddScoped<IServiceResult<IndisponibilidadDto, int>>(provider => provider.GetRequiredService<AgendaBarberoService>());

        return services;
    }
}