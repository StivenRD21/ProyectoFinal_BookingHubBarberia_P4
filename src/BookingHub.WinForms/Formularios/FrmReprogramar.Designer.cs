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
    private Panel _contenedor = null!;
    private TableLayoutPanel _formulario = null!;
    private FlowLayoutPanel _botones = null!;
    private Label _barberoEtiqueta = null!;
    private Label _fechaEtiqueta = null!;
    private Label _horaLibreEtiqueta = null!;
    private Label _infoHorasEtiqueta = null!;
    private Label _otraHoraEtiqueta = null!;
    private Label _horaManualEtiqueta = null!;
    private Label _resumenEtiqueta = null!;

    private void InitializeComponent()
    {
        _barbero = new ComboBox
        {
            Name = "_barbero",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Dock = DockStyle.Fill
        };
        _fecha = new DateTimePicker
        {
            Name = "_fecha",
            Format = DateTimePickerFormat.Short,
            Dock = DockStyle.Fill
        };
        _horaLibre = new ComboBox
        {
            Name = "_horaLibre",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Dock = DockStyle.Fill
        };
        _infoHoras = new Label
        {
            Name = "_infoHoras",
            Text = "Las horas disponibles aparecerán al elegir un barbero y una fecha.",
            AutoSize = true,
            ForeColor = SystemColors.GrayText,
            Anchor = AnchorStyles.Left
        };
        _otraHora = new CheckBox
        {
            Name = "_otraHora",
            Text = "Usar otra hora",
            AutoSize = true,
            Anchor = AnchorStyles.Left
        };
        _horaManual = new DateTimePicker
        {
            Name = "_horaManual",
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "HH:mm",
            ShowUpDown = true,
            Enabled = false,
            Dock = DockStyle.Fill
        };
        _resumen = new Label
        {
            Name = "_resumen",
            Text = "Elige una hora para ver el nuevo horario.",
            AutoSize = true,
            ForeColor = SystemColors.GrayText,
            Anchor = AnchorStyles.Left
        };
        _guardar = new Button
        {
            Name = "_guardar",
            Text = "Reprogramar",
            AutoSize = true,
            MinimumSize = new Size(0, 34),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
            Margin = new Padding(0, 4, 8, 4)
        };
        _cancelar = new Button
        {
            Name = "_cancelar",
            Text = "Cancelar",
            AutoSize = true,
            MinimumSize = new Size(0, 34),
            DialogResult = DialogResult.Cancel,
            Margin = new Padding(0, 4, 8, 4)
        };
        _actual = new Label
        {
            Name = "_actual",
            Text = "Información de la cita actual",
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
            Dock = DockStyle.Top,
            Padding = new Padding(0, 0, 0, 12)
        };
        _barberoEtiqueta = new Label { Name = "_barberoEtiqueta", Text = "Barbero", AutoSize = true, Anchor = AnchorStyles.Left, ForeColor = SystemColors.GrayText, Margin = new Padding(0, 8, 12, 4) };
        _fechaEtiqueta = new Label { Name = "_fechaEtiqueta", Text = "Fecha", AutoSize = true, Anchor = AnchorStyles.Left, ForeColor = SystemColors.GrayText, Margin = new Padding(0, 8, 12, 4) };
        _horaLibreEtiqueta = new Label { Name = "_horaLibreEtiqueta", Text = "Hora libre", AutoSize = true, Anchor = AnchorStyles.Left, ForeColor = SystemColors.GrayText, Margin = new Padding(0, 8, 12, 4) };
        _infoHorasEtiqueta = new Label { Name = "_infoHorasEtiqueta", AutoSize = true, Anchor = AnchorStyles.Left, ForeColor = SystemColors.GrayText, Margin = new Padding(0, 8, 12, 4) };
        _otraHoraEtiqueta = new Label { Name = "_otraHoraEtiqueta", AutoSize = true, Anchor = AnchorStyles.Left, ForeColor = SystemColors.GrayText, Margin = new Padding(0, 8, 12, 4) };
        _horaManualEtiqueta = new Label { Name = "_horaManualEtiqueta", Text = "Otra hora", AutoSize = true, Anchor = AnchorStyles.Left, ForeColor = SystemColors.GrayText, Margin = new Padding(0, 8, 12, 4) };
        _resumenEtiqueta = new Label { Name = "_resumenEtiqueta", AutoSize = true, Anchor = AnchorStyles.Left, ForeColor = SystemColors.GrayText, Margin = new Padding(0, 8, 12, 4) };

        _formulario = new TableLayoutPanel
        {
            Name = "_formulario",
            ColumnCount = 2,
            RowCount = 7,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Top,
            Padding = new Padding(0, 0, 0, 8)
        };
        _formulario.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        _formulario.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _formulario.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _formulario.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _formulario.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _formulario.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _formulario.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _formulario.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _formulario.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _formulario.Controls.Add(_barberoEtiqueta, 0, 0);
        _formulario.Controls.Add(_barbero, 1, 0);
        _formulario.Controls.Add(_fechaEtiqueta, 0, 1);
        _formulario.Controls.Add(_fecha, 1, 1);
        _formulario.Controls.Add(_horaLibreEtiqueta, 0, 2);
        _formulario.Controls.Add(_horaLibre, 1, 2);
        _formulario.Controls.Add(_infoHorasEtiqueta, 0, 3);
        _formulario.Controls.Add(_infoHoras, 1, 3);
        _formulario.Controls.Add(_otraHoraEtiqueta, 0, 4);
        _formulario.Controls.Add(_otraHora, 1, 4);
        _formulario.Controls.Add(_horaManualEtiqueta, 0, 5);
        _formulario.Controls.Add(_horaManual, 1, 5);
        _formulario.Controls.Add(_resumenEtiqueta, 0, 6);
        _formulario.Controls.Add(_resumen, 1, 6);

        _botones = new FlowLayoutPanel
        {
            Name = "_botones",
            Dock = DockStyle.Bottom,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            Padding = new Padding(0, 0, 0, 8)
        };
        _botones.Controls.Add(_guardar);
        _botones.Controls.Add(_cancelar);

        _contenedor = new Panel
        {
            Name = "_contenedor",
            Dock = DockStyle.Fill,
            Padding = new Padding(20)
        };
        _contenedor.Controls.Add(_formulario);
        _contenedor.Controls.Add(_botones);
        _contenedor.Controls.Add(_actual);

        SuspendLayout();
        Text = "Reprogramar cita";
        Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(500, 420);
        BackColor = SystemColors.Window;
        AcceptButton = _guardar;
        CancelButton = _cancelar;
        Controls.Add(_contenedor);
        ResumeLayout(false);
    }
}
