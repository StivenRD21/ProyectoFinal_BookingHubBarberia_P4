namespace BookingHub.WinForms.Formularios;

partial class FrmLogin
{
    private TextBox _email = null!;
    private TextBox _password = null!;
    private Button _entrar = null!;
    private Label _error = null!;
    private Panel _tarjeta = null!;
    private FlowLayoutPanel _contenido = null!;
    private PictureBox _logo = null!;
    private Label _nombre = null!;
    private Label _subtitulo = null!;
    private Label _correoEtiqueta = null!;
    private Label _claveEtiqueta = null!;

    private void InitializeComponent()
    {
        _email = new TextBox
        {
            Name = "_email",
            Width = 280,
            Margin = new Padding(0, 0, 0, 6)
        };
        _password = new TextBox
        {
            Name = "_password",
            Width = 280,
            UseSystemPasswordChar = true,
            Margin = new Padding(0, 0, 0, 6)
        };
        _entrar = new Button
        {
            Name = "_entrar",
            Text = "Entrar",
            AutoSize = false,
            Size = new Size(280, 40),
            Margin = new Padding(0, 16, 0, 0),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point)
        };

        _error = new Label
        {
            Name = "_error",
            AutoSize = true,
            ForeColor = Color.Firebrick,
            MaximumSize = new Size(320, 0),
            Margin = new Padding(0, 4, 0, 0)
        };

        _contenido = new FlowLayoutPanel
        {
            Name = "_contenido",
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            BackColor = SystemColors.Window
        };
        _logo = new PictureBox
        {
            Name = "_logo",
            SizeMode = PictureBoxSizeMode.Zoom,
            Size = new Size(56, 56),
            Anchor = AnchorStyles.None,
            Margin = new Padding(0, 0, 0, 14)
        };
        _nombre = new Label
        {
            Name = "_nombre",
            Text = "CerquilloApp",
            Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = SystemColors.ControlText,
            AutoSize = true,
            Anchor = AnchorStyles.None,
            Margin = Padding.Empty
        };
        _subtitulo = new Label
        {
            Name = "_subtitulo",
            Text = "Recepción y caja",
            ForeColor = SystemColors.GrayText,
            AutoSize = true,
            Anchor = AnchorStyles.None,
            Margin = new Padding(0, 2, 0, 22)
        };
        _correoEtiqueta = new Label
        {
            Name = "_correoEtiqueta",
            Text = "Correo",
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            ForeColor = SystemColors.GrayText,
            Margin = new Padding(0, 6, 0, 4)
        };
        _claveEtiqueta = new Label
        {
            Name = "_claveEtiqueta",
            Text = "Contraseña",
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            ForeColor = SystemColors.GrayText,
            Margin = new Padding(0, 6, 0, 4)
        };
        _contenido.Controls.Add(_logo);
        _contenido.Controls.Add(_nombre);
        _contenido.Controls.Add(_subtitulo);
        _contenido.Controls.Add(_correoEtiqueta);
        _contenido.Controls.Add(_email);
        _contenido.Controls.Add(_claveEtiqueta);
        _contenido.Controls.Add(_password);
        _contenido.Controls.Add(_error);
        _contenido.Controls.Add(_entrar);

        _tarjeta = new Panel
        {
            Name = "_tarjeta",
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(36, 32, 36, 32),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = SystemColors.Window
        };
        _tarjeta.Controls.Add(_contenido);

        SuspendLayout();
        Text = "CerquilloApp · Iniciar sesión";
        Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = SystemColors.Control;
        DoubleBuffered = true;
        AcceptButton = _entrar;
        Controls.Add(_tarjeta);
        ResumeLayout(false);
    }
}
