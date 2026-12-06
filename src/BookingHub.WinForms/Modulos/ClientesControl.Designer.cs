using BookingHub.WinForms.Infraestructura;

namespace BookingHub.WinForms.Modulos;

partial class ClientesControl
{
    private DataGridView _grilla = null!;
    private DataGridView _historial = null!;
    private TextBox _buscar = null!;
    private CheckBox _inactivos = null!;
    private TextBox _nombre = null!;
    private TextBox _telefono = null!;
    private TextBox _email = null!;
    private TextBox _notas = null!;
    private CheckBox _activo = null!;
    private Label _modo = null!;
    private Label _resumen = null!;
    private Button _nuevo = null!;
    private Button _guardar = null!;

    private void InitializeComponent()
    {
        _grilla = Ui.Grilla();
        _grilla.Name = "_grilla";
        _historial = Ui.Grilla();
        _historial.Name = "_historial";
        _buscar = new TextBox
        {
            Name = "_buscar",
            Width = 260,
            PlaceholderText = "Buscar por nombre, teléfono o número"
        };
        _inactivos = new CheckBox { Name = "_inactivos", Text = "Mostrar inactivos", AutoSize = true };
        _nombre = new TextBox { Name = "_nombre", MaxLength = 200 };
        _telefono = new TextBox { Name = "_telefono", MaxLength = 20 };
        _email = new TextBox { Name = "_email", MaxLength = 255 };
        _notas = new TextBox { Name = "_notas", Multiline = true, Height = 54, MaxLength = 500 };
        _activo = new CheckBox { Name = "_activo", Text = "Activo", AutoSize = true, Checked = true };
        _modo = new Label { Name = "_modo", AutoSize = true, Font = Ui.Destacado, Padding = new Padding(0, 0, 0, 6) };
        _resumen = new Label
        {
            Name = "_resumen",
            AutoSize = true,
            ForeColor = Ui.TextoSuave,
            MaximumSize = new Size(440, 0),
            Padding = new Padding(0, 0, 0, 6),
            Dock = DockStyle.Top
        };
        _nuevo = Ui.Boton("Nuevo");
        _nuevo.Name = "_nuevo";
        _guardar = Ui.Boton("Guardar", primario: true);
        _guardar.Name = "_guardar";

        var formulario = Ui.Formulario(
            ("Nombre", _nombre),
            ("Teléfono", _telefono),
            ("Correo", _email),
            ("Notas", _notas),
            ("", _activo));
        var columnaFormulario = Ui.Columna(_modo, formulario, Ui.Barra(_nuevo, _guardar));
        var tarjetaFormulario = Ui.EnPanel(columnaFormulario, llenar: false);
        tarjetaFormulario.Dock = DockStyle.Top;
        tarjetaFormulario.AutoScroll = false;
        tarjetaFormulario.Layout += (_, _) =>
        {
            var alto = columnaFormulario.Height + tarjetaFormulario.Padding.Vertical;
            if (tarjetaFormulario.Height != alto)
                tarjetaFormulario.Height = alto;
        };

        var tituloHistorial = new Label
        {
            Name = "tituloHistorial",
            Text = "Historial de citas",
            Font = Ui.Destacado,
            AutoSize = true,
            Dock = DockStyle.Top,
            Padding = new Padding(0, 14, 0, 4)
        };
        var tarjetaHistorial = Ui.EnPanel(_historial);
        var panelDerecho = new Panel { Name = "panelDerecho", Dock = DockStyle.Right, Width = 470, Padding = new Padding(16, 0, 0, 0) };
        panelDerecho.Controls.Add(tarjetaHistorial);
        panelDerecho.Controls.Add(_resumen);
        panelDerecho.Controls.Add(tituloHistorial);
        panelDerecho.Controls.Add(tarjetaFormulario);

        Controls.Add(Ui.EnPanel(_grilla));
        Controls.Add(panelDerecho);
        Controls.Add(Ui.Barra(_buscar, _inactivos));
        Controls.Add(Ui.TituloModulo("Clientes"));
    }
}
