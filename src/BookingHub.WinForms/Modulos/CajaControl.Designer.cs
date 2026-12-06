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

    private Label _etiquetaDisenador1 = null!;
    private Label _etiquetaDisenador2 = null!;

    private void InitializeComponent()
    {
        SuspendLayout();
        _fecha = new DateTimePicker();
        _fecha.Name = "_fecha";
        _fecha.Format = DateTimePickerFormat.Short;
        _fecha.Width = 130;

        _pagos = new DataGridView();
        _pagos.Name = "_pagos";
        _pagos.Dock = DockStyle.Fill;
        _pagos.ReadOnly = true;
        _pagos.AllowUserToAddRows = false;
        _pagos.AllowUserToDeleteRows = false;
        _pagos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _pagos.MultiSelect = false;
        _pagos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _pagos.RowHeadersVisible = false;
        _pagos.BackgroundColor = SystemColors.Window;

        _porMetodo = new DataGridView();
        _porMetodo.Name = "_porMetodo";
        _porMetodo.Dock = DockStyle.Fill;
        _porMetodo.ReadOnly = true;
        _porMetodo.AllowUserToAddRows = false;
        _porMetodo.AllowUserToDeleteRows = false;
        _porMetodo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _porMetodo.MultiSelect = false;
        _porMetodo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _porMetodo.RowHeadersVisible = false;
        _porMetodo.BackgroundColor = SystemColors.Window;

        _totales = new Label();
        _totales.Name = "_totales";
        _totales.AutoSize = true;
        _totales.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        _totales.Padding = new Padding(0, 8, 0, 8);

        _cargar = new Button();
        _cargar.Name = "_cargar";
        _cargar.Text = "Cargar";
        _cargar.AutoSize = true;
        _cargar.MinimumSize = new Size(0, 34);

        _imprimir = new Button();
        _imprimir.Name = "_imprimir";
        _imprimir.Text = "Imprimir cierre de caja";
        _imprimir.AutoSize = true;
        _imprimir.MinimumSize = new Size(0, 34);
        _imprimir.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);

        _anular = new Button();
        _anular.Name = "_anular";
        _anular.Text = "Anular cobro";
        _anular.AutoSize = true;
        _anular.MinimumSize = new Size(0, 34);

        _exportar = new Button();
        _exportar.Name = "_exportar";
        _exportar.Text = "Exportar a Excel";
        _exportar.AutoSize = true;
        _exportar.MinimumSize = new Size(0, 34);
        _cargar.Click += _cargar_Click;
        _imprimir.Click += _imprimir_Click;
        _anular.Click += _anular_Click;
        _exportar.Click += _exportar_Click;

        filtros = new FlowLayoutPanel();
        filtros.Name = "filtros";
        filtros.Dock = DockStyle.Fill;
        filtros.AutoSize = true;
        filtros.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        filtros.WrapContents = true;
        filtros.Padding = new Padding(0, 4, 0, 4);

        _etiquetaDisenador2 = new Label();
        _etiquetaDisenador2.Name = "_etiquetaDisenador2";
        _etiquetaDisenador2.Text = "Fecha";
        _etiquetaDisenador2.AutoSize = true;
        _etiquetaDisenador2.Margin = new Padding(0, 9, 6, 4);
        filtros.Controls.Add(_etiquetaDisenador2);
        filtros.Controls.Add(_fecha);
        filtros.Controls.Add(_cargar);
        filtros.Controls.Add(_imprimir);
        filtros.Controls.Add(_anular);
        filtros.Controls.Add(_exportar);

        division = new TableLayoutPanel();
        division.Name = "division";
        division.Dock = DockStyle.Fill;
        division.ColumnCount = 2;
        division.RowCount = 1;

        division.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
        division.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        division.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        division.Controls.Add(_pagos, 0, 0);
        division.Controls.Add(_porMetodo, 1, 0);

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
        _etiquetaDisenador1.Text = "Caja y cierre del día";
        _etiquetaDisenador1.AutoSize = true;
        _etiquetaDisenador1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
        _etiquetaDisenador1.Padding = new Padding(0, 0, 0, 10);
        contenido.Controls.Add(_etiquetaDisenador1, 0, 0);
        contenido.Controls.Add(filtros, 0, 1);
        contenido.Controls.Add(_totales, 0, 2);
        contenido.Controls.Add(division, 0, 3);
        Name = "CajaControl";
        Size = new Size(1100, 700);
        MinimumSize = new Size(800, 500);
        BackColor = SystemColors.Control;
        Controls.Add(contenido);
        ResumeLayout(false);
        PerformLayout();
    }
}
