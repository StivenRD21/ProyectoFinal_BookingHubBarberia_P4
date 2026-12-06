namespace BookingHub.WinForms.Modulos;

partial class AgendaControl
{
    private FlowLayoutPanel filtros = null!;
    private FlowLayoutPanel acciones = null!;
    private TableLayoutPanel contenido = null!;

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

    private Label _etiquetaDisenador1 = null!;
    private Label _etiquetaDisenador2 = null!;
    private Label _etiquetaDisenador3 = null!;
    private Label _etiquetaDisenador4 = null!;

    private void InitializeComponent()
    {
        SuspendLayout();
        _fecha = new DateTimePicker();
        _fecha.Name = "_fecha";
        _fecha.Format = DateTimePickerFormat.Short;
        _fecha.Width = 130;

        _barbero = new ComboBox();
        _barbero.Name = "_barbero";
        _barbero.DropDownStyle = ComboBoxStyle.DropDownList;
        _barbero.Width = 200;

        _estado = new ComboBox();
        _estado.Name = "_estado";
        _estado.DropDownStyle = ComboBoxStyle.DropDownList;
        _estado.Width = 160;

        _grilla = new DataGridView();
        _grilla.Name = "_grilla";
        _grilla.Dock = DockStyle.Fill;
        _grilla.ReadOnly = true;
        _grilla.AllowUserToAddRows = false;
        _grilla.AllowUserToDeleteRows = false;
        _grilla.AllowUserToResizeRows = false;
        _grilla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grilla.MultiSelect = false;
        _grilla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grilla.RowHeadersVisible = false;
        _grilla.BackgroundColor = SystemColors.Window;

        _resumen = new Label();
        _resumen.Name = "_resumen";
        _resumen.AutoSize = true;
        _resumen.ForeColor = SystemColors.GrayText;
        _resumen.Padding = new Padding(0, 8, 0, 0);

        _actualizar = new Button();
        _actualizar.Name = "_actualizar";
        _actualizar.Text = "Actualizar";
        _actualizar.AutoSize = true;
        _actualizar.MinimumSize = new Size(0, 34);

        _cambiarEstado = new Button();
        _cambiarEstado.Name = "_cambiarEstado";
        _cambiarEstado.Text = "Cambiar estado";
        _cambiarEstado.AutoSize = true;
        _cambiarEstado.MinimumSize = new Size(0, 34);

        _nueva = new Button();
        _nueva.Name = "_nueva";
        _nueva.Text = "Nueva cita / walk-in";
        _nueva.AutoSize = true;
        _nueva.MinimumSize = new Size(0, 34);

        _cobrar = new Button();
        _cobrar.Name = "_cobrar";
        _cobrar.Text = "Cobrar";
        _cobrar.AutoSize = true;
        _cobrar.MinimumSize = new Size(0, 34);
        _cobrar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);

        _eliminar = new Button();
        _eliminar.Name = "_eliminar";
        _eliminar.Text = "Eliminar";
        _eliminar.AutoSize = true;
        _eliminar.MinimumSize = new Size(0, 34);

        _reprogramar = new Button();
        _reprogramar.Name = "_reprogramar";
        _reprogramar.Text = "Reprogramar";
        _reprogramar.AutoSize = true;
        _reprogramar.MinimumSize = new Size(0, 34);
        _actualizar.Click += _actualizar_Click;
        _cambiarEstado.Click += _cambiarEstado_Click;
        _nueva.Click += _nueva_Click;
        _cobrar.Click += _cobrar_Click;
        _eliminar.Click += _eliminar_Click;
        _reprogramar.Click += _reprogramar_Click;

        filtros = new FlowLayoutPanel();
        filtros.Name = "filtros";
        filtros.Dock = DockStyle.Fill;
        filtros.AutoSize = true;
        filtros.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        filtros.WrapContents = true;
        filtros.Padding = new Padding(0, 4, 0, 4);

        _etiquetaDisenador4 = new Label();
        _etiquetaDisenador4.Name = "_etiquetaDisenador4";
        _etiquetaDisenador4.Text = "Fecha";
        _etiquetaDisenador4.AutoSize = true;
        _etiquetaDisenador4.Margin = new Padding(0, 9, 6, 4);
        filtros.Controls.Add(_etiquetaDisenador4);
        filtros.Controls.Add(_fecha);
        _etiquetaDisenador3 = new Label();
        _etiquetaDisenador3.Name = "_etiquetaDisenador3";
        _etiquetaDisenador3.Text = "Barbero";
        _etiquetaDisenador3.AutoSize = true;
        _etiquetaDisenador3.Margin = new Padding(0, 9, 6, 4);
        filtros.Controls.Add(_etiquetaDisenador3);
        filtros.Controls.Add(_barbero);
        filtros.Controls.Add(_actualizar);

        acciones = new FlowLayoutPanel();
        acciones.Name = "acciones";
        acciones.Dock = DockStyle.Fill;
        acciones.AutoSize = true;
        acciones.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        acciones.WrapContents = true;
        acciones.Padding = new Padding(0, 4, 0, 4);

        acciones.Controls.Add(_nueva);
        acciones.Controls.Add(_cobrar);
        acciones.Controls.Add(_reprogramar);
        _etiquetaDisenador2 = new Label();
        _etiquetaDisenador2.Name = "_etiquetaDisenador2";
        _etiquetaDisenador2.Text = "Estado";
        _etiquetaDisenador2.AutoSize = true;
        _etiquetaDisenador2.Margin = new Padding(0, 9, 6, 4);
        acciones.Controls.Add(_etiquetaDisenador2);
        acciones.Controls.Add(_estado);
        acciones.Controls.Add(_cambiarEstado);
        acciones.Controls.Add(_eliminar);

        contenido = new TableLayoutPanel();
        contenido.Name = "contenido";
        contenido.Dock = DockStyle.Fill;
        contenido.ColumnCount = 1;
        contenido.RowCount = 5;
        contenido.Padding = new Padding(16);

        contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _etiquetaDisenador1 = new Label();
        _etiquetaDisenador1.Name = "_etiquetaDisenador1";
        _etiquetaDisenador1.Text = "Agenda del día";
        _etiquetaDisenador1.AutoSize = true;
        _etiquetaDisenador1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
        _etiquetaDisenador1.Padding = new Padding(0, 0, 0, 10);
        contenido.Controls.Add(_etiquetaDisenador1, 0, 0);
        contenido.Controls.Add(filtros, 0, 1);
        contenido.Controls.Add(acciones, 0, 2);
        contenido.Controls.Add(_resumen, 0, 3);
        contenido.Controls.Add(_grilla, 0, 4);
        Name = "AgendaControl";
        Size = new Size(1100, 700);
        MinimumSize = new Size(800, 500);
        BackColor = SystemColors.Control;
        Controls.Add(contenido);
        ResumeLayout(false);
        PerformLayout();
    }
}
