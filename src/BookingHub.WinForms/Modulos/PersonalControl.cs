using BookingHub.WinForms.Infraestructura;
using BookingHub.WinForms.Models;

namespace BookingHub.WinForms.Modulos;

public partial class PersonalControl : UserControl
{
    private const string RolBarbero = "Barbero";

    private Apis _apis = null!;
    private List<UsuarioDto> _usuarios = [];
    private List<BarberoDto> _barberos = [];
    private int _usuarioId;
    private string _colorHex = "#1E88E5";

    private sealed record FilaUsuario(int Id, string Nombre, string Email, string Rol, string Barbero, bool Activo, string UltimoLogin);

    public PersonalControl()
    {
        InitializeComponent();
    }

    public PersonalControl(Apis apis) : this()
    {
        _apis = apis;
        _comision.Value = 50;
        Load += async (_, _) => await Inicializar();
        _grilla.SelectionChanged += (_, _) => Editar();
        _rol.SelectedIndexChanged += (_, _) => _grupoBarbero.Visible = EsRolBarbero();
    }

    private void _color_Click(object? sender, EventArgs e) => ElegirColor();
    private void _nuevo_Click(object? sender, EventArgs e) => Limpiar();
    private async void _guardar_Click(object? sender, EventArgs e) => await Guardar();

    private async Task Inicializar()
    {
        try
        {
            var roles = await _apis.Catalogos.GetRoles();
            _rol.DisplayMember = nameof(RolDto.Descripcion);
            _rol.ValueMember = nameof(RolDto.RolId);
            _rol.DataSource = roles.Where(r => r.Descripcion != "Cliente").ToList();
            Limpiar();
            await Cargar();
        }
        catch (Exception ex)
        {
            Mensajes.Error(this, ex);
        }
    }

    private async Task Cargar(int? seleccionar = null)
    {
        try
        {
            _usuarios = await _apis.Usuarios.GetUsuarios(incluirInactivos: true);
            _barberos = await _apis.Barberos.GetBarberos(incluirInactivos: true);

            Ui.Mostrar(_grilla, _usuarios.Select(u => new FilaUsuario(
                u.UsuarioId,
                u.Nombre,
                u.Email,
                u.Rol ?? "",
                _barberos.FirstOrDefault(b => b.UsuarioId == u.UsuarioId)?.Apodo ?? "",
                u.Activo,
                u.UltimoLogin?.ToString("dd/MM/yyyy HH:mm") ?? "Nunca")));

            if (seleccionar is { } id)
                foreach (DataGridViewRow fila in _grilla.Rows)
                    if (fila.DataBoundItem is FilaUsuario usuario && usuario.Id == id)
                        _grilla.CurrentCell = fila.Cells[nameof(FilaUsuario.Nombre)];
        }
        catch (Exception ex)
        {
            Mensajes.Error(this, ex);
        }
    }

    private bool EsRolBarbero() => (_rol.SelectedItem as RolDto)?.Descripcion == RolBarbero;

    private BarberoDto? BarberoDe(int usuarioId) => _barberos.FirstOrDefault(b => b.UsuarioId == usuarioId);

    private void Editar()
    {
        if (Ui.Seleccionado<FilaUsuario>(_grilla) is not { } fila || _usuarios.FirstOrDefault(u => u.UsuarioId == fila.Id) is not { } usuario)
            return;

        _usuarioId = usuario.UsuarioId;
        _modo.Text = $"Editando: {usuario.Nombre}";
        _nombre.Text = usuario.Nombre;
        _email.Text = usuario.Email;
        _telefono.Text = usuario.Telefono;
        _rol.SelectedValue = usuario.RolId;
        _password.Text = string.Empty;
        _activo.Checked = usuario.Activo;

        var barbero = BarberoDe(usuario.UsuarioId);
        _apodo.Text = barbero?.Apodo;
        _comision.Value = Math.Clamp(barbero?.ComisionPorcentaje ?? 50, 0, 100);
        _cedula.Text = string.Empty;
        _cedula.PlaceholderText = barbero is null ? "Obligatoria" : "Vacío = no cambiar";
        PonerColor(barbero?.ColorHex ?? "#1E88E5");
    }

    private void Limpiar()
    {
        _usuarioId = 0;
        _modo.Text = "Nuevo usuario";
        _nombre.Text = _email.Text = _telefono.Text = _password.Text = _apodo.Text = _cedula.Text = string.Empty;
        _comision.Value = 50;
        _password.PlaceholderText = "Mínimo 8 caracteres";
        _cedula.PlaceholderText = "Obligatoria";
        _activo.Checked = true;
        if (_rol.Items.Count > 0)
            _rol.SelectedIndex = 0;
        PonerColor("#1E88E5");
        _grupoBarbero.Visible = EsRolBarbero();
        _grilla.ClearSelection();
    }

    private void ElegirColor()
    {
        using var dialogo = new ColorDialog { Color = ColorTranslator.FromHtml(_colorHex), FullOpen = true };
        if (dialogo.ShowDialog(this) == DialogResult.OK)
            PonerColor($"#{dialogo.Color.R:X2}{dialogo.Color.G:X2}{dialogo.Color.B:X2}");
    }

    private void PonerColor(string hex)
    {
        _colorHex = hex;
        var color = ColorTranslator.FromHtml(hex);
        _color.BackColor = color;
        _color.ForeColor = color.GetBrightness() < 0.55f ? Color.White : Color.Black;
        _color.Text = hex;
    }

    private async Task Guardar()
    {
        if (_rol.SelectedItem is not RolDto rol)
            return;
        if (string.IsNullOrWhiteSpace(_nombre.Text) || string.IsNullOrWhiteSpace(_email.Text))
        {
            Mensajes.Informacion(this, "El nombre y el correo son obligatorios.");
            return;
        }
        if (_usuarioId == 0 && _password.Text.Length < 8)
        {
            Mensajes.Informacion(this, "La contraseña debe tener al menos 8 caracteres.");
            return;
        }

        var barbero = BarberoDe(_usuarioId);
        var esBarbero = rol.Descripcion == RolBarbero;
        if (esBarbero && barbero is null && string.IsNullOrWhiteSpace(_cedula.Text))
        {
            Mensajes.Informacion(this, "Para un barbero nuevo la cédula es obligatoria.");
            return;
        }

        var usuario = new UsuarioDto
        {
            UsuarioId = _usuarioId,
            Nombre = _nombre.Text.Trim(),
            Email = _email.Text.Trim(),
            Telefono = string.IsNullOrWhiteSpace(_telefono.Text) ? null : _telefono.Text.Trim(),
            RolId = rol.RolId,
            Activo = _activo.Checked,
            Password = string.IsNullOrEmpty(_password.Text) ? null : _password.Text
        };

        try
        {
            if (_usuarioId == 0)
                usuario = await _apis.Usuarios.CrearUsuario(usuario);
            else
                await _apis.Usuarios.ModificarUsuario(_usuarioId, usuario);

            if (esBarbero || barbero is not null)
                await GuardarBarbero(usuario.UsuarioId, barbero, activo: esBarbero && _activo.Checked);

            _password.Text = string.Empty;
            await Cargar(usuario.UsuarioId);
            Mensajes.Informacion(this, "Usuario guardado.");
        }
        catch (Exception ex)
        {
            Mensajes.Error(this, ex);
        }
    }

    private async Task GuardarBarbero(int usuarioId, BarberoDto? existente, bool activo)
    {
        var datos = new BarberoDto
        {
            BarberoId = existente?.BarberoId ?? 0,
            UsuarioId = usuarioId,
            Apodo = string.IsNullOrWhiteSpace(_apodo.Text) ? null : _apodo.Text.Trim(),
            Cedula = string.IsNullOrWhiteSpace(_cedula.Text) ? null : _cedula.Text.Trim(),
            ComisionPorcentaje = _comision.Value,
            ColorHex = _colorHex,
            Activo = activo
        };

        if (existente is null)
            await _apis.Barberos.CrearBarbero(datos);
        else
            await _apis.Barberos.ModificarBarbero(existente.BarberoId, datos);
    }
}
