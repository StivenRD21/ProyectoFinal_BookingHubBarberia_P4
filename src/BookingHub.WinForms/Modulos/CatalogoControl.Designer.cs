namespace BookingHub.WinForms.Modulos;

partial class CatalogoControl
{
    private TableLayoutPanel formulario = null!;
    private FlowLayoutPanel acciones = null!;
    private Panel panelFormulario = null!;
    private TableLayoutPanel division = null!;
    private TableLayoutPanel contenido = null!;

    private DataGridView _grilla = null!;
    private TextBox _nombre = null!;
    private TextBox _descripcion = null!;
    private ComboBox _tipo = null!;
    private NumericUpDown _precio = null!;
    private NumericUpDown _duracion = null!;
    private CheckBox _activo = null!;
    private Label _modo = null!;
    private Button _nuevo = null!;
    private Button _guardar = null!;
    private Button _eliminar = null!;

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
        _descripcion = new TextBox { Name = "_descripcion", Multiline = true, Height = 60, Dock = DockStyle.Fill };
        _tipo = new ComboBox { Name = "_tipo", DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
        _tipo.Items.AddRange(new object[] { "Servicio", "Producto" });
        _precio = new NumericUpDown { Name = "_precio", Maximum = 100000, DecimalPlaces = 2, ThousandsSeparator = true, Dock = DockStyle.Fill };
        _duracion = new NumericUpDown { Name = "_duracion", Maximum = 600, Dock = DockStyle.Fill };
        _activo = new CheckBox { Name = "_activo", Text = "Activo", AutoSize = true, Checked = true };
        _modo = new Label
        {
            Name = "_modo",
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
            Padding = new Padding(0, 0, 0, 6)
        };
        _nuevo = new Button { Name = "_nuevo", Text = "Nuevo", AutoSize = true, MinimumSize = new Size(0, 34) };
        _guardar = new Button { Name = "_guardar", Text = "Guardar", AutoSize = true, MinimumSize = new Size(0, 34), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point) };
        _eliminar = new Button { Name = "_eliminar", Text = "Eliminar", AutoSize = true, MinimumSize = new Size(0, 34) };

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
        formulario.Controls.Add(new Label { Text = "Descripción", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 12, 4) }, 0, 1);
        formulario.Controls.Add(_descripcion, 1, 1);
        formulario.Controls.Add(new Label { Text = "Tipo", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 12, 4) }, 0, 2);
        formulario.Controls.Add(_tipo, 1, 2);
        formulario.Controls.Add(new Label { Text = "Precio", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 12, 4) }, 0, 3);
        formulario.Controls.Add(_precio, 1, 3);
        formulario.Controls.Add(new Label { Text = "Duración (min)", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 12, 4) }, 0, 4);
        formulario.Controls.Add(_duracion, 1, 4);
        formulario.Controls.Add(new Label { AutoSize = true }, 0, 5);
        formulario.Controls.Add(_activo, 1, 5);

        acciones = new FlowLayoutPanel { Name = "acciones", Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
        acciones.Controls.Add(_nuevo);
        acciones.Controls.Add(_guardar);
        acciones.Controls.Add(_eliminar);
        panelFormulario = new Panel { Name = "panelFormulario", Dock = DockStyle.Fill, AutoScroll = true };
        panelFormulario.Controls.Add(acciones);
        panelFormulario.Controls.Add(formulario);
        panelFormulario.Controls.Add(_modo);
        _modo.Dock = DockStyle.Top;
        _modo.Padding = new Padding(12, 12, 0, 6);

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
        contenido.Controls.Add(new Label { Text = "Catálogo de servicios y productos", AutoSize = true, Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point), Padding = new Padding(0, 0, 0, 10) }, 0, 0);
        contenido.Controls.Add(division, 0, 1);
        Controls.Add(contenido);
    }
}
