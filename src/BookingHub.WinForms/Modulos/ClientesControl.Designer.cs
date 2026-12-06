namespace BookingHub.WinForms.Modulos;

partial class ClientesControl
{
    private TableLayoutPanel formulario = null!;
    private FlowLayoutPanel acciones = null!;
    private Panel panelFormulario = null!;
    private Label tituloHistorial = null!;
    private TableLayoutPanel panelDerecho = null!;
    private FlowLayoutPanel busqueda = null!;
    private TableLayoutPanel division = null!;
    private TableLayoutPanel contenido = null!;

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
        _historial = new DataGridView
        {
            Name = "_historial",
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
        _buscar = new TextBox { Name = "_buscar", Width = 260, PlaceholderText = "Buscar por nombre, teléfono o número" };
        _inactivos = new CheckBox { Name = "_inactivos", Text = "Mostrar inactivos", AutoSize = true };
        _nombre = new TextBox { Name = "_nombre", MaxLength = 200, Dock = DockStyle.Fill };
        _telefono = new TextBox { Name = "_telefono", MaxLength = 20, Dock = DockStyle.Fill };
        _email = new TextBox { Name = "_email", MaxLength = 255, Dock = DockStyle.Fill };
        _notas = new TextBox { Name = "_notas", Multiline = true, Height = 54, MaxLength = 500, Dock = DockStyle.Fill };
        _activo = new CheckBox { Name = "_activo", Text = "Activo", AutoSize = true, Checked = true };
        _modo = new Label { Name = "_modo", AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point), Padding = new Padding(0, 0, 0, 6) };
        _resumen = new Label { Name = "_resumen", AutoSize = true, ForeColor = SystemColors.GrayText, MaximumSize = new Size(440, 0), Padding = new Padding(0, 0, 0, 6) };
        _nuevo = new Button { Name = "_nuevo", Text = "Nuevo", AutoSize = true, MinimumSize = new Size(0, 34) };
        _guardar = new Button { Name = "_guardar", Text = "Guardar", AutoSize = true, MinimumSize = new Size(0, 34), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point) };

        formulario = new TableLayoutPanel
        {
            Name = "formulario",
            ColumnCount = 2,
            RowCount = 5,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Top,
            Padding = new Padding(12)
        };
        formulario.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        formulario.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        formulario.Controls.Add(new Label { Text = "Nombre", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 12, 4) }, 0, 0);
        formulario.Controls.Add(_nombre, 1, 0);
        formulario.Controls.Add(new Label { Text = "Teléfono", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 12, 4) }, 0, 1);
        formulario.Controls.Add(_telefono, 1, 1);
        formulario.Controls.Add(new Label { Text = "Correo", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 12, 4) }, 0, 2);
        formulario.Controls.Add(_email, 1, 2);
        formulario.Controls.Add(new Label { Text = "Notas", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 12, 4) }, 0, 3);
        formulario.Controls.Add(_notas, 1, 3);
        formulario.Controls.Add(new Label { AutoSize = true }, 0, 4);
        formulario.Controls.Add(_activo, 1, 4);

        acciones = new FlowLayoutPanel { Name = "acciones", Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
        acciones.Controls.Add(_nuevo);
        acciones.Controls.Add(_guardar);
        panelFormulario = new Panel { Name = "panelFormulario", Dock = DockStyle.Top, AutoSize = true, AutoScroll = false, Padding = new Padding(0, 0, 0, 8) };
        panelFormulario.Controls.Add(acciones);
        panelFormulario.Controls.Add(formulario);
        panelFormulario.Controls.Add(_modo);
        _modo.Dock = DockStyle.Top;
        _modo.Padding = new Padding(12, 12, 0, 6);

        tituloHistorial = new Label
        {
            Name = "tituloHistorial",
            Text = "Historial de citas",
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
            AutoSize = true,
            Dock = DockStyle.Top,
            Padding = new Padding(0, 12, 0, 6)
        };
        panelDerecho = new TableLayoutPanel
        {
            Name = "panelDerecho",
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(12, 0, 0, 0)
        };
        panelDerecho.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        panelDerecho.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panelDerecho.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panelDerecho.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panelDerecho.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        panelDerecho.Controls.Add(panelFormulario, 0, 0);
        panelDerecho.Controls.Add(tituloHistorial, 0, 1);
        panelDerecho.Controls.Add(_resumen, 0, 2);
        panelDerecho.Controls.Add(_historial, 0, 3);

        busqueda = new FlowLayoutPanel { Name = "busqueda", Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(0, 4, 0, 8), WrapContents = true };
        busqueda.Controls.Add(_buscar);
        busqueda.Controls.Add(_inactivos);
        division = new TableLayoutPanel { Name = "division", Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        division.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        division.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        division.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        division.Controls.Add(_grilla, 0, 0);
        division.Controls.Add(panelDerecho, 1, 0);

        contenido = new TableLayoutPanel { Name = "contenido", Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(16) };
        contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        contenido.Controls.Add(new Label { Text = "Clientes", AutoSize = true, Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point), Padding = new Padding(0, 0, 0, 10) }, 0, 0);
        contenido.Controls.Add(busqueda, 0, 1);
        contenido.Controls.Add(division, 0, 2);
        Controls.Add(contenido);
    }
}
