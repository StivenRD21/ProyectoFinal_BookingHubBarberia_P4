using System.Net;
using System.Net.Http.Json;
using BookingHub.Application.DTOs;
using Xunit;

namespace BookingHub.API.IntegrationTests;

public sealed class ReservasApiTests
{
    [Fact]
    public async Task ClientePuedeReservarConsultarYCancelarSuCitaPorHttp()
    {
        using var factory = new ApiApplicationFactory();
        await factory.InicializarBaseDeDatos();

        using var clienteNoVerificado = factory.CreateClient();
        var noAutorizado = await clienteNoVerificado.GetAsync("/api/Citas?clienteId=1");
        Assert.Equal(HttpStatusCode.Unauthorized, noAutorizado.StatusCode);

        using var cliente = factory.CreateClient();
        cliente.DefaultRequestHeaders.Add("X-Cliente-Telefono", "8091234567");

        var inicio = ProximoLunes().ToDateTime(new TimeOnly(10, 0));
        var nuevaCita = new CitaDto
        {
            ClienteId = 1,
            BarberoId = 1,
            FechaInicio = inicio,
            Detalles = [new CitaDetalleDto { CatalogoItemId = 1, Cantidad = 1, PrecioUnitario = 1 }]
        };

        using var respuestaReserva = await cliente.PostAsJsonAsync("/api/Citas", nuevaCita);
        Assert.Equal(HttpStatusCode.Created, respuestaReserva.StatusCode);
        var creada = await respuestaReserva.Content.ReadFromJsonAsync<CitaDto>();
        Assert.NotNull(creada);
        Assert.Equal(400m, creada.Total);
        Assert.Equal("Pendiente", creada.Estado);
        Assert.Equal(inicio.AddMinutes(30), creada.FechaFin);

        var citas = await cliente.GetFromJsonAsync<List<CitaDto>>("/api/Citas?clienteId=1");
        Assert.NotNull(citas);
        var cita = Assert.Single(citas);
        Assert.Equal(creada.CitaId, cita.CitaId);

        using var respuestaCancelacion = await cliente.PostAsync($"/api/Citas/{cita.CitaId}/cancelar", content: null);
        Assert.Equal(HttpStatusCode.NoContent, respuestaCancelacion.StatusCode);

        citas = await cliente.GetFromJsonAsync<List<CitaDto>>("/api/Citas?clienteId=1");
        Assert.NotNull(citas);
        Assert.Equal("Cancelada", Assert.Single(citas).Estado);
    }

    private static DateOnly ProximoLunes()
    {
        var fecha = DateOnly.FromDateTime(DateTime.Today).AddDays(7);
        while (fecha.DayOfWeek != DayOfWeek.Monday)
            fecha = fecha.AddDays(1);
        return fecha;
    }
}
