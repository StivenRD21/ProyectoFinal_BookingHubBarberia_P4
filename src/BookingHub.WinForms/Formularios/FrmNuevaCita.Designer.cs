using BookingHub.WinForms.Infraestructura;

namespace BookingHub.WinForms.Formularios;

partial class FrmNuevaCita
{
    private ComboBox _cliente = null!;
    private CheckBox _clienteNuevo = null!;
    private TextBox _nombre = null!;
    private TextBox _telefono = null!;
    private CheckedListBox _servicio = null!;
    private ComboBox _barbero = null!;
    private ComboBox _estado = null!;
    private DateTimePicker _fecha = null!;
    private ComboBox _horaLibre = null!;
    private Label _infoHoras = null!;
    private CheckBox _otraHora = null!;
    private DateTimePicker _horaManual = null!;
    private TextBox _notas = null!;
    private Label _resumen = null!;
    private Button _guardar = null!;
    private Button _cancelar = null!;

    private void InitializeComponent()
    {
        _cliente = Ui.Lista();
        _cliente.Name = "_cliente";
        _cliente.Width = 300;
        _clienteNuevo = new CheckBox { Name = "_clienteNuevo", Text = "Es un cliente nuevo", AutoSize = true };
        _nombre = new TextBox { Name = "_nombre", Enabled = false };
        _telefono = new TextBox { Name = "_telefono", Enabled = false };
        _servicio = new CheckedListBox
        {
            Name = "_servicio",
            CheckOnClick = true,
            IntegralHeight = false,
            Height = 110,
            MinimumSize = new Size(0, 110),
            BorderStyle = BorderStyle.FixedSingle
        };
        _barbero = Ui.Lista();
        _barbero.Name = "_barbero";
        _estado = Ui.Lista();
        _estado.Name = "_estado";
        _fecha = new DateTimePicker { Name = "_fecha", Format = DateTimePickerFormat.Short };
        _horaLibre = Ui.Lista();
        _horaLibre.Name = "_horaLibre";
        _infoHoras = new Label { Name = "_infoHoras", AutoSize = true, ForeColor = Ui.TextoSuave };
        _otraHora = new CheckBox
        {
            Name = "_otraHora",
            Text = "Usar otra hora (cliente sin cita previa)",
            AutoSize = true
        };
        _horaManual = new DateTimePicker
        {
            Name = "_horaManual",
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "HH:mm",
            ShowUpDown = true,
            Enabled = false
        };
        _notas = new TextBox { Name = "_notas" };
        _resumen = new Label { Name = "_resumen", AutoSize = true, ForeColor = Ui.TextoSuave };
        _guardar = Ui.Boton("Guardar cita", primario: true);
        _guardar.Name = "_guardar";
        _cancelar = Ui.Boton("Cancelar");
        _cancelar.Name = "_cancelar";
        _cancelar.DialogResult = DialogResult.Cancel;

        var formulario = Ui.Formulario(
            ("Cliente", _cliente),
            ("", _clienteNuevo),
            ("Nombre", _nombre),
            ("Teléfono", _telefono),
            ("Servicios", _servicio),
            ("Barbero", _barbero),
            ("Fecha", _fecha),
            ("Hora libre", _horaLibre),
            ("", _infoHoras),
            ("", _otraHora),
            ("Otra hora", _horaManual),
            ("Estado", _estado),
            ("Notas", _notas),
            ("", _resumen));
        var botones = Ui.Barra(_guardar, _cancelar);
        botones.Dock = DockStyle.Bottom;
        var contenedor = new Panel { Name = "contenedor", Dock = DockStyle.Fill, Padding = new Padding(20), AutoScroll = true };
        contenedor.Controls.Add(formulario);
        contenedor.Controls.Add(botones);

        SuspendLayout();
        Text = "Nueva cita";
        Font = Ui.Fuente;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(560, 700);
        BackColor = Ui.Superficie;
        Icon = Ui.Icono();
        AcceptButton = _guardar;
        CancelButton = _cancelar;
        Controls.Add(contenedor);
        ResumeLayout(false);
    }
}
