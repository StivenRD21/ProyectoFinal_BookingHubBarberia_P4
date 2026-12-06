namespace BookingHub.WinForms.Formularios;

partial class FrmPrincipal
{
    private Panel _contenido = null!;
    private FlowLayoutPanel _menu = null!;
    private Panel _encabezado = null!;
    private PictureBox _logo = null!;
    private Label _marca = null!;
    private Label _usuario = null!;
    private Button _cerrarSesion = null!;
    private Panel _linea = null!;
    private Label _vistaPrevia = null!;

    private void InitializeComponent()
    {
        _contenido = new Panel
        {
            Name = "_contenido",
            Dock = DockStyle.Fill,
            Padding = new Padding(32, 24, 32, 24),
            BackColor = SystemColors.Control
        };
        _vistaPrevia = new Label();
        _vistaPrevia.Name = "_vistaPrevia";
        _vistaPrevia.Text = "Los módulos aparecen aquí después de iniciar sesión.";
        _vistaPrevia.AutoSize = true;
        _vistaPrevia.ForeColor = SystemColors.GrayText;
        _vistaPrevia.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
        _vistaPrevia.Location = new Point(32, 32);
        _contenido.Controls.Add(_vistaPrevia);
        _menu = new FlowLayoutPanel
        {
            Name = "_menu",
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        _logo = new PictureBox
        {
            Name = "_logo",
            SizeMode = PictureBoxSizeMode.Zoom,
            Size = new Size(30, 30),
            Location = new Point(28, 17)
        };
        _marca = new Label
        {
            Name = "_marca",
            Text = "CerquilloApp",
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
            AutoSize = true,
            Location = new Point(66, 20)
        };
        _usuario = new Label
        {
            Name = "_usuario",
            ForeColor = SystemColors.GrayText,
            AutoSize = true
        };
        _cerrarSesion = new Button
        {
            Name = "_cerrarSesion",
            Text = "Cerrar sesión",
            AutoSize = true,
            FlatStyle = FlatStyle.Standard
        };
        _encabezado = new Panel
        {
            Name = "_encabezado",
            Dock = DockStyle.Top,
            Height = AltoEncabezado,
            BackColor = SystemColors.Control
        };
        _encabezado.Controls.AddRange(new Control[] { _logo, _marca, _menu, _usuario, _cerrarSesion });
        _linea = new Panel
        {
            Name = "_linea",
            Dock = DockStyle.Top,
            Height = 2,
            BackColor = SystemColors.ControlDark
        };

        SuspendLayout();
        Text = "CerquilloApp · Recepción y caja";
        Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1200, 780);
        MinimumSize = new Size(960, 620);
        BackColor = SystemColors.Control;
        DoubleBuffered = true;
        Controls.Add(_contenido);
        Controls.Add(_linea);
        Controls.Add(_encabezado);
        ResumeLayout(false);
    }
}
