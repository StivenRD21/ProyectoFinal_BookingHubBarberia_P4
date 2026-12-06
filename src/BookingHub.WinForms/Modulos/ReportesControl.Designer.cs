using BookingHub.WinForms.Infraestructura;

namespace BookingHub.WinForms.Modulos;

partial class ReportesControl
{
    private DateTimePicker _desde = null!;
    private DateTimePicker _hasta = null!;
    private Label _ingresos = null!;
    private Label _propinas = null!;
    private Label _itbis = null!;
    private Label _cobros = null!;
    private Label _completadas = null!;
    private Label _porCobrar = null!;
    private DataGridView _porBarbero = null!;
    private DataGridView _porServicio = null!;
    private DataGridView _porMetodo = null!;
    private Button _generar = null!;
    private Button _mes = null!;
    private Button _hoyBoton = null!;
    private Button _exportar = null!;

    private void InitializeComponent()
    {
        _desde = new DateTimePicker { Name = "_desde", Format = DateTimePickerFormat.Short, Width = 130 };
        _hasta = new DateTimePicker { Name = "_hasta", Format = DateTimePickerFormat.Short, Width = 130 };
        _ingresos = Tarjeta();
        _ingresos.Name = "_ingresos";
        _itbis = Tarjeta();
        _itbis.Name = "_itbis";
        _propinas = Tarjeta();
        _propinas.Name = "_propinas";
        _cobros = Tarjeta();
        _cobros.Name = "_cobros";
        _completadas = Tarjeta();
        _completadas.Name = "_completadas";
        _porCobrar = Tarjeta();
        _porCobrar.Name = "_porCobrar";
        _porBarbero = Ui.Grilla();
        _porBarbero.Name = "_porBarbero";
        _porServicio = Ui.Grilla();
        _porServicio.Name = "_porServicio";
        _porMetodo = Ui.Grilla();
        _porMetodo.Name = "_porMetodo";
        _generar = Ui.Boton("Generar reporte", primario: true);
        _generar.Name = "_generar";
        _mes = Ui.Boton("Este mes");
        _mes.Name = "_mes";
        _hoyBoton = Ui.Boton("Hoy");
        _hoyBoton.Name = "_hoyBoton";
        _exportar = Ui.Boton("Exportar a Excel");
        _exportar.Name = "_exportar";

        var tarjetas = new FlowLayoutPanel { Name = "tarjetas", Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(0, 4, 0, 10) };
        tarjetas.Controls.AddRange(_ingresos, _itbis, _propinas, _cobros, _completadas, _porCobrar);
        var tablas = new TableLayoutPanel { Name = "tablas", Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 4 };
        tablas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62f));
        tablas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38f));
        tablas.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tablas.RowStyles.Add(new RowStyle(SizeType.Percent, 45f));
        tablas.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tablas.RowStyles.Add(new RowStyle(SizeType.Percent, 55f));

        var tituloBarbero = Subtitulo("Por barbero: comisión (sobre lo cobrado sin ITBIS) + propinas = a pagar");
        tablas.Controls.Add(tituloBarbero, 0, 0);
        tablas.SetColumnSpan(tituloBarbero, 2);
        var tarjetaBarbero = Ui.EnPanel(_porBarbero);
        tarjetaBarbero.Margin = new Padding(0, 0, 0, 10);
        tablas.Controls.Add(tarjetaBarbero, 0, 1);
        tablas.SetColumnSpan(tarjetaBarbero, 2);
        tablas.Controls.Add(Subtitulo("Servicios y productos más vendidos"), 0, 2);
        tablas.Controls.Add(Subtitulo("Por método de pago"), 1, 2);
        var tarjetaServicio = Ui.EnPanel(_porServicio);
        tarjetaServicio.Margin = new Padding(0, 0, 12, 0);
        tablas.Controls.Add(tarjetaServicio, 0, 3);
        var tarjetaMetodo = Ui.EnPanel(_porMetodo);
        tarjetaMetodo.Margin = Padding.Empty;
        tablas.Controls.Add(tarjetaMetodo, 1, 3);

        Controls.Add(tablas);
        Controls.Add(tarjetas);
        Controls.Add(Ui.Barra(Ui.Etiqueta("Desde"), _desde, Ui.Etiqueta("Hasta"), _hasta, _generar, _hoyBoton, _mes, _exportar));
        Controls.Add(Ui.TituloModulo("Reporte de ingresos"));
    }
}
