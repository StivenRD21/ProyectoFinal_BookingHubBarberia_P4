namespace BookingHub.WinForms.Formularios;

partial class FrmRecibo
{
    private Button _imprimir = null!;
    private Button _cerrar = null!;
    private TextBox _texto = null!;

    private void InitializeComponent()
    {
        _texto = new TextBox
        {
            Name = "_texto",
            Text = "Vista previa del recibo",
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point),
            BackColor = SystemColors.Window,
            BorderStyle = BorderStyle.FixedSingle
        };
        _imprimir = new Button { Name = "_imprimir", Text = "Imprimir", AutoSize = true, MinimumSize = new Size(0, 34) };
        _cerrar = new Button { Name = "_cerrar", Text = "Cerrar", AutoSize = true, MinimumSize = new Size(0, 34), DialogResult = DialogResult.OK };
        var botones = new FlowLayoutPanel
        {
            Name = "botones",
            Dock = DockStyle.Bottom,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = true,
            Padding = new Padding(0, 8, 0, 0)
        };
        botones.Controls.Add(_cerrar);
        botones.Controls.Add(_imprimir);
        var contenido = new Panel { Name = "contenido", Dock = DockStyle.Fill, Padding = new Padding(16) };
        contenido.Controls.Add(_texto);
        contenido.Controls.Add(botones);

        SuspendLayout();
        Text = "Recibo";
        Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(480, 620);
        BackColor = SystemColors.Window;
        CancelButton = _cerrar;
        Controls.Add(contenido);
        ResumeLayout(false);
    }
}
