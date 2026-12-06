namespace BookingHub.WinForms.Formularios;

partial class FrmCobro
{
    private FlowLayoutPanel productos = null!;
    private FlowLayoutPanel pago = null!;
    private FlowLayoutPanel totales = null!;
    private TableLayoutPanel contenido = null!;

    private DataGridView _grilla = null!;
    private ComboBox _item = null!;
    private NumericUpDown _cantidad = null!;
    private NumericUpDown _descuento = null!;
    private ComboBox _metodo = null!;
    private NumericUpDown _propina = null!;
    private TextBox _referencia = null!;
    private Label _total = null!;
    private Label _itbis = null!;
    private Button _cobrar = null!;
    private Button _agregar = null!;
    private Button _quitar = null!;
    private Button _cancelar = null!;
    private Label _encabezado = null!;

    private void InitializeComponent()
    {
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
        _item = new ComboBox { Name = "_item", DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
        _cantidad = new NumericUpDown { Name = "_cantidad", Maximum = 99, Minimum = 1, Value = 1, Width = 70 };
        _descuento = new NumericUpDown { Name = "_descuento", Maximum = 100000, ThousandsSeparator = true, Width = 100 };
        _metodo = new ComboBox { Name = "_metodo", DropDownStyle = ComboBoxStyle.DropDownList, Width = 160 };
        _propina = new NumericUpDown { Name = "_propina", Maximum = 100000, ThousandsSeparator = true, Width = 100 };
        _referencia = new TextBox { Name = "_referencia", Width = 200 };
        _total = new Label
        {
            Name = "_total",
            AutoSize = true,
            Text = "Total: RD$0.00",
            Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point),
            Margin = new Padding(0, 8, 20, 4)
        };
        _itbis = new Label
        {
            Name = "_itbis",
            AutoSize = true,
            Text = "Incluye ITBIS (18 %): RD$0.00",
            ForeColor = SystemColors.GrayText,
            Margin = new Padding(0, 8, 20, 4)
        };
        _cobrar = new Button
        {
            Name = "_cobrar",
            Text = "Cobrar y emitir recibo",
            AutoSize = true,
            MinimumSize = new Size(0, 34),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point)
        };
        _agregar = new Button { Name = "_agregar", Text = "Agregar", AutoSize = true, MinimumSize = new Size(0, 34) };
        _quitar = new Button { Name = "_quitar", Text = "Quitar seleccionado", AutoSize = true, MinimumSize = new Size(0, 34) };
        _cancelar = new Button { Name = "_cancelar", Text = "Cancelar", AutoSize = true, MinimumSize = new Size(0, 34), DialogResult = DialogResult.Cancel };
        _encabezado = new Label
        {
            Name = "_encabezado",
            Text = "Detalle de la cita",
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
            Dock = DockStyle.Fill,
            Padding = new Padding(0, 0, 0, 8)
        };

        productos = new FlowLayoutPanel
        {
            Name = "productos",
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            Padding = new Padding(0, 4, 0, 4)
        };
        productos.Controls.Add(new Label { Text = "Servicio o producto", AutoSize = true, Margin = new Padding(0, 9, 6, 4) });
        productos.Controls.Add(_item);
        productos.Controls.Add(new Label { Text = "Cantidad", AutoSize = true, Margin = new Padding(0, 9, 6, 4) });
        productos.Controls.Add(_cantidad);
        productos.Controls.Add(new Label { Text = "Descuento", AutoSize = true, Margin = new Padding(0, 9, 6, 4) });
        productos.Controls.Add(_descuento);
        productos.Controls.Add(_agregar);
        productos.Controls.Add(_quitar);

        pago = new FlowLayoutPanel
        {
            Name = "pago",
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            Padding = new Padding(0, 4, 0, 4)
        };
        pago.Controls.Add(new Label { Text = "Método de pago", AutoSize = true, Margin = new Padding(0, 9, 6, 4) });
        pago.Controls.Add(_metodo);
        pago.Controls.Add(new Label { Text = "Propina", AutoSize = true, Margin = new Padding(0, 9, 6, 4) });
        pago.Controls.Add(_propina);
        pago.Controls.Add(new Label { Text = "Referencia", AutoSize = true, Margin = new Padding(0, 9, 6, 4) });
        pago.Controls.Add(_referencia);

        totales = new FlowLayoutPanel
        {
            Name = "totales",
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(0, 4, 0, 4)
        };
        totales.Controls.Add(_total);
        totales.Controls.Add(_itbis);
        totales.Controls.Add(_cobrar);
        totales.Controls.Add(_cancelar);

        contenido = new TableLayoutPanel
        {
            Name = "contenido",
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            Padding = new Padding(20)
        };
        contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.Controls.Add(_encabezado, 0, 0);
        contenido.Controls.Add(productos, 0, 1);
        contenido.Controls.Add(_grilla, 0, 2);
        contenido.Controls.Add(pago, 0, 3);
        contenido.Controls.Add(totales, 0, 4);

        SuspendLayout();
        Text = "Cobrar cita";
        Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(820, 640);
        MinimumSize = new Size(700, 560);
        BackColor = SystemColors.Window;
        CancelButton = _cancelar;
        Controls.Add(contenido);
        ResumeLayout(false);
    }
}
