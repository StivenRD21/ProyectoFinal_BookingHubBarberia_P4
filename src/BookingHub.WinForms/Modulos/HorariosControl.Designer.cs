namespace BookingHub.WinForms.Modulos;

partial class HorariosControl
{
    private FlowLayoutPanel filtroSemana = null!;
    private FlowLayoutPanel accionesSemana = null!;
    private Panel panelSemana = null!;
    private TableLayoutPanel formularioLibre = null!;
    private FlowLayoutPanel accionesLibres = null!;
    private Label tituloLibres = null!;
    private Panel panelLibres = null!;
    private TableLayoutPanel columnas = null!;
    private TableLayoutPanel contenido = null!;

    private ComboBox _barbero = null!;
    private DataGridView _semana = null!;
    private Label _avisoSemana = null!;
    private DataGridView _libres = null!;
    private ComboBox _libreBarbero = null!;
    private ComboBox _libreTipo = null!;
    private DateTimePicker _desde = null!;
    private DateTimePicker _hasta = null!;
    private CheckBox _diaCompleto = null!;
    private TextBox _descripcion = null!;
    private Button _guardarSemana = null!;
    private Button _porDefecto = null!;
    private Button _agregar = null!;
    private Button _eliminar = null!;

    private Label _etiquetaDisenador1 = null!;
    private Label _etiquetaDisenador2 = null!;
    private Label _etiquetaDisenador3 = null!;
    private Label _etiquetaDisenador4 = null!;
    private Label _etiquetaDisenador5 = null!;
    private Label _etiquetaDisenador6 = null!;
    private Label _etiquetaDisenador7 = null!;
    private Label _etiquetaDisenador8 = null!;
    private DataGridViewTextBoxColumn _columnaDia = null!;
    private DataGridViewCheckBoxColumn _columnaTrabaja = null!;
    private DataGridViewTextBoxColumn _columnaEntrada = null!;
    private DataGridViewTextBoxColumn _columnaSalida = null!;

    private void InitializeComponent()
    {
        SuspendLayout();
        _barbero = new ComboBox();
        _barbero.Name = "_barbero";
        _barbero.DropDownStyle = ComboBoxStyle.DropDownList;
        _barbero.Width = 260;

        _semana = new DataGridView();
        _semana.Name = "_semana";
        _semana.Dock = DockStyle.Fill;
        _semana.ReadOnly = false;
        _semana.AllowUserToAddRows = false;
        _semana.AllowUserToDeleteRows = false;
        _semana.AllowUserToResizeRows = false;
        _semana.AutoGenerateColumns = false;
        _semana.SelectionMode = DataGridViewSelectionMode.CellSelect;
        _semana.MultiSelect = false;
        _semana.EditMode = DataGridViewEditMode.EditOnEnter;
        _semana.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _semana.RowHeadersVisible = false;
        _semana.BackgroundColor = SystemColors.Window;

        _columnaDia = new DataGridViewTextBoxColumn();
        _columnaDia.Name = "Dia";
        _columnaDia.HeaderText = "Día";
        _columnaDia.ReadOnly = true;
        _semana.Columns.Add(_columnaDia);
        _columnaTrabaja = new DataGridViewCheckBoxColumn();
        _columnaTrabaja.Name = "Trabaja";
        _columnaTrabaja.HeaderText = "Trabaja";
        _columnaTrabaja.FillWeight = 60;
        _semana.Columns.Add(_columnaTrabaja);
        _columnaEntrada = new DataGridViewTextBoxColumn();
        _columnaEntrada.Name = "Entrada";
        _columnaEntrada.HeaderText = "Entrada (HH:mm)";
        _semana.Columns.Add(_columnaEntrada);
        _columnaSalida = new DataGridViewTextBoxColumn();
        _columnaSalida.Name = "Salida";
        _columnaSalida.HeaderText = "Salida (HH:mm)";
        _semana.Columns.Add(_columnaSalida);
        _avisoSemana = new Label();
        _avisoSemana.Name = "_avisoSemana";
        _avisoSemana.AutoSize = true;
        _avisoSemana.ForeColor = SystemColors.GrayText;
        _avisoSemana.MaximumSize = new Size(460, 0);
        _avisoSemana.Padding = new Padding(0, 8, 0, 8);

        _libres = new DataGridView();
        _libres.Name = "_libres";
        _libres.Dock = DockStyle.Fill;
        _libres.ReadOnly = true;
        _libres.AllowUserToAddRows = false;
        _libres.AllowUserToDeleteRows = false;
        _libres.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _libres.MultiSelect = false;
        _libres.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _libres.RowHeadersVisible = false;
        _libres.BackgroundColor = SystemColors.Window;

        _libreBarbero = new ComboBox();
        _libreBarbero.Name = "_libreBarbero";
        _libreBarbero.DropDownStyle = ComboBoxStyle.DropDownList;
        _libreBarbero.Dock = DockStyle.Fill;

        _libreTipo = new ComboBox();
        _libreTipo.Name = "_libreTipo";
        _libreTipo.DropDownStyle = ComboBoxStyle.DropDownList;
        _libreTipo.Dock = DockStyle.Fill;

        _desde = new DateTimePicker();
        _desde.Name = "_desde";
        _desde.Format = DateTimePickerFormat.Custom;
        _desde.CustomFormat = "dd/MM/yyyy";
        _desde.Dock = DockStyle.Fill;

        _hasta = new DateTimePicker();
        _hasta.Name = "_hasta";
        _hasta.Format = DateTimePickerFormat.Custom;
        _hasta.CustomFormat = "dd/MM/yyyy";
        _hasta.Dock = DockStyle.Fill;

        _diaCompleto = new CheckBox();
        _diaCompleto.Name = "_diaCompleto";
        _diaCompleto.Text = "Días completos";
        _diaCompleto.AutoSize = true;
        _diaCompleto.Checked = true;

        _descripcion = new TextBox();
        _descripcion.Name = "_descripcion";
        _descripcion.MaxLength = 500;
        _descripcion.Dock = DockStyle.Fill;

        _guardarSemana = new Button();
        _guardarSemana.Name = "_guardarSemana";
        _guardarSemana.Text = "Guardar horario";
        _guardarSemana.AutoSize = true;
        _guardarSemana.MinimumSize = new Size(0, 34);
        _guardarSemana.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);

        _porDefecto = new Button();
        _porDefecto.Name = "_porDefecto";
        _porDefecto.Text = "Usar horario por defecto";
        _porDefecto.AutoSize = true;
        _porDefecto.MinimumSize = new Size(0, 34);

        _agregar = new Button();
        _agregar.Name = "_agregar";
        _agregar.Text = "Agregar día libre";
        _agregar.AutoSize = true;
        _agregar.MinimumSize = new Size(0, 34);
        _agregar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);

        _eliminar = new Button();
        _eliminar.Name = "_eliminar";
        _eliminar.Text = "Eliminar seleccionado";
        _eliminar.AutoSize = true;
        _eliminar.MinimumSize = new Size(0, 34);
        _guardarSemana.Click += _guardarSemana_Click;
        _porDefecto.Click += _porDefecto_Click;
        _agregar.Click += _agregar_Click;
        _eliminar.Click += _eliminar_Click;

        filtroSemana = new FlowLayoutPanel();
        filtroSemana.Name = "filtroSemana";
        filtroSemana.Dock = DockStyle.Top;
        filtroSemana.AutoSize = true;
        filtroSemana.WrapContents = true;
        filtroSemana.Padding = new Padding(8);

        _etiquetaDisenador8 = new Label();
        _etiquetaDisenador8.Name = "_etiquetaDisenador8";
        _etiquetaDisenador8.Text = "Barbero";
        _etiquetaDisenador8.AutoSize = true;
        _etiquetaDisenador8.Margin = new Padding(0, 9, 6, 4);
        filtroSemana.Controls.Add(_etiquetaDisenador8);
        filtroSemana.Controls.Add(_barbero);
        accionesSemana = new FlowLayoutPanel();
        accionesSemana.Name = "accionesSemana";
        accionesSemana.Dock = DockStyle.Bottom;
        accionesSemana.AutoSize = true;
        accionesSemana.WrapContents = true;
        accionesSemana.Padding = new Padding(8);

        accionesSemana.Controls.Add(_guardarSemana);
        accionesSemana.Controls.Add(_porDefecto);
        panelSemana = new Panel();
        panelSemana.Name = "panelSemana";
        panelSemana.Dock = DockStyle.Fill;
        panelSemana.Padding = new Padding(0, 0, 8, 0);

        panelSemana.Controls.Add(_semana);
        panelSemana.Controls.Add(accionesSemana);
        panelSemana.Controls.Add(_avisoSemana);
        _avisoSemana.Dock = DockStyle.Bottom;
        panelSemana.Controls.Add(filtroSemana);

        formularioLibre = new TableLayoutPanel();
        formularioLibre.Name = "formularioLibre";
        formularioLibre.ColumnCount = 2;
        formularioLibre.RowCount = 6;
        formularioLibre.AutoSize = true;
        formularioLibre.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        formularioLibre.Dock = DockStyle.Top;
        formularioLibre.Padding = new Padding(8);

        formularioLibre.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        formularioLibre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _etiquetaDisenador7 = new Label();
        _etiquetaDisenador7.Name = "_etiquetaDisenador7";
        _etiquetaDisenador7.Text = "Barbero";
        _etiquetaDisenador7.AutoSize = true;
        _etiquetaDisenador7.Anchor = AnchorStyles.Left;
        _etiquetaDisenador7.Margin = new Padding(0, 8, 12, 4);
        formularioLibre.Controls.Add(_etiquetaDisenador7, 0, 0);
        formularioLibre.Controls.Add(_libreBarbero, 1, 0);
        _etiquetaDisenador6 = new Label();
        _etiquetaDisenador6.Name = "_etiquetaDisenador6";
        _etiquetaDisenador6.Text = "Tipo";
        _etiquetaDisenador6.AutoSize = true;
        _etiquetaDisenador6.Anchor = AnchorStyles.Left;
        _etiquetaDisenador6.Margin = new Padding(0, 8, 12, 4);
        formularioLibre.Controls.Add(_etiquetaDisenador6, 0, 1);
        formularioLibre.Controls.Add(_libreTipo, 1, 1);
        _etiquetaDisenador5 = new Label();
        _etiquetaDisenador5.Name = "_etiquetaDisenador5";
        _etiquetaDisenador5.AutoSize = true;
        formularioLibre.Controls.Add(_etiquetaDisenador5, 0, 2);
        formularioLibre.Controls.Add(_diaCompleto, 1, 2);
        _etiquetaDisenador4 = new Label();
        _etiquetaDisenador4.Name = "_etiquetaDisenador4";
        _etiquetaDisenador4.Text = "Desde";
        _etiquetaDisenador4.AutoSize = true;
        _etiquetaDisenador4.Anchor = AnchorStyles.Left;
        _etiquetaDisenador4.Margin = new Padding(0, 8, 12, 4);
        formularioLibre.Controls.Add(_etiquetaDisenador4, 0, 3);
        formularioLibre.Controls.Add(_desde, 1, 3);
        _etiquetaDisenador3 = new Label();
        _etiquetaDisenador3.Name = "_etiquetaDisenador3";
        _etiquetaDisenador3.Text = "Hasta";
        _etiquetaDisenador3.AutoSize = true;
        _etiquetaDisenador3.Anchor = AnchorStyles.Left;
        _etiquetaDisenador3.Margin = new Padding(0, 8, 12, 4);
        formularioLibre.Controls.Add(_etiquetaDisenador3, 0, 4);
        formularioLibre.Controls.Add(_hasta, 1, 4);
        _etiquetaDisenador2 = new Label();
        _etiquetaDisenador2.Name = "_etiquetaDisenador2";
        _etiquetaDisenador2.Text = "Motivo";
        _etiquetaDisenador2.AutoSize = true;
        _etiquetaDisenador2.Anchor = AnchorStyles.Left;
        _etiquetaDisenador2.Margin = new Padding(0, 8, 12, 4);
        formularioLibre.Controls.Add(_etiquetaDisenador2, 0, 5);
        formularioLibre.Controls.Add(_descripcion, 1, 5);
        accionesLibres = new FlowLayoutPanel();
        accionesLibres.Name = "accionesLibres";
        accionesLibres.Dock = DockStyle.Top;
        accionesLibres.AutoSize = true;
        accionesLibres.WrapContents = true;
        accionesLibres.Padding = new Padding(8);

        accionesLibres.Controls.Add(_agregar);
        accionesLibres.Controls.Add(_eliminar);
        tituloLibres = new Label();
        tituloLibres.Name = "tituloLibres";
        tituloLibres.Text = "Días libres y cierres";
        tituloLibres.AutoSize = true;
        tituloLibres.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        tituloLibres.Dock = DockStyle.Top;
        tituloLibres.Padding = new Padding(8);

        panelLibres = new Panel();
        panelLibres.Name = "panelLibres";
        panelLibres.Dock = DockStyle.Fill;
        panelLibres.Padding = new Padding(8, 0, 0, 0);

        panelLibres.Controls.Add(_libres);
        panelLibres.Controls.Add(accionesLibres);
        panelLibres.Controls.Add(formularioLibre);
        panelLibres.Controls.Add(tituloLibres);

        columnas = new TableLayoutPanel();
        columnas.Name = "columnas";
        columnas.Dock = DockStyle.Fill;
        columnas.ColumnCount = 2;
        columnas.RowCount = 1;

        columnas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        columnas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        columnas.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        columnas.Controls.Add(panelSemana, 0, 0);
        columnas.Controls.Add(panelLibres, 1, 0);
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
        _etiquetaDisenador1.Text = "Horarios y días libres";
        _etiquetaDisenador1.AutoSize = true;
        _etiquetaDisenador1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
        _etiquetaDisenador1.Padding = new Padding(0, 0, 0, 10);
        contenido.Controls.Add(_etiquetaDisenador1, 0, 0);
        contenido.Controls.Add(columnas, 0, 1);
        Name = "HorariosControl";
        Size = new Size(1100, 700);
        MinimumSize = new Size(800, 500);
        BackColor = SystemColors.Control;
        Controls.Add(contenido);
        ResumeLayout(false);
        PerformLayout();
    }
}
