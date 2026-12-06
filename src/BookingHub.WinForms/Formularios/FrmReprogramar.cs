using BookingHub.WinForms.Infraestructura;
using BookingHub.WinForms.Models;

namespace BookingHub.WinForms.Formularios;

/// <summary>Mueve una cita a otro día, hora o barbero. Mantiene los servicios, el total y el estado.</summary>
public partial class FrmReprogramar : Form
{
    private Apis _apis = null!;
    private readonly CitaDto _cita;
    private readonly int _duracionMin;
    private bool _cargado;
    private int _consulta;

    private sealed record OpcionHora(DateTime Inicio, string Texto);

    public FrmReprogramar()
    {
        _cita = null!;
        InitializeComponent();
        Icon = Ui.Icono();
    }

    public FrmReprogramar(Apis apis, CitaDto cita) : this()
    {
        _apis = apis;
        _cita = cita;
        _duracionMin = Math.Max(5, (int)(cita.FechaFin - cita.FechaInicio).TotalMinutes);
        _actual.Text = $"{cita.ClienteNombre}\nAhora: {cita.FechaInicio:dd/MM/yyyy HH:mm} - {cita.FechaFin:HH:mm} con {cita.BarberoNombre} ({_duracionMin} min)";
        _fecha.Value = cita.FechaInicio.Date < DateTime.Today ? DateTime.Today : cita.FechaInicio.Date;
        _horaManual.Value = DateTime.Today.Add(cita.FechaInicio.TimeOfDay);

        Load += async (_, _) => await Cargar();
        _barbero.SelectedIndexChanged += async (_, _) => await CargarHoras();
        _fecha.ValueChanged += async (_, _) => await CargarHoras();
        _horaLibre.SelectedIndexChanged += (_, _) => ActualizarResumen();
        _horaManual.ValueChanged += (_, _) => ActualizarResumen();
        _otraHora.CheckedChanged += (_, _) =>
        {
            _horaManual.Enabled = _otraHora.Checked;
            _horaLibre.Enabled = !_otraHora.Checked;
            ActualizarResumen();
        };
    }

    private async void _guardarReprogramacion_Click(object? sender, EventArgs e) => await GuardarReprogramacion();

    private async Task Cargar()
    {
        try
        {
            var barberos = await _apis.Barberos.GetBarberos();
            _barbero.DisplayMember = nameof(BarberoDto.Nombre);
            _barbero.ValueMember = nameof(BarberoDto.BarberoId);
            _barbero.DataSource = barberos;
            _barbero.SelectedValue = _cita.BarberoId;
            _cargado = true;
            await CargarHoras();
        }
        catch (Exception ex)
        {
            Mensajes.Error(this, ex);
            Close();
        }
    }

    private async Task CargarHoras()
    {
        if (!_cargado || _barbero.SelectedValue is not int barberoId)
            return;

        var consulta = ++_consulta;
        _horaLibre.DataSource = null;
        _infoHoras.Text = "Buscando horas libres...";
        try
        {
            var disponibilidad = await _apis.Barberos.GetDisponibilidad(barberoId, DateOnly.FromDateTime(_fecha.Value), _duracionMin);
            if (consulta != _consulta)
                return;

            var horas = disponibilidad.Horarios
                .Select(h => new OpcionHora(h.Inicio, $"{h.Inicio:HH:mm} – {h.Fin:HH:mm}"))
                .ToList();
            _horaLibre.DataSource = horas;
            _horaLibre.DisplayMember = nameof(OpcionHora.Texto);
            _infoHoras.Text = horas.Count == 0
                ? "Sin horas libres ese día. Prueba otra fecha u otro barbero."
                : $"{horas.Count} horas libres.";
        }
        catch (Exception ex)
        {
            if (consulta == _consulta)
            {
                _infoHoras.Text = "No se pudieron cargar las horas libres.";
                Mensajes.Error(this, ex);
            }
        }
        ActualizarResumen();
    }

    private DateTime? InicioElegido
    {
        get
        {
            if (_otraHora.Checked)
            {
                var inicio = _fecha.Value.Date.Add(_horaManual.Value.TimeOfDay);
                return inicio.AddSeconds(-inicio.Second).AddMilliseconds(-inicio.Millisecond);
            }
            return (_horaLibre.SelectedItem as OpcionHora)?.Inicio;
        }
    }

    private void ActualizarResumen()
    {
        _resumen.Text = InicioElegido is { } inicio
            ? $"Nueva hora: {inicio:dd/MM/yyyy HH:mm} - {inicio.AddMinutes(_duracionMin):HH:mm}"
            : "Elige una hora.";
    }

    private async Task GuardarReprogramacion()
    {
        if (_barbero.SelectedValue is not int barberoId || InicioElegido is not { } inicio)
        {
            Mensajes.Informacion(this, "Elige el barbero y la nueva hora.");
            return;
        }

        _guardar.Enabled = false;
        try
        {
            // Detalles = null: la API conserva los servicios que ya tiene la cita.
            await _apis.Citas.ModificarCita(_cita.CitaId, _cita with
            {
                BarberoId = barberoId,
                FechaInicio = inicio,
                FechaFin = inicio.AddMinutes(_duracionMin),
                Detalles = null
            });
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Mensajes.Error(this, ex);
            if (ex is Refit.ApiException { Content: { } contenido } && contenido.Contains("CITA_CHOQUE"))
                await CargarHoras();
        }
        finally
        {
            _guardar.Enabled = true;
        }
    }
}
