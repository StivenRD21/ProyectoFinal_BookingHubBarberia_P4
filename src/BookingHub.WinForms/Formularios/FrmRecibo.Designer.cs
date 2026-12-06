using BookingHub.WinForms.Infraestructura;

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
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Dock = DockStyle.Fill,
            Font = _fuenteImpresion,
            BackColor = Ui.Superficie,
            BorderStyle = BorderStyle.None
        };
        _imprimir = Ui.Boton("Imprimir", primario: true);
        _imprimir.Name = "_imprimir";
        _cerrar = Ui.Boton("Cerrar");
        _cerrar.Name = "_cerrar";
        _cerrar.DialogResult = DialogResult.OK;
        var barra = Ui.Barra(_imprimir, _cerrar);
        barra.Dock = DockStyle.Bottom;
        var contenedor = new Panel { Name = "contenedor", Dock = DockStyle.Fill, Padding = new Padding(16) };
        contenedor.Controls.Add(_texto);
        contenedor.Controls.Add(barra);

        SuspendLayout();
        Text = "Recibo";
        Font = Ui.Fuente;
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(480, 620);
        BackColor = Ui.Superficie;
        Icon = Ui.Icono();
        CancelButton = _cerrar;
        Controls.Add(contenedor);
        ResumeLayout(false);
    }
}
