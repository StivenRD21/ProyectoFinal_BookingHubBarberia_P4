namespace BookingHub.WinForms.Formularios;

partial class FrmRecibo
{
    private Button _imprimir = null!;
    private Button _cerrar = null!;
    private TextBox _texto = null!;
    private FlowLayoutPanel _botones = null!;
    private Panel _contenedor = null!;

    private void InitializeComponent()
    {
        _texto = new TextBox();
        _imprimir = new Button();
        _cerrar = new Button();
        _botones = new FlowLayoutPanel();
        _contenedor = new Panel();
        _botones.SuspendLayout();
        _contenedor.SuspendLayout();
        SuspendLayout();

        _texto.Name = "_texto";
        _texto.Text = "Vista previa del recibo";
        _texto.Multiline = true;
        _texto.ReadOnly = true;
        _texto.ScrollBars = ScrollBars.Vertical;
        _texto.Dock = DockStyle.Fill;
        _texto.Font = new Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point);
        _texto.BackColor = SystemColors.Window;
        _texto.BorderStyle = BorderStyle.FixedSingle;
        _imprimir.Name = "_imprimir";
        _imprimir.Text = "Imprimir";
        _imprimir.AutoSize = true;
        _imprimir.MinimumSize = new Size(0, 34);
        _imprimir.Click += _imprimir_Click;
        _cerrar.Name = "_cerrar";
        _cerrar.Text = "Cerrar";
        _cerrar.AutoSize = true;
        _cerrar.MinimumSize = new Size(0, 34);
        _cerrar.DialogResult = DialogResult.OK;

        _botones.Name = "_botones";
        _botones.Dock = DockStyle.Bottom;
        _botones.AutoSize = true;
        _botones.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _botones.FlowDirection = FlowDirection.RightToLeft;
        _botones.WrapContents = true;
        _botones.Padding = new Padding(0, 8, 0, 0);
        _botones.Controls.Add(_cerrar);
        _botones.Controls.Add(_imprimir);
        _contenedor.Name = "_contenedor";
        _contenedor.Dock = DockStyle.Fill;
        _contenedor.Padding = new Padding(16);
        _contenedor.Controls.Add(_texto);
        _contenedor.Controls.Add(_botones);

        Text = "Recibo";
        Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(480, 620);
        BackColor = SystemColors.Window;
        CancelButton = _cerrar;
        Controls.Add(_contenedor);
        _botones.ResumeLayout(false);
        _botones.PerformLayout();
        _contenedor.ResumeLayout(false);
        ResumeLayout(false);
    }
}
