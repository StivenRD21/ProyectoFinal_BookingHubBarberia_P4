using BookingHub.WinForms.Infraestructura;

namespace BookingHub.WinForms.Modulos;

partial class CajaControl
{
    private DateTimePicker _fecha = null!;
    private DataGridView _pagos = null!;
    private DataGridView _porMetodo = null!;
    private Label _totales = null!;
    private Button _cargar = null!;
    private Button _imprimir = null!;
    private Button _anular = null!;
    private Button _exportar = null!;

    private void InitializeComponent()
    {
        _fecha = new DateTimePicker { Name = "_fecha", Format = DateTimePickerFormat.Short, Width = 130 };
        _pagos = Ui.Grilla();
        _pagos.Name = "_pagos";
        _porMetodo = Ui.Grilla();
        _porMetodo.Name = "_porMetodo";
        _totales = new Label
        {
            Name = "_totales",
            AutoSize = true,
            Font = Ui.Destacado,
            Dock = DockStyle.Bottom,
            Padding = new Padding(0, 10, 0, 0)
        };
        _cargar = Ui.Boton("Cargar");
        _cargar.Name = "_cargar";
        _imprimir = Ui.Boton("Imprimir cierre de caja", primario: true);
        _imprimir.Name = "_imprimir";
        _anular = Ui.Boton("Anular cobro");
        _anular.Name = "_anular";
        _exportar = Ui.Boton("Exportar a Excel");
        _exportar.Name = "_exportar";

        var division = new TableLayoutPanel { Name = "division", Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        division.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65f));
        division.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35f));
        division.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        var tarjetaPagos = Ui.EnPanel(_pagos);
        tarjetaPagos.Margin = new Padding(0, 0, 8, 0);
        var tarjetaMetodos = Ui.EnPanel(_porMetodo);
        tarjetaMetodos.Margin = new Padding(8, 0, 0, 0);
        division.Controls.Add(tarjetaPagos, 0, 0);
        division.Controls.Add(tarjetaMetodos, 1, 0);

        Controls.Add(division);
        Controls.Add(_totales);
        Controls.Add(Ui.Barra(Ui.Etiqueta("Fecha"), _fecha, _cargar, _imprimir, _anular, _exportar));
        Controls.Add(Ui.TituloModulo("Caja y cierre del día"));
    }
}
