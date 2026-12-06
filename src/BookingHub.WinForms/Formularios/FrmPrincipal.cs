using BookingHub.WinForms.Infraestructura;
using BookingHub.WinForms.Modulos;

namespace BookingHub.WinForms.Formularios;

public partial class FrmPrincipal : Form
{
    private readonly List<(Button Boton, UserControl Modulo)> _secciones = [];

    public bool CerroSesion { get; private set; }

    public FrmPrincipal()
    {
        InitializeComponent();
        _logo.Image = Ui.ImagenLogo();
        Icon = Ui.Icono();
    }

    public FrmPrincipal(Apis apis, Sesion sesion) : this()
    {
        _usuario.Text = $"{sesion.Actual!.Nombre} · {sesion.Actual.Rol}";

        AgregarSeccion(_agendaButton, new AgendaControl(apis));
        AgregarSeccion(_cajaButton, new CajaControl(apis));
        AgregarSeccion(_clientesButton, new ClientesControl(apis));
        if (sesion.EsAdmin)
        {
            AgregarSeccion(_catalogoButton, new CatalogoControl(apis));
            AgregarSeccion(_personalButton, new PersonalControl(apis));
            AgregarSeccion(_horariosButton, new HorariosControl(apis));
            AgregarSeccion(_reportesButton, new ReportesControl(apis));
        }
        else
        {
            _catalogoButton.Visible = false;
            _personalButton.Visible = false;
            _horariosButton.Visible = false;
            _reportesButton.Visible = false;
        }

        _encabezado.Resize += (_, _) => AcomodarEncabezado();
        AcomodarEncabezado();

        Mostrar(0);
        VigilarSesion(sesion);
    }

    private void AcomodarEncabezado()
    {
        _menu.Location = new Point(Math.Max(_marca.Right + 28, 190), 0);
        _cerrarSesion.Location = new Point(_encabezado.Width - _cerrarSesion.Width - 24, (_encabezado.Height - _cerrarSesion.Height) / 2);
        _usuario.Location = new Point(_cerrarSesion.Left - _usuario.Width - 8, (_encabezado.Height - _usuario.Height) / 2);
        _usuario.Visible = _usuario.Left > _menu.Right + 8;
    }

    /// <summary>
    /// Vuelve al login cuando el token vence: por la hora de vencimiento o porque la API respondió 401.
    /// </summary>
    private void VigilarSesion(Sesion sesion)
    {
        Mensajes.SesionVencida = false;

        void AlExpirar()
        {
            Mensajes.SesionVencida = true;
            if (IsHandleCreated && !IsDisposed)
                BeginInvoke(CerrarPorVencimiento);
        }

        var reloj = new System.Windows.Forms.Timer { Interval = 30_000 };
        reloj.Tick += (_, _) =>
        {
            if (sesion.YaVencio)
                sesion.MarcarExpirada();
        };

        sesion.Expiro += AlExpirar;
        reloj.Start();
        FormClosed += (_, _) =>
        {
            sesion.Expiro -= AlExpirar;
            reloj.Dispose();
        };
    }

    private void CerrarPorVencimiento()
    {
        if (CerroSesion)
            return;
        CerroSesion = true;

        // Cierra primero los diálogos abiertos (nueva cita, cobro...) para no dejarlos huérfanos.
        foreach (var ventana in Application.OpenForms.Cast<Form>().Where(f => f != this).ToList())
            ventana.Close();

        Mensajes.Informacion(this, "Tu sesión expiró. Vuelve a iniciar sesión para continuar.");
        Close();
    }

    private void AgregarSeccion(Button boton, UserControl modulo)
    {
        if (_secciones.Count == 0)
            _contenido.Controls.Remove(_vistaPrevia);

        modulo.Dock = DockStyle.Fill;
        modulo.BackColor = SystemColors.Control;
        modulo.Visible = false;
        _contenido.Controls.Add(modulo);
        _secciones.Add((boton, modulo));
    }

    private void _cerrarSesion_Click(object? sender, EventArgs e)
    {
        CerroSesion = true;
        Close();
    }

    private void _agendaButton_Click(object? sender, EventArgs e) => MostrarSeccion(_agendaButton);
    private void _cajaButton_Click(object? sender, EventArgs e) => MostrarSeccion(_cajaButton);
    private void _clientesButton_Click(object? sender, EventArgs e) => MostrarSeccion(_clientesButton);
    private void _catalogoButton_Click(object? sender, EventArgs e) => MostrarSeccion(_catalogoButton);
    private void _personalButton_Click(object? sender, EventArgs e) => MostrarSeccion(_personalButton);
    private void _horariosButton_Click(object? sender, EventArgs e) => MostrarSeccion(_horariosButton);
    private void _reportesButton_Click(object? sender, EventArgs e) => MostrarSeccion(_reportesButton);

    private void MostrarSeccion(Button boton)
    {
        var indice = _secciones.FindIndex(seccion => seccion.Boton == boton);
        if (indice >= 0)
            Mostrar(indice);
    }

    private void Mostrar(int indice)
    {
        for (var i = 0; i < _secciones.Count; i++)
        {
            var (boton, modulo) = _secciones[i];
            var activo = i == indice;
            modulo.Visible = activo;
            boton.ForeColor = activo ? SystemColors.HotTrack : SystemColors.ControlText;
            boton.Font = activo ? Ui.Destacado : Ui.Fuente;
        }
    }

    private const int AltoEncabezado = 64;
}
