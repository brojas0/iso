namespace TCG_CSharp.Presentation;
partial class IURegistro
{
    private System.ComponentModel.IContainer? components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }
    private Label lblNombre = null!;
    private TextBox txtNombre = null!;
    private Label lblEmail = null!;
    private TextBox txtEmail = null!;
    private Label lblClave = null!;
    private TextBox txtClave = null!;
    private Label lblRol = null!;
    private ComboBox cmbRol = null!;
    private Button btnRegistro = null!;
    private Button btnCancelar = null!;
    private void InitializeComponent()
    {
        SuspendLayout();
        lblNombre = new Label();
        lblNombre.Location = new Point(20, 25);
        lblNombre.Size = new Size(120, 24);
        lblNombre.Name = "lblNombre";
        lblNombre.Text = "Nombre";
        txtNombre = new TextBox();
        txtNombre.Location = new Point(145, 25);
        txtNombre.Size = new Size(240, 25);
        txtNombre.Name = "txtNombre";
        lblEmail = new Label();
        lblEmail.Location = new Point(20, 65);
        lblEmail.Size = new Size(120, 24);
        lblEmail.Name = "lblEmail";
        lblEmail.Text = "Email";
        txtEmail = new TextBox();
        txtEmail.Location = new Point(145, 65);
        txtEmail.Size = new Size(240, 25);
        txtEmail.Name = "txtEmail";
        lblClave = new Label();
        lblClave.Location = new Point(20, 105);
        lblClave.Size = new Size(120, 24);
        lblClave.Name = "lblClave";
        lblClave.Text = "Contraseña";
        txtClave = new TextBox();
        txtClave.Location = new Point(145, 105);
        txtClave.Size = new Size(240, 25);
        txtClave.Name = "txtClave";
        txtClave.UseSystemPasswordChar = true;
        lblRol = new Label();
        lblRol.Location = new Point(20, 145);
        lblRol.Size = new Size(120, 24);
        lblRol.Name = "lblRol";
        lblRol.Text = "Rol";
        cmbRol = new ComboBox();
        cmbRol.Location = new Point(145, 145);
        cmbRol.Size = new Size(240, 28);
        cmbRol.Name = "cmbRol";
        cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRol.Items.AddRange(new object[] { "COMPRADOR", "VENDEDOR" });
        btnRegistro = new Button();
        btnRegistro.Location = new Point(145, 195);
        btnRegistro.Size = new Size(110, 32);
        btnRegistro.Name = "btnRegistro";
        btnRegistro.Text = "Registrar";
        btnRegistro.Click += Registrar;
        btnCancelar = new Button();
        btnCancelar.Location = new Point(265, 195);
        btnCancelar.Size = new Size(110, 32);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Text = "Cancelar";
        btnCancelar.Click += Cancelar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(410, 245);
        Controls.Add(lblNombre);
        Controls.Add(txtNombre);
        Controls.Add(lblEmail);
        Controls.Add(txtEmail);
        Controls.Add(lblClave);
        Controls.Add(txtClave);
        Controls.Add(lblRol);
        Controls.Add(cmbRol);
        Controls.Add(btnRegistro);
        Controls.Add(btnCancelar);
        Name = "IURegistro";
        Text = "Registrar usuario";
        StartPosition = FormStartPosition.CenterScreen;
        ResumeLayout(false);
        PerformLayout();
    }
}
