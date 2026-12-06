using BookingHub.WinForms.Infraestructura;

namespace BookingHub.WinForms.Modulos;

partial class AgendaControl
{
    private DateTimePicker _fecha = null!;
    private ComboBox _barbero = null!;
    private ComboBox _estado = null!;
    private DataGridView _grilla = null!;
    private Label _resumen = null!;
    private Button _actualizar = null!;
    private Button _cambiarEstado = null!;
    private Button _nueva = null!;
    private Button _cobrar = null!;
    private Button _eliminar = null!;
    private Button _reprogramar = null!;

    private void InitializeComponent()
    {
        _fecha = new DateTimePicker { Name = "_fecha", Format = DateTimePickerFormat.Short, Width = 130 };
        _barbero = Ui.Lista();
        _barbero.Name = "_barbero";
        _barbero.Width = 200;
        _estado = Ui.Lista();
        _estado.Name = "_estado";
        _estado.Width = 160;
        _grilla = Ui.Grilla();
        _grilla.Name = "_grilla";
        _resumen = new Label
        {
            Name = "_resumen",
            AutoSize = true,
            ForeColor = Ui.TextoSuave,
            Dock = DockStyle.Bottom,
            Padding = new Padding(0, 8, 0, 0)
        };
        _actualizar = Ui.Boton("Actualizar");
        _actualizar.Name = "_actualizar";
        _cambiarEstado = Ui.Boton("Cambiar estado");
        _cambiarEstado.Name = "_cambiarEstado";
        _nueva = Ui.Boton("Nueva cita / walk-in");
        _nueva.Name = "_nueva";
        _cobrar = Ui.Boton("Cobrar", primario: true);
        _cobrar.Name = "_cobrar";
        _eliminar = Ui.Boton("Eliminar");
        _eliminar.Name = "_eliminar";
        _reprogramar = Ui.Boton("Reprogramar");
        _reprogramar.Name = "_reprogramar";

        var filtros = Ui.Barra(Ui.Etiqueta("Fecha"), _fecha, Ui.Etiqueta("Barbero"), _barbero, _actualizar);
        var acciones = Ui.Barra(_nueva, _cobrar, _reprogramar, Ui.Etiqueta("Estado"), _estado, _cambiarEstado, _eliminar);
        acciones.Dock = DockStyle.Bottom;

        Controls.Add(Ui.EnPanel(_grilla));
        Controls.Add(acciones);
        Controls.Add(_resumen);
        Controls.Add(filtros);
        Controls.Add(Ui.TituloModulo("Agenda del día"));
    }
}
