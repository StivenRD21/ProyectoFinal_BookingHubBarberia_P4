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
    private Panel _contenedor = null!;
    private TableLayoutPanel _formulario = null!;
    private FlowLayoutPanel _botones = null!;
    private Label _clienteEtiqueta = null!;
    private Label _clienteNuevoEtiqueta = null!;
    private Label _nombreEtiqueta = null!;
    private Label _telefonoEtiqueta = null!;
    private Label _servicioEtiqueta = null!;
    private Label _barberoEtiqueta = null!;
    private Label _fechaEtiqueta = null!;
    private Label _horaLibreEtiqueta = null!;
    private Label _infoHorasEtiqueta = null!;
    private Label _otraHoraEtiqueta = null!;
    private Label _horaManualEtiqueta = null!;
    private Label _estadoEtiqueta = null!;
    private Label _notasEtiqueta = null!;
    private Label _resumenEtiqueta = null!;

    private void InitializeComponent()
    {
        _cliente = new ComboBox();
        _clienteNuevo = new CheckBox();
        _nombre = new TextBox();
        _telefono = new TextBox();
        _servicio = new CheckedListBox();
        _barbero = new ComboBox();
        _estado = new ComboBox();
        _fecha = new DateTimePicker();
        _horaLibre = new ComboBox();
        _infoHoras = new Label();
        _otraHora = new CheckBox();
        _horaManual = new DateTimePicker();
        _notas = new TextBox();
        _resumen = new Label();
        _guardar = new Button();
        _cancelar = new Button();
        _clienteEtiqueta = new Label();
        _clienteNuevoEtiqueta = new Label();
        _nombreEtiqueta = new Label();
        _telefonoEtiqueta = new Label();
        _servicioEtiqueta = new Label();
        _barberoEtiqueta = new Label();
        _fechaEtiqueta = new Label();
        _horaLibreEtiqueta = new Label();
        _infoHorasEtiqueta = new Label();
        _otraHoraEtiqueta = new Label();
        _horaManualEtiqueta = new Label();
        _estadoEtiqueta = new Label();
        _notasEtiqueta = new Label();
        _resumenEtiqueta = new Label();
        _formulario = new TableLayoutPanel();
        _botones = new FlowLayoutPanel();
        _contenedor = new Panel();
        _formulario.SuspendLayout();
        _botones.SuspendLayout();
        _contenedor.SuspendLayout();
        SuspendLayout();
        //
        // _cliente
        //
        _cliente.Location = new Point(109, 3);
        _cliente.Name = "_cliente";
        _cliente.Size = new Size(88, 23);
        _cliente.TabIndex = 1;
        _cliente.SelectedIndexChanged += _cliente_SelectedIndexChanged;
        //
        // _clienteNuevo
        //
        _clienteNuevo.Location = new Point(109, 32);
        _clienteNuevo.Name = "_clienteNuevo";
        _clienteNuevo.Size = new Size(88, 24);
        _clienteNuevo.TabIndex = 3;
        //
        // _nombre
        //
        _nombre.Location = new Point(109, 62);
        _nombre.Name = "_nombre";
        _nombre.Size = new Size(88, 23);
        _nombre.TabIndex = 5;
        //
        // _telefono
        //
        _telefono.Location = new Point(109, 91);
        _telefono.Name = "_telefono";
        _telefono.Size = new Size(88, 23);
        _telefono.TabIndex = 7;
        //
        // _servicio
        //
        _servicio.Location = new Point(109, 120);
        _servicio.Name = "_servicio";
        _servicio.Size = new Size(88, 94);
        _servicio.TabIndex = 9;
        //
        // _barbero
        //
        _barbero.Location = new Point(109, 222);
        _barbero.Name = "_barbero";
        _barbero.Size = new Size(88, 23);
        _barbero.TabIndex = 11;
        //
        // _estado
        //
        _estado.Location = new Point(109, 391);
        _estado.Name = "_estado";
        _estado.Size = new Size(88, 23);
        _estado.TabIndex = 23;
        //
        // _fecha
        //
        _fecha.Location = new Point(109, 251);
        _fecha.Name = "_fecha";
        _fecha.Size = new Size(88, 23);
        _fecha.TabIndex = 13;
        //
        // _horaLibre
        //
        _horaLibre.Location = new Point(109, 280);
        _horaLibre.Name = "_horaLibre";
        _horaLibre.Size = new Size(88, 23);
        _horaLibre.TabIndex = 15;
        //
        // _infoHoras
        //
        _infoHoras.Location = new Point(109, 306);
        _infoHoras.Name = "_infoHoras";
        _infoHoras.Size = new Size(88, 23);
        _infoHoras.TabIndex = 17;
        //
        // _otraHora
        //
        _otraHora.Location = new Point(109, 332);
        _otraHora.Name = "_otraHora";
        _otraHora.Size = new Size(88, 24);
        _otraHora.TabIndex = 19;
        //
        // _horaManual
        //
        _horaManual.Location = new Point(109, 362);
        _horaManual.Name = "_horaManual";
        _horaManual.Size = new Size(88, 23);
        _horaManual.TabIndex = 21;
        //
        // _notas
        //
        _notas.Location = new Point(109, 420);
        _notas.Name = "_notas";
        _notas.Size = new Size(88, 23);
        _notas.TabIndex = 25;
        //
        // _resumen
        //
        _resumen.Location = new Point(109, 446);
        _resumen.Name = "_resumen";
        _resumen.Size = new Size(88, 23);
        _resumen.TabIndex = 27;
        //
        // _guardar
        //
        _guardar.Location = new Point(3, 3);
        _guardar.Name = "_guardar";
        _guardar.Size = new Size(75, 23);
        _guardar.TabIndex = 0;
        //
        // _cancelar
        //
        _cancelar.Location = new Point(84, 3);
        _cancelar.Name = "_cancelar";
        _cancelar.Size = new Size(75, 23);
        _cancelar.TabIndex = 1;
        //
        // _clienteEtiqueta
        //
        _clienteEtiqueta.Location = new Point(3, 0);
        _clienteEtiqueta.Name = "_clienteEtiqueta";
        _clienteEtiqueta.Size = new Size(100, 23);
        _clienteEtiqueta.TabIndex = 0;
        //
        // _clienteNuevoEtiqueta
        //
        _clienteNuevoEtiqueta.Location = new Point(3, 29);
        _clienteNuevoEtiqueta.Name = "_clienteNuevoEtiqueta";
        _clienteNuevoEtiqueta.Size = new Size(100, 23);
        _clienteNuevoEtiqueta.TabIndex = 2;
        //
        // _nombreEtiqueta
        //
        _nombreEtiqueta.Location = new Point(3, 59);
        _nombreEtiqueta.Name = "_nombreEtiqueta";
        _nombreEtiqueta.Size = new Size(100, 23);
        _nombreEtiqueta.TabIndex = 4;
        //
        // _telefonoEtiqueta
        //
        _telefonoEtiqueta.Location = new Point(3, 88);
        _telefonoEtiqueta.Name = "_telefonoEtiqueta";
        _telefonoEtiqueta.Size = new Size(100, 23);
        _telefonoEtiqueta.TabIndex = 6;
        //
        // _servicioEtiqueta
        //
        _servicioEtiqueta.Location = new Point(3, 117);
        _servicioEtiqueta.Name = "_servicioEtiqueta";
        _servicioEtiqueta.Size = new Size(100, 23);
        _servicioEtiqueta.TabIndex = 8;
        //
        // _barberoEtiqueta
        //
        _barberoEtiqueta.Location = new Point(3, 219);
        _barberoEtiqueta.Name = "_barberoEtiqueta";
        _barberoEtiqueta.Size = new Size(100, 23);
        _barberoEtiqueta.TabIndex = 10;
        //
        // _fechaEtiqueta
        //
        _fechaEtiqueta.Location = new Point(3, 248);
        _fechaEtiqueta.Name = "_fechaEtiqueta";
        _fechaEtiqueta.Size = new Size(100, 23);
        _fechaEtiqueta.TabIndex = 12;
        //
        // _horaLibreEtiqueta
        //
        _horaLibreEtiqueta.Location = new Point(3, 277);
        _horaLibreEtiqueta.Name = "_horaLibreEtiqueta";
        _horaLibreEtiqueta.Size = new Size(100, 23);
        _horaLibreEtiqueta.TabIndex = 14;
        //
        // _infoHorasEtiqueta
        //
        _infoHorasEtiqueta.Location = new Point(3, 306);
        _infoHorasEtiqueta.Name = "_infoHorasEtiqueta";
        _infoHorasEtiqueta.Size = new Size(100, 23);
        _infoHorasEtiqueta.TabIndex = 16;
        //
        // _otraHoraEtiqueta
        //
        _otraHoraEtiqueta.Location = new Point(3, 329);
        _otraHoraEtiqueta.Name = "_otraHoraEtiqueta";
        _otraHoraEtiqueta.Size = new Size(100, 23);
        _otraHoraEtiqueta.TabIndex = 18;
        //
        // _horaManualEtiqueta
        //
        _horaManualEtiqueta.Location = new Point(3, 359);
        _horaManualEtiqueta.Name = "_horaManualEtiqueta";
        _horaManualEtiqueta.Size = new Size(100, 23);
        _horaManualEtiqueta.TabIndex = 20;
        //
        // _estadoEtiqueta
        //
        _estadoEtiqueta.Location = new Point(3, 388);
        _estadoEtiqueta.Name = "_estadoEtiqueta";
        _estadoEtiqueta.Size = new Size(100, 23);
        _estadoEtiqueta.TabIndex = 22;
        //
        // _notasEtiqueta
        //
        _notasEtiqueta.Location = new Point(3, 417);
        _notasEtiqueta.Name = "_notasEtiqueta";
        _notasEtiqueta.Size = new Size(100, 23);
        _notasEtiqueta.TabIndex = 24;
        //
        // _resumenEtiqueta
        //
        _resumenEtiqueta.Location = new Point(3, 446);
        _resumenEtiqueta.Name = "_resumenEtiqueta";
        _resumenEtiqueta.Size = new Size(100, 23);
        _resumenEtiqueta.TabIndex = 26;
        //
        // _formulario
        //
        _formulario.ColumnStyles.Add(new ColumnStyle());
        _formulario.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _formulario.Controls.Add(_clienteEtiqueta, 0, 0);
        _formulario.Controls.Add(_cliente, 1, 0);
        _formulario.Controls.Add(_clienteNuevoEtiqueta, 0, 1);
        _formulario.Controls.Add(_clienteNuevo, 1, 1);
        _formulario.Controls.Add(_nombreEtiqueta, 0, 2);
        _formulario.Controls.Add(_nombre, 1, 2);
        _formulario.Controls.Add(_telefonoEtiqueta, 0, 3);
        _formulario.Controls.Add(_telefono, 1, 3);
        _formulario.Controls.Add(_servicioEtiqueta, 0, 4);
        _formulario.Controls.Add(_servicio, 1, 4);
        _formulario.Controls.Add(_barberoEtiqueta, 0, 5);
        _formulario.Controls.Add(_barbero, 1, 5);
        _formulario.Controls.Add(_fechaEtiqueta, 0, 6);
        _formulario.Controls.Add(_fecha, 1, 6);
        _formulario.Controls.Add(_horaLibreEtiqueta, 0, 7);
        _formulario.Controls.Add(_horaLibre, 1, 7);
        _formulario.Controls.Add(_infoHorasEtiqueta, 0, 8);
        _formulario.Controls.Add(_infoHoras, 1, 8);
        _formulario.Controls.Add(_otraHoraEtiqueta, 0, 9);
        _formulario.Controls.Add(_otraHora, 1, 9);
        _formulario.Controls.Add(_horaManualEtiqueta, 0, 10);
        _formulario.Controls.Add(_horaManual, 1, 10);
        _formulario.Controls.Add(_estadoEtiqueta, 0, 11);
        _formulario.Controls.Add(_estado, 1, 11);
        _formulario.Controls.Add(_notasEtiqueta, 0, 12);
        _formulario.Controls.Add(_notas, 1, 12);
        _formulario.Controls.Add(_resumenEtiqueta, 0, 13);
        _formulario.Controls.Add(_resumen, 1, 13);
        _formulario.Location = new Point(0, 0);
        _formulario.Name = "_formulario";
        _formulario.RowStyles.Add(new RowStyle());
        _formulario.RowStyles.Add(new RowStyle());
        _formulario.RowStyles.Add(new RowStyle());
        _formulario.RowStyles.Add(new RowStyle());
        _formulario.RowStyles.Add(new RowStyle());
        _formulario.RowStyles.Add(new RowStyle());
        _formulario.RowStyles.Add(new RowStyle());
        _formulario.RowStyles.Add(new RowStyle());
        _formulario.RowStyles.Add(new RowStyle());
        _formulario.RowStyles.Add(new RowStyle());
        _formulario.RowStyles.Add(new RowStyle());
        _formulario.RowStyles.Add(new RowStyle());
        _formulario.RowStyles.Add(new RowStyle());
        _formulario.RowStyles.Add(new RowStyle());
        _formulario.Size = new Size(200, 100);
        _formulario.TabIndex = 0;
        //
        // _botones
        //
        _botones.Controls.Add(_guardar);
        _botones.Controls.Add(_cancelar);
        _botones.Location = new Point(0, 0);
        _botones.Name = "_botones";
        _botones.Size = new Size(200, 100);
        _botones.TabIndex = 1;
        //
        // _contenedor
        //
        _contenedor.Controls.Add(_formulario);
        _contenedor.Controls.Add(_botones);
        _contenedor.Location = new Point(0, 0);
        _contenedor.Name = "_contenedor";
        _contenedor.Size = new Size(200, 100);
        _contenedor.TabIndex = 0;
        //
        // FrmNuevaCita
        //
        AcceptButton = _guardar;
        BackColor = SystemColors.Window;
        CancelButton = _cancelar;
        ClientSize = new Size(560, 700);
        Controls.Add(_contenedor);
        Font = new Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FrmNuevaCita";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Nueva cita";
        _formulario.ResumeLayout(false);
        _formulario.PerformLayout();
        _botones.ResumeLayout(false);
        _contenedor.ResumeLayout(false);
        ResumeLayout(false);
    }

}
