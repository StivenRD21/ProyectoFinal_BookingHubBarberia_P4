using BookingHub.WinForms.Infraestructura;
using BookingHub.WinForms.Models;

namespace BookingHub.WinForms.Modulos;

partial class HorariosControl
{
    private ComboBox _barbero = null!;
    private DataGridView _semana = null!;
    private Label _avisoSemana = null!;
    private DataGridView _libres = null!;
    private ComboBox _libreBarbero = null!;
    private ComboBox _libreTipo = null!;
    private DateTimePicker _desde = null!;
    private DateTimePicker _hasta = null!;
    private CheckBox _diaCompleto = null!;
    private TextBox _descripcion = null!;
    private Button _guardarSemana = null!;
    private Button _porDefecto = null!;
    private Button _agregar = null!;
    private Button _eliminar = null!;

    private void InitializeComponent()
    {
        _barbero = Ui.Lista();
        _barbero.Name = "_barbero";
        _barbero.Width = 260;
        _semana = Ui.Grilla();
        _semana.Name = "_semana";
        _semana.ReadOnly = false;
        _semana.AutoGenerateColumns = false;
        _semana.SelectionMode = DataGridViewSelectionMode.CellSelect;
        _semana.EditMode = DataGridViewEditMode.EditOnEnter;
        _semana.Columns.Add(new DataGridViewTextBoxColumn { Name = "Dia", HeaderText = "Día", ReadOnly = true });
        _semana.Columns.Add(new DataGridViewCheckBoxColumn { Name = "Trabaja", HeaderText = "Trabaja", FillWeight = 60 });
        _semana.Columns.Add(new DataGridViewTextBoxColumn { Name = "Entrada", HeaderText = "Entrada (HH:mm)" });
        _semana.Columns.Add(new DataGridViewTextBoxColumn { Name = "Salida", HeaderText = "Salida (HH:mm)" });
        foreach (var dia in new[] { 1, 2, 3, 4, 5, 6, 0 })
        {
            var fila = _semana.Rows[_semana.Rows.Add(Dias[dia], false, "", "")];
            fila.Tag = (byte)dia;
        }
        _avisoSemana = new Label
        {
            Name = "_avisoSemana",
            AutoSize = true,
            ForeColor = Ui.TextoSuave,
            MaximumSize = new Size(460, 0)
        };
        _libres = Ui.Grilla();
        _libres.Name = "_libres";
        _libreBarbero = Ui.Lista();
        _libreBarbero.Name = "_libreBarbero";
        _libreTipo = Ui.Lista();
        _libreTipo.Name = "_libreTipo";
        _desde = new DateTimePicker
        {
            Name = "_desde",
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy HH:mm"
        };
        _hasta = new DateTimePicker
        {
            Name = "_hasta",
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy HH:mm"
        };
        _diaCompleto = new CheckBox { Name = "_diaCompleto", Text = "Días completos", AutoSize = true, Checked = true };
        _descripcion = new TextBox { Name = "_descripcion", MaxLength = 500 };
        _guardarSemana = Ui.Boton("Guardar horario", primario: true);
        _guardarSemana.Name = "_guardarSemana";
        _porDefecto = Ui.Boton("Usar horario por defecto");
        _porDefecto.Name = "_porDefecto";
        _agregar = Ui.Boton("Agregar día libre", primario: true);
        _agregar.Name = "_agregar";
        _eliminar = Ui.Boton("Eliminar seleccionado");
        _eliminar.Name = "_eliminar";

        var panelSemana = new Panel { Name = "panelSemana", Dock = DockStyle.Fill, Padding = new Padding(0, 0, 16, 0) };
        panelSemana.Controls.Add(Ui.EnPanel(_semana));
        panelSemana.Controls.Add(Ui.Columna(Ui.Barra(Ui.Etiqueta("Barbero"), _barbero), _avisoSemana));
        var accionesSemana = Ui.Barra(_guardarSemana, _porDefecto);
        accionesSemana.Dock = DockStyle.Bottom;
        panelSemana.Controls.Add(accionesSemana);
        panelSemana.Controls.Add(Subtitulo("Horario semanal"));

        var formularioLibre = Ui.Formulario(
            ("Barbero", _libreBarbero),
            ("Tipo", _libreTipo),
            ("", _diaCompleto),
            ("Desde", _desde),
            ("Hasta", _hasta),
            ("Motivo", _descripcion));
        var panelLibres = new Panel { Name = "panelLibres", Dock = DockStyle.Fill, Padding = new Padding(16, 0, 0, 0) };
        panelLibres.Controls.Add(Ui.EnPanel(_libres));
        panelLibres.Controls.Add(Ui.Columna(formularioLibre, Ui.Barra(_agregar, _eliminar)));
        panelLibres.Controls.Add(Subtitulo("Días libres y cierres"));

        var columnas = new TableLayoutPanel { Name = "columnas", Dock = DockStyle.Fill, ColumnCount = 2 };
        columnas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        columnas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        columnas.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        columnas.Controls.Add(panelSemana, 0, 0);
        columnas.Controls.Add(panelLibres, 1, 0);
        Controls.Add(columnas);
        Controls.Add(Ui.TituloModulo("Horarios y días libres"));
    }
}
