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

    private Label _etiquetaDisenador1 = null!;
    private Label _etiquetaDisenador2 = null!;
    private Label _etiquetaDisenador3 = null!;
    private Label _etiquetaDisenador4 = null!;
    private Label _etiquetaDisenador5 = null!;
    private Label _etiquetaDisenador6 = null!;
    private Label _etiquetaDisenador7 = null!;
    private Label _etiquetaDisenador8 = null!;
    private Label _etiquetaDisenador9 = null!;
    private Label _etiquetaDisenador10 = null!;
    private Label _etiquetaDisenador11 = null!;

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

        _email = new TextBox();
        _email.Name = "_email";
        _email.Dock = DockStyle.Fill;

        _telefono = new TextBox();
        _telefono.Name = "_telefono";
        _telefono.Dock = DockStyle.Fill;

        _rol = new ComboBox();
        _rol.Name = "_rol";
        _rol.DropDownStyle = ComboBoxStyle.DropDownList;
        _rol.Dock = DockStyle.Fill;

        _password = new TextBox();
        _password.Name = "_password";
        _password.UseSystemPasswordChar = true;
        _password.PlaceholderText = "Vacío = no cambiar";
        _password.Dock = DockStyle.Fill;

        _activo = new CheckBox();
        _activo.Name = "_activo";
        _activo.Text = "Activo";
        _activo.AutoSize = true;
        _activo.Checked = true;

        _apodo = new TextBox();
        _apodo.Name = "_apodo";
        _apodo.Dock = DockStyle.Fill;

        _cedula = new TextBox();
        _cedula.Name = "_cedula";
        _cedula.Dock = DockStyle.Fill;

        _comision = new NumericUpDown();
        _comision.Name = "_comision";
        _comision.Maximum = 100;
        _comision.DecimalPlaces = 0;
        _comision.Dock = DockStyle.Fill;

        _color = new Button();
        _color.Name = "_color";
        _color.Text = "Elegir color";
        _color.AutoSize = true;
        _color.MinimumSize = new Size(0, 34);

        _grupoBarbero = new GroupBox();
        _grupoBarbero.Name = "_grupoBarbero";
        _grupoBarbero.Text = "Datos de barbero";
        _grupoBarbero.AutoSize = true;
        _grupoBarbero.Padding = new Padding(10);
        _grupoBarbero.Dock = DockStyle.Top;

        _modo = new Label();
        _modo.Name = "_modo";
        _modo.AutoSize = true;
        _modo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        _modo.Padding = new Padding(12, 12, 0, 6);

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
        _color.Click += _color_Click;
        _nuevo.Click += _nuevo_Click;
        _guardar.Click += _guardar_Click;

        datosBarbero = new TableLayoutPanel();
        datosBarbero.Name = "datosBarbero";
        datosBarbero.ColumnCount = 2;
        datosBarbero.RowCount = 4;
        datosBarbero.AutoSize = true;
        datosBarbero.Dock = DockStyle.Top;
        datosBarbero.Padding = new Padding(8);

        datosBarbero.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        datosBarbero.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _etiquetaDisenador11 = new Label();
        _etiquetaDisenador11.Name = "_etiquetaDisenador11";
        _etiquetaDisenador11.Text = "Apodo";
        _etiquetaDisenador11.AutoSize = true;
        _etiquetaDisenador11.Anchor = AnchorStyles.Left;
        _etiquetaDisenador11.Margin = new Padding(0, 8, 12, 4);
        datosBarbero.Controls.Add(_etiquetaDisenador11, 0, 0);
        datosBarbero.Controls.Add(_apodo, 1, 0);
        _etiquetaDisenador10 = new Label();
        _etiquetaDisenador10.Name = "_etiquetaDisenador10";
        _etiquetaDisenador10.Text = "Cédula";
        _etiquetaDisenador10.AutoSize = true;
        _etiquetaDisenador10.Anchor = AnchorStyles.Left;
        _etiquetaDisenador10.Margin = new Padding(0, 8, 12, 4);
        datosBarbero.Controls.Add(_etiquetaDisenador10, 0, 1);
        datosBarbero.Controls.Add(_cedula, 1, 1);
        _etiquetaDisenador9 = new Label();
        _etiquetaDisenador9.Name = "_etiquetaDisenador9";
        _etiquetaDisenador9.Text = "Comisión (%)";
        _etiquetaDisenador9.AutoSize = true;
        _etiquetaDisenador9.Anchor = AnchorStyles.Left;
        _etiquetaDisenador9.Margin = new Padding(0, 8, 12, 4);
        datosBarbero.Controls.Add(_etiquetaDisenador9, 0, 2);
        datosBarbero.Controls.Add(_comision, 1, 2);
        _etiquetaDisenador8 = new Label();
        _etiquetaDisenador8.Name = "_etiquetaDisenador8";
        _etiquetaDisenador8.Text = "Color";
        _etiquetaDisenador8.AutoSize = true;
        _etiquetaDisenador8.Anchor = AnchorStyles.Left;
        _etiquetaDisenador8.Margin = new Padding(0, 8, 12, 4);
        datosBarbero.Controls.Add(_etiquetaDisenador8, 0, 3);
        datosBarbero.Controls.Add(_color, 1, 3);
        _grupoBarbero.Controls.Add(datosBarbero);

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
        _etiquetaDisenador6.Text = "Correo";
        _etiquetaDisenador6.AutoSize = true;
        _etiquetaDisenador6.Anchor = AnchorStyles.Left;
        _etiquetaDisenador6.Margin = new Padding(0, 8, 12, 4);
        formulario.Controls.Add(_etiquetaDisenador6, 0, 1);
        formulario.Controls.Add(_email, 1, 1);
        _etiquetaDisenador5 = new Label();
        _etiquetaDisenador5.Name = "_etiquetaDisenador5";
        _etiquetaDisenador5.Text = "Teléfono";
        _etiquetaDisenador5.AutoSize = true;
        _etiquetaDisenador5.Anchor = AnchorStyles.Left;
        _etiquetaDisenador5.Margin = new Padding(0, 8, 12, 4);
        formulario.Controls.Add(_etiquetaDisenador5, 0, 2);
        formulario.Controls.Add(_telefono, 1, 2);
        _etiquetaDisenador4 = new Label();
        _etiquetaDisenador4.Name = "_etiquetaDisenador4";
        _etiquetaDisenador4.Text = "Rol";
        _etiquetaDisenador4.AutoSize = true;
        _etiquetaDisenador4.Anchor = AnchorStyles.Left;
        _etiquetaDisenador4.Margin = new Padding(0, 8, 12, 4);
        formulario.Controls.Add(_etiquetaDisenador4, 0, 3);
        formulario.Controls.Add(_rol, 1, 3);
        _etiquetaDisenador3 = new Label();
        _etiquetaDisenador3.Name = "_etiquetaDisenador3";
        _etiquetaDisenador3.Text = "Contraseña";
        _etiquetaDisenador3.AutoSize = true;
        _etiquetaDisenador3.Anchor = AnchorStyles.Left;
        _etiquetaDisenador3.Margin = new Padding(0, 8, 12, 4);
        formulario.Controls.Add(_etiquetaDisenador3, 0, 4);
        formulario.Controls.Add(_password, 1, 4);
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

        panelFormulario = new Panel();
        panelFormulario.Name = "panelFormulario";
        panelFormulario.Dock = DockStyle.Fill;
        panelFormulario.AutoScroll = true;

        panelFormulario.Controls.Add(acciones);
        panelFormulario.Controls.Add(_grupoBarbero);
        panelFormulario.Controls.Add(formulario);
        panelFormulario.Controls.Add(_modo);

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
        _etiquetaDisenador1.Text = "Personal y usuarios del sistema";
        _etiquetaDisenador1.AutoSize = true;
        _etiquetaDisenador1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
        _etiquetaDisenador1.Padding = new Padding(0, 0, 0, 10);
        contenido.Controls.Add(_etiquetaDisenador1, 0, 0);
        contenido.Controls.Add(division, 0, 1);
        Name = "PersonalControl";
        Size = new Size(1100, 700);
        MinimumSize = new Size(800, 500);
        BackColor = SystemColors.Control;
        Controls.Add(contenido);
        ResumeLayout(false);
        PerformLayout();
    }
}
