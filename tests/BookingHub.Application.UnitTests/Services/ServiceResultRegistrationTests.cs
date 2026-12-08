using Aplicada1.Core;
using BookingHub.Application;
using BookingHub.Application.DTOs;
using BookingHub.Application.Services;
using BookingHub.Application.UnitTests.Infraestructura;
using Microsoft.Extensions.DependencyInjection;

namespace BookingHub.Application.UnitTests.Services;

public sealed class ServiceResultRegistrationTests
{
    [Fact]
    public void AddApplication_ResolvesCrudServicesThroughIServiceResult()
    {
        using var database = new BaseDeDatosDePrueba();
        var services = new ServiceCollection();
        services.AddSingleton(database.Factory);
        services.AddApplication();

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var serviceProvider = scope.ServiceProvider;

        AssertSameService<BarberoService, BarberoDto>(serviceProvider);
        AssertSameService<ClienteService, ClienteDto>(serviceProvider);
        AssertSameService<CatalogoItemService, CatalogoItemDto>(serviceProvider);
        AssertSameService<CitaService, CitaDto>(serviceProvider);
        AssertSameService<PagoService, PagoDto>(serviceProvider);
        AssertSameService<UsuarioService, UsuarioDto>(serviceProvider);
        AssertSameService<AgendaBarberoService, IndisponibilidadDto>(serviceProvider);
    }

    private static void AssertSameService<TService, TDto>(IServiceProvider provider)
        where TDto : class
        where TService : class, IServiceResult<TDto, int>
    {
        Assert.Same(
            provider.GetRequiredService<TService>(),
            provider.GetRequiredService<IServiceResult<TDto, int>>());
    }
}