using BookingHub.WinForms.Infraestructura;
using BookingHub.WinForms.Models;

namespace BookingHub.WinForms.Formularios;

public partial class FrmLogin : Form
{
    private Apis? _apis;
    private Sesion? _sesion;

    public FrmLogin()
    {
        InitializeComponent();
        _logo.Image = Ui.ImagenLogo();
        Icon = Ui.Icono();
        ClientSize = new Size(_tarjeta.PreferredSize.Width + 120, _tarjeta.PreferredSize.Height + 100);
        Resize += (_, _) => Centrar();
        Load += (_, _) => Centrar();
    }

    public FrmLogin(Apis apis, Sesion sesion) : this()
    {
        _apis = apis;
        _sesion = sesion;
        _entrar.Click += async (_, _) => await Entrar();
    }

    private async Task Entrar()
    {
        var apis = _apis ?? throw new InvalidOperationException("La autenticación no está configurada.");
        var sesionActual = _sesion ?? throw new InvalidOperationException("La sesión no está configurada.");
        _error.Text = string.Empty;
        if (string.IsNullOrWhiteSpace(_email.Text) || string.IsNullOrEmpty(_password.Text))
        {
            _error.Text = "Escribe tu correo y tu contraseña.";
            return;
        }

        _entrar.Enabled = false;
        UseWaitCursor = true;
        try
        {
            var resultado = await apis.Auth.Login(new LoginDto(_email.Text.Trim(), _password.Text));
            if (resultado.Rol is not ("Admin" or "Recepcion"))
            {
                _error.Text = "Este programa es solo para el personal de recepción y administración.";
                return;
            }

            sesionActual.Iniciar(resultado);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            _error.Text = Mensajes.Describir(ex);
        }
        finally
        {
            _entrar.Enabled = true;
            UseWaitCursor = false;
        }
    }

    private void Centrar()
    {
        _tarjeta.Location = new Point(
            Math.Max(0, (ClientSize.Width - _tarjeta.Width) / 2),
            Math.Max(0, (ClientSize.Height - _tarjeta.Height) / 2));
        Invalidate();
    }

}
