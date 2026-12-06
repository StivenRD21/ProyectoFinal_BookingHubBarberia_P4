using BookingHub.WinForms.Infraestructura;
using BookingHub.WinForms.Models;

namespace BookingHub.WinForms.Modulos;

public partial class ReportesControl : UserControl
{
    private Apis _apis = null!;

    private sealed record FilaBarbero(string Barbero, int Citas, decimal Ingresos, decimal Comision, decimal Propinas, decimal APagar);

    private ReporteIngresosDto? _reporte;

    private sealed record FilaServicio(string Item, string Tipo, int Cantidad, decimal Ingresos);

    private sealed record FilaMetodo(string Metodo, int Cobros, decimal Total);

    public ReportesControl()
    {
        InitializeComponent();
    }

    public ReportesControl(Apis apis) : this()
    {
        _apis = apis;
        var hoy = DateTime.Today;
        _desde.Value = new DateTime(hoy.Year, hoy.Month, 1, 0, 0, 0, DateTimeKind.Local);
        _hasta.Value = hoy;

        Load += async (_, _) => await Generar();
        VisibleChanged += async (_, _) =>
        {
            if (Visible && IsHandleCreated)
                await Generar();
        };
    }

    private async void _generar_Click(object? sender, EventArgs e) => await Generar();

    private async void _hoyBoton_Click(object? sender, EventArgs e)
    {
        _desde.Value = _hasta.Value = DateTime.Today;
        await Generar();
    }

    private async void _mes_Click(object? sender, EventArgs e)
    {
        _desde.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1, 0, 0, 0, DateTimeKind.Local);
        _hasta.Value = DateTime.Today;
        await Generar();
    }

    private void _exportar_Click(object? sender, EventArgs e) => ExportarExcel();

    private static Label Tarjeta() => new()
    {
        AutoSize = false,
        Size = new Size(176, 72),
        BackColor = Ui.Superficie,
        ForeColor = Ui.Tinta,
        Padding = new Padding(14, 12, 14, 12),
        Margin = new Padding(0, 0, 12, 0),
        Font = Ui.Destacado
    };

    private static Label Subtitulo(string texto) => new()
    {
        Text = texto,
        AutoSize = true,
        Font = Ui.Destacado,
        Padding = new Padding(0, 0, 0, 6)
    };

    private async Task Generar()
    {
        if (_hasta.Value.Date < _desde.Value.Date)
        {
            Mensajes.Informacion(this, "La fecha final no puede ser anterior a la inicial.");
            return;
        }

        try
        {
            UseWaitCursor = true;
            var reporte = await _apis.Reportes.GetIngresos(Mensajes.Fecha(_desde.Value), Mensajes.Fecha(_hasta.Value));
            Mostrar(reporte);
        }
        catch (Exception ex)
        {
            Mensajes.Error(this, ex);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void Mostrar(ReporteIngresosDto reporte)
    {
        _reporte = reporte;
        _ingresos.Text = $"Ingresos\n{Mensajes.Precio(reporte.TotalIngresos)}";
        _itbis.Text = $"ITBIS (18 %)\n{Mensajes.Precio(reporte.TotalItbis)}";
        _propinas.Text = $"Propinas\n{Mensajes.Precio(reporte.TotalPropinas)}";
        _cobros.Text = $"Cobros\n{reporte.CantidadPagos}";
        _completadas.Text = $"Completadas\n{reporte.CitasCompletadas}";
        // Completadas que recepción aún no cobró: todavía no son ingresos.
        _porCobrar.Text = $"Por cobrar ({reporte.CitasPorCobrar})\n{Mensajes.Precio(reporte.PorCobrar)}";
        _porCobrar.ForeColor = reporte.CitasPorCobrar > 0 ? SystemColors.HotTrack : Ui.Tinta;

        Ui.Mostrar(_porBarbero, reporte.PorBarbero.Select(b => new FilaBarbero(
                $"{b.Nombre} ({b.ComisionPorcentaje:0.##} %)", b.Citas, b.Ingresos, b.Comision, b.Propinas, b.APagar)),
            nameof(FilaBarbero.Ingresos), nameof(FilaBarbero.Comision), nameof(FilaBarbero.Propinas), nameof(FilaBarbero.APagar));
        _porBarbero.Columns[nameof(FilaBarbero.Comision)]!.HeaderText = "Comisión";
        _porBarbero.Columns[nameof(FilaBarbero.APagar)]!.HeaderText = "A pagar";
        _porBarbero.Columns[nameof(FilaBarbero.Citas)]!.FillWeight = 50;
        _porBarbero.Columns[nameof(FilaBarbero.Barbero)]!.FillWeight = 160;
        Ui.Mostrar(_porServicio, reporte.PorServicio.Select(s => new FilaServicio(s.Nombre, s.EsServicio ? "Servicio" : "Producto", s.Cantidad, s.Ingresos)), nameof(FilaServicio.Ingresos));
        Ui.Mostrar(_porMetodo, reporte.PorMetodo.Select(m => new FilaMetodo(m.MetodoPago, m.Cantidad, m.Total)), nameof(FilaMetodo.Total));
    }

    private void ExportarExcel()
    {
        if (_reporte is not { } r)
        {
            Mensajes.Informacion(this, "Genera el reporte primero.");
            return;
        }

        Exportar.Excel(this, $"Reporte de ingresos {r.Desde:yyyy-MM-dd} a {r.Hasta:yyyy-MM-dd}.xlsx",
            new Exportar.Seccion("Resumen", $"Reporte de ingresos del {r.Desde:dd/MM/yyyy} al {r.Hasta:dd/MM/yyyy}", ["Concepto", "Valor"],
            [
                ["Ingresos (ITBIS incluido)", r.TotalIngresos],
                ["ITBIS (18 %)", r.TotalItbis],
                ["Ingresos sin ITBIS", r.TotalIngresos - r.TotalItbis],
                ["Propinas", r.TotalPropinas],
                ["Cobros", r.CantidadPagos],
                ["Citas completadas", r.CitasCompletadas],
                ["Por cobrar", r.PorCobrar],
                ["Citas por cobrar", r.CitasPorCobrar]
            ]),
            new Exportar.Seccion("Por barbero", "Por barbero: comisión sobre lo cobrado sin ITBIS + propinas = a pagar", ["Barbero", "Citas", "Ingresos", "Comisión %", "Comisión", "Propinas", "A pagar"],
                r.PorBarbero.Select(b => new object?[] { b.Nombre, b.Citas, b.Ingresos, b.ComisionPorcentaje, b.Comision, b.Propinas, b.APagar })),
            new Exportar.Seccion("Servicios", "Servicios y productos más vendidos", ["Ítem", "Tipo", "Cantidad", "Ingresos"],
                r.PorServicio.Select(s => new object?[] { s.Nombre, s.EsServicio ? "Servicio" : "Producto", s.Cantidad, s.Ingresos })),
            new Exportar.Seccion("Métodos de pago", "Por método de pago", ["Método", "Cobros", "Total"],
                r.PorMetodo.Select(m => new object?[] { m.MetodoPago, m.Cantidad, m.Total })));
    }
}
