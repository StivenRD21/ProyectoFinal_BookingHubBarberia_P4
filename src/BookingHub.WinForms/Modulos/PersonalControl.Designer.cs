namespace BookingHub.WinForms.Modulos;

partial class PersonalControl
{
    private TableLayoutPanel datosBarbero = null!;
    private TableLayoutPanel formulario = null!;
    private FlowLayoutPanel acciones = null!;
    private Panel panelFormulario = null!;
    private TableLayoutPanel division = null!;
    private TableLayoutPanel contenido = null!;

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
        _grilla = new DataGridView
        {
            Name = "_grilla",
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false,
            BackgroundColor = SystemColors.Window
        };
        _nombre = new TextBox { Name = "_nombre", Dock = DockStyle.Fill };
        _email = new TextBox { Name = "_email", Dock = DockStyle.Fill };
        _telefono = new TextBox { Name = "_telefono", Dock = DockStyle.Fill };
        _rol = new ComboBox { Name = "_rol", DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
        _password = new TextBox { Name = "_password", UseSystemPasswordChar = true, PlaceholderText = "Vacío = no cambiar", Dock = DockStyle.Fill };
        _activo = new CheckBox { Name = "_activo", Text = "Activo", AutoSize = true, Checked = true };
        _apodo = new TextBox { Name = "_apodo", Dock = DockStyle.Fill };
        _cedula = new TextBox { Name = "_cedula", Dock = DockStyle.Fill };
        _comision = new NumericUpDown { Name = "_comision", Maximum = 100, DecimalPlaces = 0, Dock = DockStyle.Fill };
        _color = new Button { Name = "_color", Text = "Elegir color", AutoSize = true, MinimumSize = new Size(0, 34) };
        _grupoBarbero = new GroupBox { Name = "_grupoBarbero", Text = "Datos de barbero", AutoSize = true, Padding = new Padding(10), Dock = DockStyle.Top };
        _modo = new Label { Name = "_modo", AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point), Padding = new Padding(12, 12, 0, 6) };
        _nuevo = new Button { Name = "_nuevo", Text = "Nuevo", AutoSize = true, MinimumSize = new Size(0, 34) };
        _guardar = new Button { Name = "_guardar", Text = "Guardar", AutoSize = true, MinimumSize = new Size(0, 34), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point) };

        datosBarbero = new TableLayoutPanel { Name = "datosBarbero", ColumnCount = 2, RowCount = 4, AutoSize = true, Dock = DockStyle.Top, Padding = new Padding(8) };
        datosBarbero.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        datosBarbero.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        datosBarbero.Controls.Add(new Label { Text = "Apodo", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 12, 4) }, 0, 0);
        datosBarbero.Controls.Add(_apodo, 1, 0);
        datosBarbero.Controls.Add(new Label { Text = "Cédula", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 12, 4) }, 0, 1);
        datosBarbero.Controls.Add(_cedula, 1, 1);
        datosBarbero.Controls.Add(new Label { Text = "Comisión (%)", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 12, 4) }, 0, 2);
        datosBarbero.Controls.Add(_comision, 1, 2);
        datosBarbero.Controls.Add(new Label { Text = "Color", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 12, 4) }, 0, 3);
        datosBarbero.Controls.Add(_color, 1, 3);
        _grupoBarbero.Controls.Add(datosBarbero);

        formulario = new TableLayoutPanel
        {
            Name = "formulario",
            ColumnCount = 2,
            RowCount = 6,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Top,
            Padding = new Padding(12)
        };
        formulario.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        formulario.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        formulario.Controls.Add(new Label { Text = "Nombre", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 12, 4) }, 0, 0);
        formulario.Controls.Add(_nombre, 1, 0);
        formulario.Controls.Add(new Label { Text = "Correo", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 12, 4) }, 0, 1);
        formulario.Controls.Add(_email, 1, 1);
        formulario.Controls.Add(new Label { Text = "Teléfono", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 12, 4) }, 0, 2);
        formulario.Controls.Add(_telefono, 1, 2);
        formulario.Controls.Add(new Label { Text = "Rol", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 12, 4) }, 0, 3);
        formulario.Controls.Add(_rol, 1, 3);
        formulario.Controls.Add(new Label { Text = "Contraseña", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 12, 4) }, 0, 4);
        formulario.Controls.Add(_password, 1, 4);
        formulario.Controls.Add(new Label { AutoSize = true }, 0, 5);
        formulario.Controls.Add(_activo, 1, 5);
        acciones = new FlowLayoutPanel { Name = "acciones", Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
        acciones.Controls.Add(_nuevo);
        acciones.Controls.Add(_guardar);

        panelFormulario = new Panel { Name = "panelFormulario", Dock = DockStyle.Fill, AutoScroll = true };
        panelFormulario.Controls.Add(acciones);
        panelFormulario.Controls.Add(_grupoBarbero);
        panelFormulario.Controls.Add(formulario);
        panelFormulario.Controls.Add(_modo);

        division = new TableLayoutPanel { Name = "division", Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        division.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
        division.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        division.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        division.Controls.Add(_grilla, 0, 0);
        division.Controls.Add(panelFormulario, 1, 0);

        contenido = new TableLayoutPanel { Name = "contenido", Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(16) };
        contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        contenido.Controls.Add(new Label { Text = "Personal y usuarios del sistema", AutoSize = true, Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point), Padding = new Padding(0, 0, 0, 10) }, 0, 0);
        contenido.Controls.Add(division, 0, 1);
        Controls.Add(contenido);
    }
}
