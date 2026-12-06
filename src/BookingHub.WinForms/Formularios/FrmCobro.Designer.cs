using BookingHub.WinForms.Infraestructura;

namespace BookingHub.WinForms.Formularios;

partial class FrmCobro
{
    private DataGridView _grilla = null!;
    private ComboBox _item = null!;
    private NumericUpDown _cantidad = null!;
    private NumericUpDown _descuento = null!;
    private ComboBox _metodo = null!;
    private NumericUpDown _propina = null!;
    private TextBox _referencia = null!;
    private Label _total = null!;
    private Label _itbis = null!;
    private Button _cobrar = null!;
    private Button _agregar = null!;
    private Button _quitar = null!;
    private Button _cancelar = null!;
    private Label _encabezado = null!;

    private void InitializeComponent()
    {
        _grilla = Ui.Grilla();
        _grilla.Name = "_grilla";
        _item = Ui.Lista();
        _item.Name = "_item";
        _item.Width = 260;
        _cantidad = Ui.Numero(99, 0, 1);
        _cantidad.Name = "_cantidad";
        _cantidad.Width = 60;
        _cantidad.Value = 1;
        _descuento = Ui.Numero(100000);
        _descuento.Name = "_descuento";
        _descuento.Width = 90;
        _metodo = Ui.Lista();
        _metodo.Name = "_metodo";
        _metodo.Width = 160;
        _propina = Ui.Numero(100000);
        _propina.Name = "_propina";
        _propina.Width = 90;
        _referencia = new TextBox { Name = "_referencia", Width = 200 };
        _total = new Label { Name = "_total", AutoSize = true, Font = Ui.Titulo };
        _itbis = new Label { Name = "_itbis", AutoSize = true, ForeColor = Ui.TextoSuave };
        _cobrar = Ui.Boton("Cobrar y emitir recibo", primario: true);
        _cobrar.Name = "_cobrar";
        _agregar = Ui.Boton("Agregar");
        _agregar.Name = "_agregar";
        _quitar = Ui.Boton("Quitar seleccionado");
        _quitar.Name = "_quitar";
        _cancelar = Ui.Boton("Cancelar");
        _cancelar.Name = "_cancelar";
        _cancelar.DialogResult = DialogResult.Cancel;
        _encabezado = new Label
        {
            Name = "_encabezado",
            Font = Ui.Destacado,
            AutoSize = true,
            Dock = DockStyle.Top,
            Padding = new Padding(0, 0, 0, 10)
        };

        var barraItems = Ui.Barra(
            Ui.Etiqueta("Servicio o producto"), _item, Ui.Etiqueta("Cant."), _cantidad,
            Ui.Etiqueta("Descuento"), _descuento, _agregar, _quitar);
        var barraPago = Ui.Barra(
            Ui.Etiqueta("Método de pago"), _metodo, Ui.Etiqueta("Propina"), _propina,
            Ui.Etiqueta("Referencia"), _referencia);
        barraPago.Dock = DockStyle.Bottom;
        var barraTotal = Ui.Barra(_total, _itbis, _cobrar, _cancelar);
        barraTotal.Dock = DockStyle.Bottom;
        var contenedor = new Panel { Name = "contenedor", Dock = DockStyle.Fill, Padding = new Padding(20) };
        contenedor.Controls.Add(_grilla);
        contenedor.Controls.Add(barraItems);
        contenedor.Controls.Add(_encabezado);
        contenedor.Controls.Add(barraPago);
        contenedor.Controls.Add(barraTotal);

        SuspendLayout();
        Text = "Cobrar cita";
        Font = Ui.Fuente;
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(820, 640);
        MinimumSize = new Size(700, 560);
        BackColor = Ui.Superficie;
        Icon = Ui.Icono();
        CancelButton = _cancelar;
        Controls.Add(contenedor);
        ResumeLayout(false);
    }
}
