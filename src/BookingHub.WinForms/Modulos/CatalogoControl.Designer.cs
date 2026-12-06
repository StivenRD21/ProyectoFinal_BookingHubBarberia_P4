using BookingHub.WinForms.Infraestructura;

namespace BookingHub.WinForms.Modulos;

partial class CatalogoControl
{
    private DataGridView _grilla = null!;
    private TextBox _nombre = null!;
    private TextBox _descripcion = null!;
    private ComboBox _tipo = null!;
    private NumericUpDown _precio = null!;
    private NumericUpDown _duracion = null!;
    private CheckBox _activo = null!;
    private Label _modo = null!;
    private Button _nuevo = null!;
    private Button _guardar = null!;
    private Button _eliminar = null!;

    private void InitializeComponent()
    {
        _grilla = Ui.Grilla();
        _grilla.Name = "_grilla";
        _nombre = new TextBox { Name = "_nombre" };
        _descripcion = new TextBox { Name = "_descripcion", Multiline = true, Height = 60 };
        _tipo = Ui.Lista();
        _tipo.Name = "_tipo";
        _tipo.Items.AddRange(["Servicio", "Producto"]);
        _precio = Ui.Numero(100000);
        _precio.Name = "_precio";
        _duracion = Ui.Numero(600, 0);
        _duracion.Name = "_duracion";
        _activo = new CheckBox { Name = "_activo", Text = "Activo", AutoSize = true, Checked = true };
        _modo = new Label
        {
            Name = "_modo",
            AutoSize = true,
            Font = Ui.Destacado,
            Dock = DockStyle.Top,
            Padding = new Padding(0, 0, 0, 6)
        };
        _nuevo = Ui.Boton("Nuevo");
        _nuevo.Name = "_nuevo";
        _guardar = Ui.Boton("Guardar", primario: true);
        _guardar.Name = "_guardar";
        _eliminar = Ui.Boton("Eliminar");
        _eliminar.Name = "_eliminar";

        var formulario = Ui.Formulario(
            ("Nombre", _nombre),
            ("Descripción", _descripcion),
            ("Tipo", _tipo),
            ("Precio", _precio),
            ("Duración (min)", _duracion),
            ("", _activo));
        var panelFormulario = new Panel { Name = "panelFormulario", Dock = DockStyle.Right, Width = 380, Padding = new Padding(16, 0, 0, 0) };
        panelFormulario.Controls.Add(Ui.EnPanel(Ui.Columna(_modo, formulario, Ui.Barra(_nuevo, _guardar, _eliminar)), llenar: false));
        Controls.Add(Ui.EnPanel(_grilla));
        Controls.Add(panelFormulario);
        Controls.Add(Ui.TituloModulo("Catálogo de servicios y productos"));
    }
}
