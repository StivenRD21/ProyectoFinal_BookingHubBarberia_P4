namespace BookingHub.WinForms.Modulos;

partial class ReportesControl
{
    private FlowLayoutPanel filtros = null!;
    private FlowLayoutPanel tarjetas = null!;
    private TableLayoutPanel panelBarbero = null!;
    private TableLayoutPanel panelServicio = null!;
    private TableLayoutPanel panelMetodo = null!;
    private TableLayoutPanel inferiores = null!;
    private TableLayoutPanel tablas = null!;
    private TableLayoutPanel contenido = null!;

    private DateTimePicker _desde = null!;
    private DateTimePicker _hasta = null!;
    private Label _ingresos = null!;
    private Label _propinas = null!;
    private Label _itbis = null!;
    private Label _cobros = null!;
    private Label _completadas = null!;
    private Label _porCobrar = null!;
    private DataGridView _porBarbero = null!;
    private DataGridView _porServicio = null!;
    private DataGridView _porMetodo = null!;
    private Button _generar = null!;
    private Button _mes = null!;
    private Button _hoyBoton = null!;
    private Button _exportar = null!;

    private void InitializeComponent()
    {
        _desde = new DateTimePicker { Name = "_desde", Format = DateTimePickerFormat.Short, Width = 130 };
        _hasta = new DateTimePicker { Name = "_hasta", Format = DateTimePickerFormat.Short, Width = 130 };
        _ingresos = new Label { Name = "_ingresos", Text = "Ingresos\n—", AutoSize = false, Size = new Size(176, 72), BackColor = SystemColors.Window, Padding = new Padding(14, 12, 14, 12), Margin = new Padding(0, 0, 12, 0), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point) };
        _itbis = new Label { Name = "_itbis", Text = "ITBIS (18 %)\n—", AutoSize = false, Size = new Size(176, 72), BackColor = SystemColors.Window, Padding = new Padding(14, 12, 14, 12), Margin = new Padding(0, 0, 12, 0), Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point) };
        _propinas = new Label { Name = "_propinas", Text = "Propinas\n—", AutoSize = false, Size = new Size(176, 72), BackColor = SystemColors.Window, Padding = new Padding(14, 12, 14, 12), Margin = new Padding(0, 0, 12, 0), Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point) };
        _cobros = new Label { Name = "_cobros", Text = "Cobros\n—", AutoSize = false, Size = new Size(176, 72), BackColor = SystemColors.Window, Padding = new Padding(14, 12, 14, 12), Margin = new Padding(0, 0, 12, 0), Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point) };
        _completadas = new Label { Name = "_completadas", Text = "Completadas\n—", AutoSize = false, Size = new Size(176, 72), BackColor = SystemColors.Window, Padding = new Padding(14, 12, 14, 12), Margin = new Padding(0, 0, 12, 0), Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point) };
        _porCobrar = new Label { Name = "_porCobrar", Text = "Por cobrar\n—", AutoSize = false, Size = new Size(176, 72), BackColor = SystemColors.Window, Padding = new Padding(14, 12, 14, 12), Margin = new Padding(0, 0, 12, 0), Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point) };
        _porBarbero = new DataGridView { Name = "_porBarbero", Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false, BackgroundColor = SystemColors.Window };
        _porServicio = new DataGridView { Name = "_porServicio", Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false, BackgroundColor = SystemColors.Window };
        _porMetodo = new DataGridView { Name = "_porMetodo", Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false, BackgroundColor = SystemColors.Window };
        _generar = new Button { Name = "_generar", Text = "Generar reporte", AutoSize = true, MinimumSize = new Size(0, 34), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point) };
        _mes = new Button { Name = "_mes", Text = "Este mes", AutoSize = true, MinimumSize = new Size(0, 34) };
        _hoyBoton = new Button { Name = "_hoyBoton", Text = "Hoy", AutoSize = true, MinimumSize = new Size(0, 34) };
        _exportar = new Button { Name = "_exportar", Text = "Exportar a Excel", AutoSize = true, MinimumSize = new Size(0, 34) };

        filtros = new FlowLayoutPanel { Name = "filtros", Dock = DockStyle.Fill, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true, Padding = new Padding(0, 4, 0, 8) };
        filtros.Controls.Add(new Label { Text = "Desde", AutoSize = true, Margin = new Padding(0, 9, 6, 4) });
        filtros.Controls.Add(_desde);
        filtros.Controls.Add(new Label { Text = "Hasta", AutoSize = true, Margin = new Padding(0, 9, 6, 4) });
        filtros.Controls.Add(_hasta);
        filtros.Controls.Add(_generar);
        filtros.Controls.Add(_hoyBoton);
        filtros.Controls.Add(_mes);
        filtros.Controls.Add(_exportar);
        tarjetas = new FlowLayoutPanel { Name = "tarjetas", Dock = DockStyle.Fill, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true, Padding = new Padding(0, 4, 0, 8) };
        tarjetas.Controls.Add(_ingresos);
        tarjetas.Controls.Add(_itbis);
        tarjetas.Controls.Add(_propinas);
        tarjetas.Controls.Add(_cobros);
        tarjetas.Controls.Add(_completadas);
        tarjetas.Controls.Add(_porCobrar);

        panelBarbero = new TableLayoutPanel { Name = "panelBarbero", Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(0, 0, 0, 8) };
        panelBarbero.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        panelBarbero.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panelBarbero.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        panelBarbero.Controls.Add(new Label { Text = "Por barbero: comisión (sobre el cobro sin ITBIS) + propinas = a pagar", AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point), Padding = new Padding(0, 4, 0, 6) }, 0, 0);
        panelBarbero.Controls.Add(_porBarbero, 0, 1);
        panelServicio = new TableLayoutPanel { Name = "panelServicio", Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(0, 0, 8, 0) };
        panelServicio.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        panelServicio.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panelServicio.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        panelServicio.Controls.Add(new Label { Text = "Servicios y productos más vendidos", AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point), Padding = new Padding(0, 4, 0, 6) }, 0, 0);
        panelServicio.Controls.Add(_porServicio, 0, 1);
        panelMetodo = new TableLayoutPanel { Name = "panelMetodo", Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        panelMetodo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        panelMetodo.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panelMetodo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        panelMetodo.Controls.Add(new Label { Text = "Por método de pago", AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point), Padding = new Padding(0, 4, 0, 6) }, 0, 0);
        panelMetodo.Controls.Add(_porMetodo, 0, 1);
        inferiores = new TableLayoutPanel { Name = "inferiores", Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        inferiores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
        inferiores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        inferiores.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        inferiores.Controls.Add(panelServicio, 0, 0);
        inferiores.Controls.Add(panelMetodo, 1, 0);

        tablas = new TableLayoutPanel { Name = "tablas", Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        tablas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tablas.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
        tablas.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
        tablas.Controls.Add(panelBarbero, 0, 0);
        tablas.Controls.Add(inferiores, 0, 1);

        contenido = new TableLayoutPanel { Name = "contenido", Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(16) };
        contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        contenido.Controls.Add(new Label { Text = "Reporte de ingresos", AutoSize = true, Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point), Padding = new Padding(0, 0, 0, 10) }, 0, 0);
        contenido.Controls.Add(filtros, 0, 1);
        contenido.Controls.Add(tarjetas, 0, 2);
        contenido.Controls.Add(tablas, 0, 3);
        Controls.Add(contenido);
    }
}
