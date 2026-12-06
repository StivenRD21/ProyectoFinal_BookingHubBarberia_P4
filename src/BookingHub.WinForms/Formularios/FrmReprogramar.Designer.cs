using BookingHub.WinForms.Infraestructura;

namespace BookingHub.WinForms.Formularios;

partial class FrmReprogramar
{
    private ComboBox _barbero = null!;
    private DateTimePicker _fecha = null!;
    private ComboBox _horaLibre = null!;
    private Label _infoHoras = null!;
    private CheckBox _otraHora = null!;
    private DateTimePicker _horaManual = null!;
    private Label _resumen = null!;
    private Button _guardar = null!;
    private Button _cancelar = null!;
    private Label _actual = null!;

    private void InitializeComponent()
    {
        _barbero = Ui.Lista();
        _barbero.Name = "_barbero";
        _fecha = new DateTimePicker { Name = "_fecha", Format = DateTimePickerFormat.Short };
        _horaLibre = Ui.Lista();
        _horaLibre.Name = "_horaLibre";
        _infoHoras = new Label { Name = "_infoHoras", AutoSize = true, ForeColor = Ui.TextoSuave };
        _otraHora = new CheckBox { Name = "_otraHora", Text = "Usar otra hora", AutoSize = true };
        _horaManual = new DateTimePicker
        {
            Name = "_horaManual",
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "HH:mm",
            ShowUpDown = true,
            Enabled = false
        };
        _resumen = new Label { Name = "_resumen", AutoSize = true, ForeColor = Ui.TextoSuave };
        _guardar = Ui.Boton("Reprogramar", primario: true);
        _guardar.Name = "_guardar";
        _cancelar = Ui.Boton("Cancelar");
        _cancelar.Name = "_cancelar";
        _cancelar.DialogResult = DialogResult.Cancel;
        _actual = new Label
        {
            Name = "_actual",
            AutoSize = true,
            Font = Ui.Destacado,
            Dock = DockStyle.Top,
            Padding = new Padding(0, 0, 0, 12)
        };

        var formulario = Ui.Formulario(
            ("Barbero", _barbero),
            ("Fecha", _fecha),
            ("Hora libre", _horaLibre),
            ("", _infoHoras),
            ("", _otraHora),
            ("Otra hora", _horaManual),
            ("", _resumen));
        var botones = Ui.Barra(_guardar, _cancelar);
        botones.Dock = DockStyle.Bottom;
        var contenedor = new Panel { Name = "contenedor", Dock = DockStyle.Fill, Padding = new Padding(20) };
        contenedor.Controls.Add(formulario);
        contenedor.Controls.Add(_actual);
        contenedor.Controls.Add(botones);

        SuspendLayout();
        Text = "Reprogramar cita";
        Font = Ui.Fuente;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(500, 420);
        BackColor = Ui.Superficie;
        Icon = Ui.Icono();
        AcceptButton = _guardar;
        CancelButton = _cancelar;
        Controls.Add(contenedor);
        ResumeLayout(false);
    }
}
