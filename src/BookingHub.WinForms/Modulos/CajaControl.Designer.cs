namespace BookingHub.WinForms.Modulos;

partial class CajaControl
{
    private FlowLayoutPanel filtros = null!;
    private TableLayoutPanel division = null!;
    private TableLayoutPanel contenido = null!;

    private DateTimePicker _fecha = null!;
    private DataGridView _pagos = null!;
    private DataGridView _porMetodo = null!;
    private Label _totales = null!;
    private Button _cargar = null!;
    private Button _imprimir = null!;
    private Button _anular = null!;
    private Button _exportar = null!;

    private void InitializeComponent()
    {
        _fecha = new DateTimePicker { Name = "_fecha", Format = DateTimePickerFormat.Short, Width = 130 };
        _pagos = new DataGridView
        {
            Name = "_pagos",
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
        _porMetodo = new DataGridView
        {
            Name = "_porMetodo",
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
        _totales = new Label
        {
            Name = "_totales",
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
            Padding = new Padding(0, 8, 0, 8)
        };
        _cargar = new Button { Name = "_cargar", Text = "Cargar", AutoSize = true, MinimumSize = new Size(0, 34) };
        _imprimir = new Button { Name = "_imprimir", Text = "Imprimir cierre de caja", AutoSize = true, MinimumSize = new Size(0, 34), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point) };
        _anular = new Button { Name = "_anular", Text = "Anular cobro", AutoSize = true, MinimumSize = new Size(0, 34) };
        _exportar = new Button { Name = "_exportar", Text = "Exportar a Excel", AutoSize = true, MinimumSize = new Size(0, 34) };

        filtros = new FlowLayoutPanel
        {
            Name = "filtros",
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            Padding = new Padding(0, 4, 0, 4)
        };
        filtros.Controls.Add(new Label { Text = "Fecha", AutoSize = true, Margin = new Padding(0, 9, 6, 4) });
        filtros.Controls.Add(_fecha);
        filtros.Controls.Add(_cargar);
        filtros.Controls.Add(_imprimir);
        filtros.Controls.Add(_anular);
        filtros.Controls.Add(_exportar);

        division = new TableLayoutPanel
        {
            Name = "division",
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };
        division.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
        division.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        division.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        division.Controls.Add(_pagos, 0, 0);
        division.Controls.Add(_porMetodo, 1, 0);

        contenido = new TableLayoutPanel
        {
            Name = "contenido",
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(16)
        };
        contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        contenido.Controls.Add(new Label { Text = "Caja y cierre del día", AutoSize = true, Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point), Padding = new Padding(0, 0, 0, 10) }, 0, 0);
        contenido.Controls.Add(filtros, 0, 1);
        contenido.Controls.Add(_totales, 0, 2);
        contenido.Controls.Add(division, 0, 3);
        Controls.Add(contenido);
    }
}
