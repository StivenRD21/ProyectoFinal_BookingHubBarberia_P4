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

    private Label _etiquetaDisenador1 = null!;
    private Label _etiquetaDisenador2 = null!;
    private Label _etiquetaDisenador3 = null!;
    private Label _etiquetaDisenador4 = null!;
    private Label _etiquetaDisenador5 = null!;
    private Label _etiquetaDisenador6 = null!;

    private void InitializeComponent()
    {
        SuspendLayout();
        _grilla = new DataGridView();
        _grilla.Name = "_grilla";
        _grilla.Dock = DockStyle.Fill;
        _grilla.ReadOnly = true;
        _grilla.AllowUserToAddRows = false;
        _grilla.AllowUserToDeleteRows = false;
        _grilla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grilla.MultiSelect = false;
        _grilla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grilla.RowHeadersVisible = false;
        _grilla.BackgroundColor = SystemColors.Window;

        _historial = new DataGridView();
        _historial.Name = "_historial";
        _historial.Dock = DockStyle.Fill;
        _historial.ReadOnly = true;
        _historial.AllowUserToAddRows = false;
        _historial.AllowUserToDeleteRows = false;
        _historial.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _historial.MultiSelect = false;
        _historial.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _historial.RowHeadersVisible = false;
        _historial.BackgroundColor = SystemColors.Window;

        _buscar = new TextBox();
        _buscar.Name = "_buscar";
        _buscar.Width = 260;
        _buscar.PlaceholderText = "Buscar por nombre, teléfono o número";

        _inactivos = new CheckBox();
        _inactivos.Name = "_inactivos";
        _inactivos.Text = "Mostrar inactivos";
        _inactivos.AutoSize = true;

        _nombre = new TextBox();
        _nombre.Name = "_nombre";
        _nombre.MaxLength = 200;
        _nombre.Dock = DockStyle.Fill;

        _telefono = new TextBox();
        _telefono.Name = "_telefono";
        _telefono.MaxLength = 20;
        _telefono.Dock = DockStyle.Fill;

        _email = new TextBox();
        _email.Name = "_email";
        _email.MaxLength = 255;
        _email.Dock = DockStyle.Fill;

        _notas = new TextBox();
        _notas.Name = "_notas";
        _notas.Multiline = true;
        _notas.Height = 54;
        _notas.MaxLength = 500;
        _notas.Dock = DockStyle.Fill;

        _activo = new CheckBox();
        _activo.Name = "_activo";
        _activo.Text = "Activo";
        _activo.AutoSize = true;
        _activo.Checked = true;

        _modo = new Label();
        _modo.Name = "_modo";
        _modo.AutoSize = true;
        _modo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        _modo.Padding = new Padding(0, 0, 0, 6);

        _resumen = new Label();
        _resumen.Name = "_resumen";
        _resumen.AutoSize = true;
        _resumen.ForeColor = SystemColors.GrayText;
        _resumen.MaximumSize = new Size(440, 0);
        _resumen.Padding = new Padding(0, 0, 0, 6);

        _nuevo = new Button();
        _nuevo.Name = "_nuevo";
        _nuevo.Text = "Nuevo";
        _nuevo.AutoSize = true;
        _nuevo.MinimumSize = new Size(0, 34);

        _guardar = new Button();
        _guardar.Name = "_guardar";
        _guardar.Text = "Guardar";
        _guardar.AutoSize = true;
        _guardar.MinimumSize = new Size(0, 34);
        _guardar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        _nuevo.Click += _nuevo_Click;
        _guardar.Click += _guardar_Click;

        formulario = new TableLayoutPanel();
        formulario.Name = "formulario";
        formulario.ColumnCount = 2;
        formulario.RowCount = 5;
        formulario.AutoSize = true;
        formulario.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        formulario.Dock = DockStyle.Top;
        formulario.Padding = new Padding(12);

        formulario.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        formulario.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _etiquetaDisenador6 = new Label();
        _etiquetaDisenador6.Name = "_etiquetaDisenador6";
        _etiquetaDisenador6.Text = "Nombre";
        _etiquetaDisenador6.AutoSize = true;
        _etiquetaDisenador6.Anchor = AnchorStyles.Left;
        _etiquetaDisenador6.Margin = new Padding(0, 8, 12, 4);
        formulario.Controls.Add(_etiquetaDisenador6, 0, 0);
        formulario.Controls.Add(_nombre, 1, 0);
        _etiquetaDisenador5 = new Label();
        _etiquetaDisenador5.Name = "_etiquetaDisenador5";
        _etiquetaDisenador5.Text = "Teléfono";
        _etiquetaDisenador5.AutoSize = true;
        _etiquetaDisenador5.Anchor = AnchorStyles.Left;
        _etiquetaDisenador5.Margin = new Padding(0, 8, 12, 4);
        formulario.Controls.Add(_etiquetaDisenador5, 0, 1);
        formulario.Controls.Add(_telefono, 1, 1);
        _etiquetaDisenador4 = new Label();
        _etiquetaDisenador4.Name = "_etiquetaDisenador4";
        _etiquetaDisenador4.Text = "Correo";
        _etiquetaDisenador4.AutoSize = true;
        _etiquetaDisenador4.Anchor = AnchorStyles.Left;
        _etiquetaDisenador4.Margin = new Padding(0, 8, 12, 4);
        formulario.Controls.Add(_etiquetaDisenador4, 0, 2);
        formulario.Controls.Add(_email, 1, 2);
        _etiquetaDisenador3 = new Label();
        _etiquetaDisenador3.Name = "_etiquetaDisenador3";
        _etiquetaDisenador3.Text = "Notas";
        _etiquetaDisenador3.AutoSize = true;
        _etiquetaDisenador3.Anchor = AnchorStyles.Left;
        _etiquetaDisenador3.Margin = new Padding(0, 8, 12, 4);
        formulario.Controls.Add(_etiquetaDisenador3, 0, 3);
        formulario.Controls.Add(_notas, 1, 3);
        _etiquetaDisenador2 = new Label();
        _etiquetaDisenador2.Name = "_etiquetaDisenador2";
        _etiquetaDisenador2.AutoSize = true;
        formulario.Controls.Add(_etiquetaDisenador2, 0, 4);
        formulario.Controls.Add(_activo, 1, 4);

        acciones = new FlowLayoutPanel();
        acciones.Name = "acciones";
        acciones.Dock = DockStyle.Top;
        acciones.AutoSize = true;
        acciones.Padding = new Padding(8);

        acciones.Controls.Add(_nuevo);
        acciones.Controls.Add(_guardar);
        panelFormulario = new Panel();
        panelFormulario.Name = "panelFormulario";
        panelFormulario.Dock = DockStyle.Top;
        panelFormulario.AutoSize = true;
        panelFormulario.AutoScroll = false;
        panelFormulario.Padding = new Padding(0, 0, 0, 8);

        panelFormulario.Controls.Add(acciones);
        panelFormulario.Controls.Add(formulario);
        panelFormulario.Controls.Add(_modo);
        _modo.Dock = DockStyle.Top;
        _modo.Padding = new Padding(12, 12, 0, 6);

        tituloHistorial = new Label();
        tituloHistorial.Name = "tituloHistorial";
        tituloHistorial.Text = "Historial de citas";
        tituloHistorial.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        tituloHistorial.AutoSize = true;
        tituloHistorial.Dock = DockStyle.Top;
        tituloHistorial.Padding = new Padding(0, 12, 0, 6);

        panelDerecho = new TableLayoutPanel();
        panelDerecho.Name = "panelDerecho";
        panelDerecho.Dock = DockStyle.Fill;
        panelDerecho.ColumnCount = 1;
        panelDerecho.RowCount = 4;
        panelDerecho.Padding = new Padding(12, 0, 0, 0);

        panelDerecho.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        panelDerecho.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panelDerecho.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panelDerecho.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panelDerecho.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        panelDerecho.Controls.Add(panelFormulario, 0, 0);
        panelDerecho.Controls.Add(tituloHistorial, 0, 1);
        panelDerecho.Controls.Add(_resumen, 0, 2);
        panelDerecho.Controls.Add(_historial, 0, 3);

        busqueda = new FlowLayoutPanel();
        busqueda.Name = "busqueda";
        busqueda.Dock = DockStyle.Fill;
        busqueda.AutoSize = true;
        busqueda.Padding = new Padding(0, 4, 0, 8);
        busqueda.WrapContents = true;

        busqueda.Controls.Add(_buscar);
        busqueda.Controls.Add(_inactivos);
        division = new TableLayoutPanel();
        division.Name = "division";
        division.Dock = DockStyle.Fill;
        division.ColumnCount = 2;
        division.RowCount = 1;

        division.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        division.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        division.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        division.Controls.Add(_grilla, 0, 0);
        division.Controls.Add(panelDerecho, 1, 0);

        contenido = new TableLayoutPanel();
        contenido.Name = "contenido";
        contenido.Dock = DockStyle.Fill;
        contenido.ColumnCount = 1;
        contenido.RowCount = 3;
        contenido.Padding = new Padding(16);

        contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _etiquetaDisenador1 = new Label();
        _etiquetaDisenador1.Name = "_etiquetaDisenador1";
        _etiquetaDisenador1.Text = "Clientes";
        _etiquetaDisenador1.AutoSize = true;
        _etiquetaDisenador1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
        _etiquetaDisenador1.Padding = new Padding(0, 0, 0, 10);
        contenido.Controls.Add(_etiquetaDisenador1, 0, 0);
        contenido.Controls.Add(busqueda, 0, 1);
        contenido.Controls.Add(division, 0, 2);
        Name = "ClientesControl";
        Size = new Size(1100, 700);
        MinimumSize = new Size(800, 500);
        BackColor = SystemColors.Control;
        Controls.Add(contenido);
        ResumeLayout(false);
        PerformLayout();
    }
}
