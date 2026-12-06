using BookingHub.WinForms.Infraestructura;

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

    private void InitializeComponent()
    {
        _contenido = new Panel
        {
            Name = "_contenido",
            Dock = DockStyle.Fill,
            Padding = new Padding(32, 24, 32, 24),
            BackColor = SystemColors.Control
        };
        _menu = new FlowLayoutPanel
        {
            Name = "_menu",
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        _logo = Ui.Logo(30);
        _logo.Name = "_logo";
        _logo.Location = new Point(28, 17);
        _marca = new Label
        {
            Name = "_marca",
            Text = Ui.Marca,
            Font = Ui.Destacado,
            ForeColor = Ui.Tinta,
            AutoSize = true,
            Location = new Point(66, 20)
        };
        _usuario = new Label
        {
            Name = "_usuario",
            ForeColor = Ui.TextoSuave,
            AutoSize = true
        };
        _cerrarSesion = Ui.Enlace("Cerrar sesión");
        _cerrarSesion.Name = "_cerrarSesion";
        _encabezado = new Panel
        {
            Name = "_encabezado",
            Dock = DockStyle.Top,
            Height = AltoEncabezado,
            BackColor = SystemColors.Control
        };
        _encabezado.Controls.AddRange(_logo, _marca, _menu, _usuario, _cerrarSesion);
        _linea = new Panel
        {
            Name = "_linea",
            Dock = DockStyle.Top,
            Height = 2,
            BackColor = SystemColors.ControlDark
        };

        SuspendLayout();
        Text = $"{Ui.Marca} · Recepción y caja";
        Icon = Ui.Icono();
        Font = Ui.Fuente;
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
