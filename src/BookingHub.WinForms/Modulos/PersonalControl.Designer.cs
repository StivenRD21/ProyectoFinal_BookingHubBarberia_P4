using BookingHub.WinForms.Infraestructura;

namespace BookingHub.WinForms.Modulos;

partial class PersonalControl
{
    private DataGridView _grilla = null!;
    private TextBox _nombre = null!;
    private TextBox _email = null!;
    private TextBox _telefono = null!;
    private ComboBox _rol = null!;
    private TextBox _password = null!;
    private CheckBox _activo = null!;
    private TextBox _apodo = null!;
    private TextBox _cedula = null!;
    private NumericUpDown _comision = null!;
    private Button _color = null!;
    private GroupBox _grupoBarbero = null!;
    private Label _modo = null!;
    private Button _nuevo = null!;
    private Button _guardar = null!;

    private void InitializeComponent()
    {
        _grilla = Ui.Grilla();
        _grilla.Name = "_grilla";
        _nombre = new TextBox { Name = "_nombre" };
        _email = new TextBox { Name = "_email" };
        _telefono = new TextBox { Name = "_telefono" };
        _rol = Ui.Lista();
        _rol.Name = "_rol";
        _password = new TextBox
        {
            Name = "_password",
            UseSystemPasswordChar = true,
            PlaceholderText = "Vacío = no cambiar"
        };
        _activo = new CheckBox { Name = "_activo", Text = "Activo", AutoSize = true, Checked = true };
        _apodo = new TextBox { Name = "_apodo" };
        _cedula = new TextBox { Name = "_cedula" };
        _comision = Ui.Numero(100, 0);
        _comision.Name = "_comision";
        _color = Ui.Boton("Elegir color");
        _color.Name = "_color";
        _grupoBarbero = new GroupBox
        {
            Name = "_grupoBarbero",
            Text = "Datos de barbero",
            AutoSize = true,
            Padding = new Padding(10)
        };
        _grupoBarbero.Controls.Add(Ui.Formulario(
            ("Apodo", _apodo), ("Cédula", _cedula), ("Comisión (%)", _comision), ("Color", _color)));
        _modo = new Label
        {
            Name = "_modo",
            AutoSize = true,
            Font = Ui.Destacado,
            Padding = new Padding(0, 0, 0, 6)
        };
        _nuevo = Ui.Boton("Nuevo");
        _nuevo.Name = "_nuevo";
        _guardar = Ui.Boton("Guardar", primario: true);
        _guardar.Name = "_guardar";

        var formulario = Ui.Formulario(
            ("Nombre", _nombre),
            ("Correo", _email),
            ("Teléfono", _telefono),
            ("Rol", _rol),
            ("Contraseña", _password),
            ("", _activo));
        var panelFormulario = new Panel { Name = "panelFormulario", Dock = DockStyle.Right, Width = 400, Padding = new Padding(16, 0, 0, 0) };
        panelFormulario.Controls.Add(Ui.EnPanel(
            Ui.Columna(_modo, formulario, _grupoBarbero, Ui.Barra(_nuevo, _guardar)), llenar: false));
        Controls.Add(Ui.EnPanel(_grilla));
        Controls.Add(panelFormulario);
        Controls.Add(Ui.TituloModulo("Personal y usuarios del sistema"));
    }
}
