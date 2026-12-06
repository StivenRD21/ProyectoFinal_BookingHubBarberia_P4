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

    private Label _etiquetaDisenador1 = null!;
    private Label _etiquetaDisenador2 = null!;
    private Label _etiquetaDisenador3 = null!;
    private Label _etiquetaDisenador4 = null!;
    private Label _etiquetaDisenador5 = null!;
    private Label _etiquetaDisenador6 = null!;

    private void InitializeComponent()
    {
        SuspendLayout();
        _desde = new DateTimePicker();
        _desde.Name = "_desde";
        _desde.Format = DateTimePickerFormat.Short;
        _desde.Width = 130;

        _hasta = new DateTimePicker();
        _hasta.Name = "_hasta";
        _hasta.Format = DateTimePickerFormat.Short;
        _hasta.Width = 130;

        _ingresos = new Label();
        _ingresos.Name = "_ingresos";
        _ingresos.Text = "Ingresos\n—";
        _ingresos.AutoSize = false;
        _ingresos.Size = new Size(176, 72);
        _ingresos.BackColor = SystemColors.Window;
        _ingresos.Padding = new Padding(14, 12, 14, 12);
        _ingresos.Margin = new Padding(0, 0, 12, 0);
        _ingresos.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);

        _itbis = new Label();
        _itbis.Name = "_itbis";
        _itbis.Text = "ITBIS (18 %)\n—";
        _itbis.AutoSize = false;
        _itbis.Size = new Size(176, 72);
        _itbis.BackColor = SystemColors.Window;
        _itbis.Padding = new Padding(14, 12, 14, 12);
        _itbis.Margin = new Padding(0, 0, 12, 0);
        _itbis.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);

        _propinas = new Label();
        _propinas.Name = "_propinas";
        _propinas.Text = "Propinas\n—";
        _propinas.AutoSize = false;
        _propinas.Size = new Size(176, 72);
        _propinas.BackColor = SystemColors.Window;
        _propinas.Padding = new Padding(14, 12, 14, 12);
        _propinas.Margin = new Padding(0, 0, 12, 0);
        _propinas.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);

        _cobros = new Label();
        _cobros.Name = "_cobros";
        _cobros.Text = "Cobros\n—";
        _cobros.AutoSize = false;
        _cobros.Size = new Size(176, 72);
        _cobros.BackColor = SystemColors.Window;
        _cobros.Padding = new Padding(14, 12, 14, 12);
        _cobros.Margin = new Padding(0, 0, 12, 0);
        _cobros.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);

        _completadas = new Label();
        _completadas.Name = "_completadas";
        _completadas.Text = "Completadas\n—";
        _completadas.AutoSize = false;
        _completadas.Size = new Size(176, 72);
        _completadas.BackColor = SystemColors.Window;
        _completadas.Padding = new Padding(14, 12, 14, 12);
        _completadas.Margin = new Padding(0, 0, 12, 0);
        _completadas.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);

        _porCobrar = new Label();
        _porCobrar.Name = "_porCobrar";
        _porCobrar.Text = "Por cobrar\n—";
        _porCobrar.AutoSize = false;
        _porCobrar.Size = new Size(176, 72);
        _porCobrar.BackColor = SystemColors.Window;
        _porCobrar.Padding = new Padding(14, 12, 14, 12);
        _porCobrar.Margin = new Padding(0, 0, 12, 0);
        _porCobrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);

        _porBarbero = new DataGridView();
        _porBarbero.Name = "_porBarbero";
        _porBarbero.Dock = DockStyle.Fill;
        _porBarbero.ReadOnly = true;
        _porBarbero.AllowUserToAddRows = false;
        _porBarbero.AllowUserToDeleteRows = false;
        _porBarbero.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _porBarbero.RowHeadersVisible = false;
        _porBarbero.BackgroundColor = SystemColors.Window;

        _porServicio = new DataGridView();
        _porServicio.Name = "_porServicio";
        _porServicio.Dock = DockStyle.Fill;
        _porServicio.ReadOnly = true;
        _porServicio.AllowUserToAddRows = false;
        _porServicio.AllowUserToDeleteRows = false;
        _porServicio.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _porServicio.RowHeadersVisible = false;
        _porServicio.BackgroundColor = SystemColors.Window;

        _porMetodo = new DataGridView();
        _porMetodo.Name = "_porMetodo";
        _porMetodo.Dock = DockStyle.Fill;
        _porMetodo.ReadOnly = true;
        _porMetodo.AllowUserToAddRows = false;
        _porMetodo.AllowUserToDeleteRows = false;
        _porMetodo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _porMetodo.RowHeadersVisible = false;
        _porMetodo.BackgroundColor = SystemColors.Window;

        _generar = new Button();
        _generar.Name = "_generar";
        _generar.Text = "Generar reporte";
        _generar.AutoSize = true;
        _generar.MinimumSize = new Size(0, 34);
        _generar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);

        _mes = new Button();
        _mes.Name = "_mes";
        _mes.Text = "Este mes";
        _mes.AutoSize = true;
        _mes.MinimumSize = new Size(0, 34);

        _hoyBoton = new Button();
        _hoyBoton.Name = "_hoyBoton";
        _hoyBoton.Text = "Hoy";
        _hoyBoton.AutoSize = true;
        _hoyBoton.MinimumSize = new Size(0, 34);

        _exportar = new Button();
        _exportar.Name = "_exportar";
        _exportar.Text = "Exportar a Excel";
        _exportar.AutoSize = true;
        _exportar.MinimumSize = new Size(0, 34);
        _generar.Click += _generar_Click;
        _hoyBoton.Click += _hoyBoton_Click;
        _mes.Click += _mes_Click;
        _exportar.Click += _exportar_Click;

        filtros = new FlowLayoutPanel();
        filtros.Name = "filtros";
        filtros.Dock = DockStyle.Fill;
        filtros.AutoSize = true;
        filtros.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        filtros.WrapContents = true;
        filtros.Padding = new Padding(0, 4, 0, 8);

        _etiquetaDisenador6 = new Label();
        _etiquetaDisenador6.Name = "_etiquetaDisenador6";
        _etiquetaDisenador6.Text = "Desde";
        _etiquetaDisenador6.AutoSize = true;
        _etiquetaDisenador6.Margin = new Padding(0, 9, 6, 4);
        filtros.Controls.Add(_etiquetaDisenador6);
        filtros.Controls.Add(_desde);
        _etiquetaDisenador5 = new Label();
        _etiquetaDisenador5.Name = "_etiquetaDisenador5";
        _etiquetaDisenador5.Text = "Hasta";
        _etiquetaDisenador5.AutoSize = true;
        _etiquetaDisenador5.Margin = new Padding(0, 9, 6, 4);
        filtros.Controls.Add(_etiquetaDisenador5);
        filtros.Controls.Add(_hasta);
        filtros.Controls.Add(_generar);
        filtros.Controls.Add(_hoyBoton);
        filtros.Controls.Add(_mes);
        filtros.Controls.Add(_exportar);
        tarjetas = new FlowLayoutPanel();
        tarjetas.Name = "tarjetas";
        tarjetas.Dock = DockStyle.Fill;
        tarjetas.AutoSize = true;
        tarjetas.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tarjetas.WrapContents = true;
        tarjetas.Padding = new Padding(0, 4, 0, 8);

        tarjetas.Controls.Add(_ingresos);
        tarjetas.Controls.Add(_itbis);
        tarjetas.Controls.Add(_propinas);
        tarjetas.Controls.Add(_cobros);
        tarjetas.Controls.Add(_completadas);
        tarjetas.Controls.Add(_porCobrar);

        panelBarbero = new TableLayoutPanel();
        panelBarbero.Name = "panelBarbero";
        panelBarbero.Dock = DockStyle.Fill;
        panelBarbero.ColumnCount = 1;
        panelBarbero.RowCount = 2;
        panelBarbero.Padding = new Padding(0, 0, 0, 8);

        panelBarbero.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        panelBarbero.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panelBarbero.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _etiquetaDisenador4 = new Label();
        _etiquetaDisenador4.Name = "_etiquetaDisenador4";
        _etiquetaDisenador4.Text = "Por barbero: comisión (sobre el cobro sin ITBIS) + propinas = a pagar";
        _etiquetaDisenador4.AutoSize = true;
        _etiquetaDisenador4.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        _etiquetaDisenador4.Padding = new Padding(0, 4, 0, 6);
        panelBarbero.Controls.Add(_etiquetaDisenador4, 0, 0);
        panelBarbero.Controls.Add(_porBarbero, 0, 1);
        panelServicio = new TableLayoutPanel();
        panelServicio.Name = "panelServicio";
        panelServicio.Dock = DockStyle.Fill;
        panelServicio.ColumnCount = 1;
        panelServicio.RowCount = 2;
        panelServicio.Padding = new Padding(0, 0, 8, 0);

        panelServicio.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        panelServicio.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panelServicio.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _etiquetaDisenador3 = new Label();
        _etiquetaDisenador3.Name = "_etiquetaDisenador3";
        _etiquetaDisenador3.Text = "Servicios y productos más vendidos";
        _etiquetaDisenador3.AutoSize = true;
        _etiquetaDisenador3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        _etiquetaDisenador3.Padding = new Padding(0, 4, 0, 6);
        panelServicio.Controls.Add(_etiquetaDisenador3, 0, 0);
        panelServicio.Controls.Add(_porServicio, 0, 1);
        panelMetodo = new TableLayoutPanel();
        panelMetodo.Name = "panelMetodo";
        panelMetodo.Dock = DockStyle.Fill;
        panelMetodo.ColumnCount = 1;
        panelMetodo.RowCount = 2;

        panelMetodo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        panelMetodo.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panelMetodo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _etiquetaDisenador2 = new Label();
        _etiquetaDisenador2.Name = "_etiquetaDisenador2";
        _etiquetaDisenador2.Text = "Por método de pago";
        _etiquetaDisenador2.AutoSize = true;
        _etiquetaDisenador2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        _etiquetaDisenador2.Padding = new Padding(0, 4, 0, 6);
        panelMetodo.Controls.Add(_etiquetaDisenador2, 0, 0);
        panelMetodo.Controls.Add(_porMetodo, 0, 1);
        inferiores = new TableLayoutPanel();
        inferiores.Name = "inferiores";
        inferiores.Dock = DockStyle.Fill;
        inferiores.ColumnCount = 2;
        inferiores.RowCount = 1;

        inferiores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
        inferiores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        inferiores.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        inferiores.Controls.Add(panelServicio, 0, 0);
        inferiores.Controls.Add(panelMetodo, 1, 0);

        tablas = new TableLayoutPanel();
        tablas.Name = "tablas";
        tablas.Dock = DockStyle.Fill;
        tablas.ColumnCount = 1;
        tablas.RowCount = 2;

        tablas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tablas.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
        tablas.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
        tablas.Controls.Add(panelBarbero, 0, 0);
        tablas.Controls.Add(inferiores, 0, 1);

        contenido = new TableLayoutPanel();
        contenido.Name = "contenido";
        contenido.Dock = DockStyle.Fill;
        contenido.ColumnCount = 1;
        contenido.RowCount = 4;
        contenido.Padding = new Padding(16);

        contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _etiquetaDisenador1 = new Label();
        _etiquetaDisenador1.Name = "_etiquetaDisenador1";
        _etiquetaDisenador1.Text = "Reporte de ingresos";
        _etiquetaDisenador1.AutoSize = true;
        _etiquetaDisenador1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
        _etiquetaDisenador1.Padding = new Padding(0, 0, 0, 10);
        contenido.Controls.Add(_etiquetaDisenador1, 0, 0);
        contenido.Controls.Add(filtros, 0, 1);
        contenido.Controls.Add(tarjetas, 0, 2);
        contenido.Controls.Add(tablas, 0, 3);
        Name = "ReportesControl";
        Size = new Size(1100, 700);
        MinimumSize = new Size(800, 500);
        BackColor = SystemColors.Control;
        Controls.Add(contenido);
        ResumeLayout(false);
        PerformLayout();
    }
}
