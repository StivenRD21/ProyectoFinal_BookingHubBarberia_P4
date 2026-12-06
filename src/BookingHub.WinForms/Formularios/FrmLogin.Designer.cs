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
        _email = new TextBox();
        _email.Name = "_email";
        _email.Width = 280;
        _email.Margin = new Padding(0, 0, 0, 6);

        _password = new TextBox();
        _password.Name = "_password";
        _password.Width = 280;
        _password.UseSystemPasswordChar = true;
        _password.Margin = new Padding(0, 0, 0, 6);

        _entrar = new Button();
        _entrar.Name = "_entrar";
        _entrar.Text = "Entrar";
        _entrar.AutoSize = false;
        _entrar.Size = new Size(280, 40);
        _entrar.Margin = new Padding(0, 16, 0, 0);
        _entrar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        _entrar.Click += _entrar_Click;

        _error = new Label();
        _error.Name = "_error";
        _error.AutoSize = true;
        _error.ForeColor = Color.Firebrick;
        _error.MaximumSize = new Size(320, 0);
        _error.Margin = new Padding(0, 4, 0, 0);

        _contenido = new FlowLayoutPanel();
        _contenido.Name = "_contenido";
        _contenido.FlowDirection = FlowDirection.TopDown;
        _contenido.AutoSize = false;
        _contenido.WrapContents = false;
        _contenido.BackColor = SystemColors.Window;
        _contenido.Size = new Size(280, 400);
        _contenido.Location = new Point(36, 32);

        _logo = new PictureBox();
        _logo.Name = "_logo";
        _logo.SizeMode = PictureBoxSizeMode.Zoom;
        _logo.Size = new Size(56, 56);
        _logo.Anchor = AnchorStyles.None;
        _logo.Margin = new Padding(0, 0, 0, 14);

        _nombre = new Label();
        _nombre.Name = "_nombre";
        _nombre.Text = "CerquilloApp";
        _nombre.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
        _nombre.ForeColor = SystemColors.ControlText;
        _nombre.AutoSize = true;
        _nombre.Anchor = AnchorStyles.None;
        _nombre.Margin = Padding.Empty;

        _subtitulo = new Label();
        _subtitulo.Name = "_subtitulo";
        _subtitulo.Text = "Recepción y caja";
        _subtitulo.ForeColor = SystemColors.GrayText;
        _subtitulo.AutoSize = true;
        _subtitulo.Anchor = AnchorStyles.None;
        _subtitulo.Margin = new Padding(0, 2, 0, 22);

        _correoEtiqueta = new Label();
        _correoEtiqueta.Name = "_correoEtiqueta";
        _correoEtiqueta.Text = "Correo";
        _correoEtiqueta.AutoSize = true;
        _correoEtiqueta.Anchor = AnchorStyles.Left;
        _correoEtiqueta.ForeColor = SystemColors.GrayText;
        _correoEtiqueta.Margin = new Padding(0, 6, 0, 4);

        _claveEtiqueta = new Label();
        _claveEtiqueta.Name = "_claveEtiqueta";
        _claveEtiqueta.Text = "Contraseña";
        _claveEtiqueta.AutoSize = true;
        _claveEtiqueta.Anchor = AnchorStyles.Left;
        _claveEtiqueta.ForeColor = SystemColors.GrayText;
        _claveEtiqueta.Margin = new Padding(0, 6, 0, 4);

        _contenido.Controls.Add(_logo);
        _contenido.Controls.Add(_nombre);
        _contenido.Controls.Add(_subtitulo);
        _contenido.Controls.Add(_correoEtiqueta);
        _contenido.Controls.Add(_email);
        _contenido.Controls.Add(_claveEtiqueta);
        _contenido.Controls.Add(_password);
        _contenido.Controls.Add(_error);
        _contenido.Controls.Add(_entrar);

        _tarjeta = new Panel();
        _tarjeta.Name = "_tarjeta";
        _tarjeta.Padding = new Padding(36, 32, 36, 32);
        _tarjeta.BorderStyle = BorderStyle.FixedSingle;
        _tarjeta.BackColor = SystemColors.Window;
        _tarjeta.Size = new Size(352, 464);
        _tarjeta.Location = new Point(64, 40);

        _tarjeta.Controls.Add(_contenido);

        SuspendLayout();
        Text = "CerquilloApp · Iniciar sesión";
        Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(480, 560);
        BackColor = SystemColors.Control;
        DoubleBuffered = true;
        AcceptButton = _entrar;
        Controls.Add(_tarjeta);
        ResumeLayout(false);
    }
}
