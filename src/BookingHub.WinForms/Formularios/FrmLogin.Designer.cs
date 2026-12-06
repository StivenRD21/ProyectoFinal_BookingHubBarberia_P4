using BookingHub.WinForms.Infraestructura;

namespace BookingHub.WinForms.Formularios;

partial class FrmLogin
{
    private TextBox _email = null!;
    private TextBox _password = null!;
    private Button _entrar = null!;
    private Label _error = null!;
    private Panel _tarjeta = null!;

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
        _entrar = Ui.Boton("Entrar", primario: true);
        _entrar.Name = "_entrar";
        _entrar.AutoSize = false;
        _entrar.Size = new Size(_email.Width, 40);
        _entrar.Margin = new Padding(0, 16, 0, 0);

        _error = new Label
        {
            Name = "_error",
            AutoSize = true,
            ForeColor = Color.Firebrick,
            MaximumSize = new Size(320, 0),
            Margin = new Padding(0, 4, 0, 0)
        };

        var contenido = new FlowLayoutPanel
        {
            Name = "contenido",
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            WrapContents = false,
            BackColor = SystemColors.Window
        };
        var logo = Ui.Logo(56);
        logo.Name = "logo";
        logo.Anchor = AnchorStyles.None;
        logo.Margin = new Padding(0, 0, 0, 14);
        var nombre = new Label
        {
            Name = "nombre",
            Text = Ui.Marca,
            Font = Ui.Titulo,
            ForeColor = Ui.Tinta,
            AutoSize = true,
            Anchor = AnchorStyles.None,
            Margin = Padding.Empty
        };
        var subtitulo = new Label
        {
            Name = "subtitulo",
            Text = "Recepción y caja",
            ForeColor = Ui.TextoSuave,
            AutoSize = true,
            Anchor = AnchorStyles.None,
            Margin = new Padding(0, 2, 0, 22)
        };
        var correo = Ui.Etiqueta("Correo");
        correo.Name = "correo";
        correo.Margin = new Padding(0, 6, 0, 4);
        var clave = Ui.Etiqueta("Contraseña");
        clave.Name = "clave";
        clave.Margin = new Padding(0, 6, 0, 4);

        contenido.Controls.AddRange(
            logo, nombre, subtitulo, correo, _email, clave, _password, _error, _entrar);

        _tarjeta = new Panel
        {
            Name = "_tarjeta",
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(36, 32, 36, 32),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = SystemColors.Window
        };
        contenido.Location = new Point(_tarjeta.Padding.Left, _tarjeta.Padding.Top);
        _tarjeta.Controls.Add(contenido);

        SuspendLayout();
        Text = $"{Ui.Marca} · Iniciar sesión";
        Icon = Ui.Icono();
        Font = Ui.Fuente;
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
