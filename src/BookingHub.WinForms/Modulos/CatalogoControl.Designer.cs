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

    private Label _etiquetaDisenador1 = null!;
    private Label _etiquetaDisenador2 = null!;
    private Label _etiquetaDisenador3 = null!;
    private Label _etiquetaDisenador4 = null!;
    private Label _etiquetaDisenador5 = null!;
    private Label _etiquetaDisenador6 = null!;
    private Label _etiquetaDisenador7 = null!;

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

        _nombre = new TextBox();
        _nombre.Name = "_nombre";
        _nombre.Dock = DockStyle.Fill;

        _descripcion = new TextBox();
        _descripcion.Name = "_descripcion";
        _descripcion.Multiline = true;
        _descripcion.Height = 60;
        _descripcion.Dock = DockStyle.Fill;

        _tipo = new ComboBox();
        _tipo.Name = "_tipo";
        _tipo.DropDownStyle = ComboBoxStyle.DropDownList;
        _tipo.Dock = DockStyle.Fill;

        _tipo.Items.AddRange(new object[] { "Servicio", "Producto" });
        _precio = new NumericUpDown();
        _precio.Name = "_precio";
        _precio.Maximum = 100000;
        _precio.DecimalPlaces = 2;
        _precio.ThousandsSeparator = true;
        _precio.Dock = DockStyle.Fill;

        _duracion = new NumericUpDown();
        _duracion.Name = "_duracion";
        _duracion.Maximum = 600;
        _duracion.Dock = DockStyle.Fill;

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

        _eliminar = new Button();
        _eliminar.Name = "_eliminar";
        _eliminar.Text = "Eliminar";
        _eliminar.AutoSize = true;
        _eliminar.MinimumSize = new Size(0, 34);
        _nuevo.Click += _nuevo_Click;
        _guardar.Click += _guardar_Click;
        _eliminar.Click += _eliminar_Click;

        formulario = new TableLayoutPanel();
        formulario.Name = "formulario";
        formulario.ColumnCount = 2;
        formulario.RowCount = 6;
        formulario.AutoSize = true;
        formulario.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        formulario.Dock = DockStyle.Top;
        formulario.Padding = new Padding(12);

        formulario.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        formulario.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _etiquetaDisenador7 = new Label();
        _etiquetaDisenador7.Name = "_etiquetaDisenador7";
        _etiquetaDisenador7.Text = "Nombre";
        _etiquetaDisenador7.AutoSize = true;
        _etiquetaDisenador7.Anchor = AnchorStyles.Left;
        _etiquetaDisenador7.Margin = new Padding(0, 8, 12, 4);
        formulario.Controls.Add(_etiquetaDisenador7, 0, 0);
        formulario.Controls.Add(_nombre, 1, 0);
        _etiquetaDisenador6 = new Label();
        _etiquetaDisenador6.Name = "_etiquetaDisenador6";
        _etiquetaDisenador6.Text = "Descripción";
        _etiquetaDisenador6.AutoSize = true;
        _etiquetaDisenador6.Anchor = AnchorStyles.Left;
        _etiquetaDisenador6.Margin = new Padding(0, 8, 12, 4);
        formulario.Controls.Add(_etiquetaDisenador6, 0, 1);
        formulario.Controls.Add(_descripcion, 1, 1);
        _etiquetaDisenador5 = new Label();
        _etiquetaDisenador5.Name = "_etiquetaDisenador5";
        _etiquetaDisenador5.Text = "Tipo";
        _etiquetaDisenador5.AutoSize = true;
        _etiquetaDisenador5.Anchor = AnchorStyles.Left;
        _etiquetaDisenador5.Margin = new Padding(0, 8, 12, 4);
        formulario.Controls.Add(_etiquetaDisenador5, 0, 2);
        formulario.Controls.Add(_tipo, 1, 2);
        _etiquetaDisenador4 = new Label();
        _etiquetaDisenador4.Name = "_etiquetaDisenador4";
        _etiquetaDisenador4.Text = "Precio";
        _etiquetaDisenador4.AutoSize = true;
        _etiquetaDisenador4.Anchor = AnchorStyles.Left;
        _etiquetaDisenador4.Margin = new Padding(0, 8, 12, 4);
        formulario.Controls.Add(_etiquetaDisenador4, 0, 3);
        formulario.Controls.Add(_precio, 1, 3);
        _etiquetaDisenador3 = new Label();
        _etiquetaDisenador3.Name = "_etiquetaDisenador3";
        _etiquetaDisenador3.Text = "Duración (min)";
        _etiquetaDisenador3.AutoSize = true;
        _etiquetaDisenador3.Anchor = AnchorStyles.Left;
        _etiquetaDisenador3.Margin = new Padding(0, 8, 12, 4);
        formulario.Controls.Add(_etiquetaDisenador3, 0, 4);
        formulario.Controls.Add(_duracion, 1, 4);
        _etiquetaDisenador2 = new Label();
        _etiquetaDisenador2.Name = "_etiquetaDisenador2";
        _etiquetaDisenador2.AutoSize = true;
        formulario.Controls.Add(_etiquetaDisenador2, 0, 5);
        formulario.Controls.Add(_activo, 1, 5);

        acciones = new FlowLayoutPanel();
        acciones.Name = "acciones";
        acciones.Dock = DockStyle.Top;
        acciones.AutoSize = true;
        acciones.Padding = new Padding(8);

        acciones.Controls.Add(_nuevo);
        acciones.Controls.Add(_guardar);
        acciones.Controls.Add(_eliminar);
        panelFormulario = new Panel();
        panelFormulario.Name = "panelFormulario";
        panelFormulario.Dock = DockStyle.Fill;
        panelFormulario.AutoScroll = true;

        panelFormulario.Controls.Add(acciones);
        panelFormulario.Controls.Add(formulario);
        panelFormulario.Controls.Add(_modo);
        _modo.Dock = DockStyle.Top;
        _modo.Padding = new Padding(12, 12, 0, 6);

        division = new TableLayoutPanel();
        division.Name = "division";
        division.Dock = DockStyle.Fill;
        division.ColumnCount = 2;
        division.RowCount = 1;

        division.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
        division.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        division.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        division.Controls.Add(_grilla, 0, 0);
        division.Controls.Add(panelFormulario, 1, 0);

        contenido = new TableLayoutPanel();
        contenido.Name = "contenido";
        contenido.Dock = DockStyle.Fill;
        contenido.ColumnCount = 1;
        contenido.RowCount = 2;
        contenido.Padding = new Padding(16);

        contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _etiquetaDisenador1 = new Label();
        _etiquetaDisenador1.Name = "_etiquetaDisenador1";
        _etiquetaDisenador1.Text = "Catálogo de servicios y productos";
        _etiquetaDisenador1.AutoSize = true;
        _etiquetaDisenador1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
        _etiquetaDisenador1.Padding = new Padding(0, 0, 0, 10);
        contenido.Controls.Add(_etiquetaDisenador1, 0, 0);
        contenido.Controls.Add(division, 0, 1);
        Name = "CatalogoControl";
        Size = new Size(1100, 700);
        MinimumSize = new Size(800, 500);
        BackColor = SystemColors.Control;
        Controls.Add(contenido);
        ResumeLayout(false);
        PerformLayout();
    }
}
