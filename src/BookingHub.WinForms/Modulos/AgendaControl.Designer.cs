namespace BookingHub.WinForms.Modulos;

partial class AgendaControl
{
    private FlowLayoutPanel filtros = null!;
    private FlowLayoutPanel acciones = null!;
    private TableLayoutPanel contenido = null!;

    private DateTimePicker _fecha = null!;
    private ComboBox _barbero = null!;
    private ComboBox _estado = null!;
    private DataGridView _grilla = null!;
    private Label _resumen = null!;
    private Button _actualizar = null!;
    private Button _cambiarEstado = null!;
    private Button _nueva = null!;
    private Button _cobrar = null!;
    private Button _eliminar = null!;
    private Button _reprogramar = null!;

    private void InitializeComponent()
    {
        _fecha = new DateTimePicker { Name = "_fecha", Format = DateTimePickerFormat.Short, Width = 130 };
        _barbero = new ComboBox { Name = "_barbero", DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
        _estado = new ComboBox { Name = "_estado", DropDownStyle = ComboBoxStyle.DropDownList, Width = 160 };
        _grilla = new DataGridView
        {
            Name = "_grilla",
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false,
            BackgroundColor = SystemColors.Window
        };
        _resumen = new Label
        {
            Name = "_resumen",
            AutoSize = true,
            ForeColor = SystemColors.GrayText,
            Padding = new Padding(0, 8, 0, 0)
        };
        _actualizar = new Button { Name = "_actualizar", Text = "Actualizar", AutoSize = true, MinimumSize = new Size(0, 34) };
        _cambiarEstado = new Button { Name = "_cambiarEstado", Text = "Cambiar estado", AutoSize = true, MinimumSize = new Size(0, 34) };
        _nueva = new Button { Name = "_nueva", Text = "Nueva cita / walk-in", AutoSize = true, MinimumSize = new Size(0, 34) };
        _cobrar = new Button { Name = "_cobrar", Text = "Cobrar", AutoSize = true, MinimumSize = new Size(0, 34), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point) };
        _eliminar = new Button { Name = "_eliminar", Text = "Eliminar", AutoSize = true, MinimumSize = new Size(0, 34) };
        _reprogramar = new Button { Name = "_reprogramar", Text = "Reprogramar", AutoSize = true, MinimumSize = new Size(0, 34) };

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
        filtros.Controls.Add(new Label { Text = "Barbero", AutoSize = true, Margin = new Padding(0, 9, 6, 4) });
        filtros.Controls.Add(_barbero);
        filtros.Controls.Add(_actualizar);

        acciones = new FlowLayoutPanel
        {
            Name = "acciones",
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            Padding = new Padding(0, 4, 0, 4)
        };
        acciones.Controls.Add(_nueva);
        acciones.Controls.Add(_cobrar);
        acciones.Controls.Add(_reprogramar);
        acciones.Controls.Add(new Label { Text = "Estado", AutoSize = true, Margin = new Padding(0, 9, 6, 4) });
        acciones.Controls.Add(_estado);
        acciones.Controls.Add(_cambiarEstado);
        acciones.Controls.Add(_eliminar);

        contenido = new TableLayoutPanel
        {
            Name = "contenido",
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            Padding = new Padding(16)
        };
        contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        contenido.Controls.Add(new Label { Text = "Agenda del día", AutoSize = true, Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point), Padding = new Padding(0, 0, 0, 10) }, 0, 0);
        contenido.Controls.Add(filtros, 0, 1);
        contenido.Controls.Add(acciones, 0, 2);
        contenido.Controls.Add(_resumen, 0, 3);
        contenido.Controls.Add(_grilla, 0, 4);
        Controls.Add(contenido);
    }
}
