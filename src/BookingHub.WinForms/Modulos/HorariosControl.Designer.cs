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

    private void InitializeComponent()
    {
        _barbero = new ComboBox { Name = "_barbero", DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
        _semana = new DataGridView
        {
            Name = "_semana",
            Dock = DockStyle.Fill,
            ReadOnly = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            AutoGenerateColumns = false,
            SelectionMode = DataGridViewSelectionMode.CellSelect,
            MultiSelect = false,
            EditMode = DataGridViewEditMode.EditOnEnter,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false,
            BackgroundColor = SystemColors.Window
        };
        _semana.Columns.Add(new DataGridViewTextBoxColumn { Name = "Dia", HeaderText = "Día", ReadOnly = true });
        _semana.Columns.Add(new DataGridViewCheckBoxColumn { Name = "Trabaja", HeaderText = "Trabaja", FillWeight = 60 });
        _semana.Columns.Add(new DataGridViewTextBoxColumn { Name = "Entrada", HeaderText = "Entrada (HH:mm)" });
        _semana.Columns.Add(new DataGridViewTextBoxColumn { Name = "Salida", HeaderText = "Salida (HH:mm)" });
        _avisoSemana = new Label
        {
            Name = "_avisoSemana",
            AutoSize = true,
            ForeColor = SystemColors.GrayText,
            MaximumSize = new Size(460, 0),
            Padding = new Padding(0, 8, 0, 8)
        };
        _libres = new DataGridView
        {
            Name = "_libres",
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
        _libreBarbero = new ComboBox { Name = "_libreBarbero", DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
        _libreTipo = new ComboBox { Name = "_libreTipo", DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
        _desde = new DateTimePicker { Name = "_desde", Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Dock = DockStyle.Fill };
        _hasta = new DateTimePicker { Name = "_hasta", Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Dock = DockStyle.Fill };
        _diaCompleto = new CheckBox { Name = "_diaCompleto", Text = "Días completos", AutoSize = true, Checked = true };
        _descripcion = new TextBox { Name = "_descripcion", MaxLength = 500, Dock = DockStyle.Fill };
        _guardarSemana = new Button { Name = "_guardarSemana", Text = "Guardar horario", AutoSize = true, MinimumSize = new Size(0, 34), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point) };
        _porDefecto = new Button { Name = "_porDefecto", Text = "Usar horario por defecto", AutoSize = true, MinimumSize = new Size(0, 34) };
        _agregar = new Button { Name = "_agregar", Text = "Agregar día libre", AutoSize = true, MinimumSize = new Size(0, 34), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point) };
        _eliminar = new Button { Name = "_eliminar", Text = "Eliminar seleccionado", AutoSize = true, MinimumSize = new Size(0, 34) };

        filtroSemana = new FlowLayoutPanel { Name = "filtroSemana", Dock = DockStyle.Top, AutoSize = true, WrapContents = true, Padding = new Padding(8) };
        filtroSemana.Controls.Add(new Label { Text = "Barbero", AutoSize = true, Margin = new Padding(0, 9, 6, 4) });
        filtroSemana.Controls.Add(_barbero);
        accionesSemana = new FlowLayoutPanel { Name = "accionesSemana", Dock = DockStyle.Bottom, AutoSize = true, WrapContents = true, Padding = new Padding(8) };
        accionesSemana.Controls.Add(_guardarSemana);
        accionesSemana.Controls.Add(_porDefecto);
        panelSemana = new Panel { Name = "panelSemana", Dock = DockStyle.Fill, Padding = new Padding(0, 0, 8, 0) };
        panelSemana.Controls.Add(_semana);
        panelSemana.Controls.Add(accionesSemana);
        panelSemana.Controls.Add(_avisoSemana);
        _avisoSemana.Dock = DockStyle.Bottom;
        panelSemana.Controls.Add(filtroSemana);

        formularioLibre = new TableLayoutPanel
        {
            Name = "formularioLibre",
            ColumnCount = 2,
            RowCount = 6,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Top,
            Padding = new Padding(8)
        };
        formularioLibre.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        formularioLibre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        formularioLibre.Controls.Add(new Label { Text = "Barbero", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 12, 4) }, 0, 0);
        formularioLibre.Controls.Add(_libreBarbero, 1, 0);
        formularioLibre.Controls.Add(new Label { Text = "Tipo", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 12, 4) }, 0, 1);
        formularioLibre.Controls.Add(_libreTipo, 1, 1);
        formularioLibre.Controls.Add(new Label { AutoSize = true }, 0, 2);
        formularioLibre.Controls.Add(_diaCompleto, 1, 2);
        formularioLibre.Controls.Add(new Label { Text = "Desde", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 12, 4) }, 0, 3);
        formularioLibre.Controls.Add(_desde, 1, 3);
        formularioLibre.Controls.Add(new Label { Text = "Hasta", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 12, 4) }, 0, 4);
        formularioLibre.Controls.Add(_hasta, 1, 4);
        formularioLibre.Controls.Add(new Label { Text = "Motivo", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 12, 4) }, 0, 5);
        formularioLibre.Controls.Add(_descripcion, 1, 5);
        accionesLibres = new FlowLayoutPanel { Name = "accionesLibres", Dock = DockStyle.Top, AutoSize = true, WrapContents = true, Padding = new Padding(8) };
        accionesLibres.Controls.Add(_agregar);
        accionesLibres.Controls.Add(_eliminar);
        tituloLibres = new Label { Name = "tituloLibres", Text = "Días libres y cierres", AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point), Dock = DockStyle.Top, Padding = new Padding(8) };
        panelLibres = new Panel { Name = "panelLibres", Dock = DockStyle.Fill, Padding = new Padding(8, 0, 0, 0) };
        panelLibres.Controls.Add(_libres);
        panelLibres.Controls.Add(accionesLibres);
        panelLibres.Controls.Add(formularioLibre);
        panelLibres.Controls.Add(tituloLibres);

        columnas = new TableLayoutPanel { Name = "columnas", Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        columnas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        columnas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        columnas.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        columnas.Controls.Add(panelSemana, 0, 0);
        columnas.Controls.Add(panelLibres, 1, 0);
        contenido = new TableLayoutPanel { Name = "contenido", Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(16) };
        contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        contenido.Controls.Add(new Label { Text = "Horarios y días libres", AutoSize = true, Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point), Padding = new Padding(0, 0, 0, 10) }, 0, 0);
        contenido.Controls.Add(columnas, 0, 1);
        Controls.Add(contenido);
    }
}
