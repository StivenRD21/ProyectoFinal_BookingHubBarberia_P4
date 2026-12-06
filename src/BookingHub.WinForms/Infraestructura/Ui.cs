using System.Globalization;

namespace BookingHub.WinForms.Infraestructura;

public static class Ui
{
    public const string Marca = "CerquilloApp";

    public static readonly Color Tinta = SystemColors.ControlText;
    public static readonly Color Superficie = SystemColors.Window;
    public static readonly Color TextoSuave = SystemColors.GrayText;
    private static readonly Font FuenteSistema = SystemFonts.MessageBoxFont ?? SystemFonts.DefaultFont;
    public static readonly Font Fuente = FuenteSistema;
    public static readonly Font Titulo = new(FuenteSistema.FontFamily, 12f, FontStyle.Bold);
    public static readonly Font Destacado = new(FuenteSistema.FontFamily, 9.5f, FontStyle.Bold);
    public static readonly Font Pequena = FuenteSistema;

    public static readonly CultureInfo Moneda = CrearMoneda();

    // Pesos dominicanos: RD$1,250.00
    private static CultureInfo CrearMoneda()
    {
        var cultura = (CultureInfo)CultureInfo.GetCultureInfo("en-US").Clone();
        cultura.NumberFormat.CurrencySymbol = "RD$";
        cultura.NumberFormat.CurrencyPositivePattern = 0;
        cultura.NumberFormat.CurrencyNegativePattern = 1;
        return cultura;
    }

    public static Label TituloModulo(string texto) => new()
    {
        Text = texto,
        Font = Titulo,
        ForeColor = Tinta,
        AutoSize = true,
        Dock = DockStyle.Top,
        Padding = new Padding(0, 0, 0, 14)
    };

    public static Icon Icono()
    {
        using var recurso = Recurso("cerquilloapp.ico");
        using var icono = new Icon(recurso);
        return (Icon)icono.Clone();
    }

    public static PictureBox Logo(int lado) => new()
    {
        Image = ImagenLogo(),
        SizeMode = PictureBoxSizeMode.Zoom,
        Size = new Size(lado, lado),
        Margin = Padding.Empty
    };

    public static Image ImagenLogo()
    {
        using var recurso = Recurso("cerquilloapp-logo-192.png");
        using var imagen = new Bitmap(recurso);
        return new Bitmap(imagen);
    }

    private static Stream Recurso(string nombre) =>
        typeof(Ui).Assembly.GetManifestResourceStream($"BookingHub.WinForms.Recursos.{nombre}")
        ?? throw new InvalidOperationException($"No se encontró el recurso {nombre}.");

    public static Label Etiqueta(string texto) => new()
    {
        Text = texto,
        AutoSize = true,
        Anchor = AnchorStyles.Left,
        ForeColor = TextoSuave,
        Margin = new Padding(0, 8, 12, 4)
    };

    public static Button Boton(string texto, bool primario = false)
    {
        var boton = new Button
        {
            Text = texto,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(0, 34),
            Padding = new Padding(12, 2, 12, 2),
            Margin = new Padding(0, 4, 8, 4),
            FlatStyle = FlatStyle.Standard,
            UseVisualStyleBackColor = true
        };
        if (primario)
            boton.Font = Destacado;
        return boton;
    }

    public static Button Enlace(string texto)
    {
        var boton = Boton(texto);
        return boton;
    }

    public static FlowLayoutPanel Barra(params Control[] controles)
    {
        var barra = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            Padding = new Padding(0, 0, 0, 8)
        };
        foreach (var control in controles)
        {
            control.Margin = new Padding(0, 4, 8, 4);
            if (control is Label etiqueta)
                etiqueta.Margin = new Padding(0, 9, 4, 4);
            barra.Controls.Add(control);
        }
        return barra;
    }

    public static TableLayoutPanel Columna(params Control[] controles)
    {
        var columna = new TableLayoutPanel
        {
            ColumnCount = 1,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Top
        };
        columna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        foreach (var control in controles)
        {
            control.Dock = DockStyle.Top;
            columna.Controls.Add(control);
        }
        return columna;
    }

    public static TableLayoutPanel Formulario(params (string Etiqueta, Control Control)[] campos)
    {
        var tabla = new TableLayoutPanel
        {
            ColumnCount = 2,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Top,
            Padding = new Padding(0, 0, 0, 8)
        };
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

        foreach (var (texto, control) in campos)
        {
            control.Dock = DockStyle.Fill;
            control.Margin = new Padding(0, 4, 0, 4);
            tabla.Controls.Add(Etiqueta(texto));
            tabla.Controls.Add(control);
        }
        return tabla;
    }

    public static DataGridView Grilla()
    {
        var grilla = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false,
            BackgroundColor = SystemColors.Window,
            BorderStyle = BorderStyle.Fixed3D,
            CellBorderStyle = DataGridViewCellBorderStyle.Single,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Raised,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            GridColor = SystemColors.ControlDark,
            EnableHeadersVisualStyles = true,
            RowTemplate = { Height = 24 }
        };
        grilla.DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
        grilla.DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
        return grilla;
    }

    public static void Mostrar<T>(DataGridView grilla, IEnumerable<T> filas, params string[] columnasMoneda)
    {
        grilla.DataSource = filas.ToList();
        foreach (DataGridViewColumn columna in grilla.Columns)
        {
            columna.HeaderText = Encabezado(columna.Name);
            if (columna.Name == "Id")
                columna.Visible = false;
            if (columnasMoneda.Contains(columna.Name))
            {
                columna.DefaultCellStyle.Format = "C2";
                columna.DefaultCellStyle.FormatProvider = Moneda;
                columna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }
    }

    /// <summary>
    /// Fila elegida. Primero SelectedRows: al seleccionar desde el código, el evento
    /// SelectionChanged llega antes de que CurrentRow cambie a la nueva fila.
    /// </summary>
    public static T? Seleccionado<T>(DataGridView grilla) where T : class =>
        (grilla.SelectedRows.Count > 0 ? grilla.SelectedRows[0] : grilla.CurrentRow)?.DataBoundItem as T;

    private static string Encabezado(string propiedad)
    {
        var texto = string.Concat(propiedad.Select((c, i) => i > 0 && char.IsUpper(c) && !char.IsUpper(propiedad[i - 1]) ? " " + char.ToLower(c) : c.ToString()));
        return texto
            .Replace("Telefono", "Teléfono")
            .Replace("Duracion", "Duración")
            .Replace("Metodo", "Método")
            .Replace("Descripcion", "Descripción")
            .Replace("Ultimo", "Último")
            .Replace("Cedula", "Cédula");
    }

    public static NumericUpDown Numero(decimal maximo, int decimales = 2, decimal minimo = 0) => new()
    {
        Maximum = maximo,
        Minimum = minimo,
        DecimalPlaces = decimales,
        ThousandsSeparator = true
    };

    public static ComboBox Lista() => new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList
    };

    /// <summary>
    /// Envuelve un control en una tarjeta de vidrio que llena el espacio.
    /// Con <paramref name="llenar"/> en false el contenido queda arriba y la tarjeta se desplaza si no cabe (formularios).
    /// </summary>
    /// <summary>True si hay un diálogo modal abierto (nueva cita, cobro...): no conviene recargar debajo.</summary>
    public static bool HayDialogoAbierto => Application.OpenForms.Cast<Form>().Any(f => f.Modal);

    public static Panel EnPanel(Control contenido, bool llenar = true)
    {
        var tarjeta = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = !llenar,
            Padding = new Padding(8),
            BorderStyle = BorderStyle.FixedSingle
        };
        contenido.Dock = llenar ? DockStyle.Fill : DockStyle.Top;
        tarjeta.Controls.Add(contenido);
        return tarjeta;
    }
}
