namespace TCG_CSharp.Presentation;
partial class IUPrincipal
{
    private System.ComponentModel.IContainer? components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }
    private Label lblSesion = null!;
    private Button btnLogin = null!;
    private Button btnRegistro = null!;
    private Button btnComprar = null!;
    private Button btnRevisar = null!;
    private Button btnCerrar = null!;
    private Button btnSalir = null!;
    private void InitializeComponent()
    {
        SuspendLayout();
        lblSesion = new Label();
        lblSesion.Location = new Point(25, 20);
        lblSesion.Size = new Size(290, 24);
        lblSesion.Name = "lblSesion";
        lblSesion.Text = "Sin sesión";
        btnLogin = new Button();
        btnLogin.Location = new Point(70, 55);
        btnLogin.Size = new Size(190, 40);
        btnLogin.Name = "btnLogin";
        btnLogin.Text = "Iniciar sesión";
        btnLogin.Click += Login;
        btnRegistro = new Button();
        btnRegistro.Location = new Point(70, 105);
        btnRegistro.Size = new Size(190, 40);
        btnRegistro.Name = "btnRegistro";
        btnRegistro.Text = "Registrar usuario";
        btnRegistro.Click += Registro;
        btnComprar = new Button();
        btnComprar.Location = new Point(70, 155);
        btnComprar.Size = new Size(190, 40);
        btnComprar.Name = "btnComprar";
        btnComprar.Text = "Comprar artículo";
        btnComprar.Click += Comprar;
        btnRevisar = new Button();
        btnRevisar.Location = new Point(70, 205);
        btnRevisar.Size = new Size(190, 40);
        btnRevisar.Name = "btnRevisar";
        btnRevisar.Text = "Revisar incidencia";
        btnRevisar.Click += Revisar;
        btnCerrar = new Button();
        btnCerrar.Location = new Point(70, 255);
        btnCerrar.Size = new Size(190, 40);
        btnCerrar.Name = "btnCerrar";
        btnCerrar.Text = "Cerrar sesión";
        btnCerrar.Click += Cerrar;
        btnSalir = new Button();
        btnSalir.Location = new Point(70, 305);
        btnSalir.Size = new Size(190, 40);
        btnSalir.Name = "btnSalir";
        btnSalir.Text = "Salir";
        btnSalir.Click += Salir;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(340, 370);
        Controls.Add(lblSesion);
        Controls.Add(btnLogin);
        Controls.Add(btnRegistro);
        Controls.Add(btnComprar);
        Controls.Add(btnRevisar);
        Controls.Add(btnCerrar);
        Controls.Add(btnSalir);
        Name = "IUPrincipal";
        Text = "TCG Management";
        StartPosition = FormStartPosition.CenterScreen;
        ResumeLayout(false);
        PerformLayout();
    }
}
