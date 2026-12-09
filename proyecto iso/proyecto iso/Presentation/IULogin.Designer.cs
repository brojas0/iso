namespace TCG_CSharp.Presentation;
partial class IULogin
{
    private System.ComponentModel.IContainer? components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }
    private Label lblEmail = null!;
    private TextBox txtEmail = null!;
    private Label lblClave = null!;
    private TextBox txtClave = null!;
    private Label lblTipo = null!;
    private ComboBox cmbTipo = null!;
    private Button btnEntrar = null!;
    private Button btnCancelar = null!;
    private void InitializeComponent()
    {
        SuspendLayout();
        lblEmail = new Label();
        lblEmail.Location = new Point(20, 25);
        lblEmail.Size = new Size(120, 24);
        lblEmail.Name = "lblEmail";
        lblEmail.Text = "Email";
        txtEmail = new TextBox();
        txtEmail.Location = new Point(145, 25);
        txtEmail.Size = new Size(240, 25);
        txtEmail.Name = "txtEmail";
        lblClave = new Label();
        lblClave.Location = new Point(20, 65);
        lblClave.Size = new Size(120, 24);
        lblClave.Name = "lblClave";
        lblClave.Text = "Contraseña";
        txtClave = new TextBox();
        txtClave.Location = new Point(145, 65);
        txtClave.Size = new Size(240, 25);
        txtClave.Name = "txtClave";
        txtClave.UseSystemPasswordChar = true;
        lblTipo = new Label();
        lblTipo.Location = new Point(20, 105);
        lblTipo.Size = new Size(120, 24);
        lblTipo.Name = "lblTipo";
        lblTipo.Text = "Tipo de cuenta";
        cmbTipo = new ComboBox();
        cmbTipo.Location = new Point(145, 105);
        cmbTipo.Size = new Size(240, 28);
        cmbTipo.Name = "cmbTipo";
        cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTipo.Items.AddRange(new object[] { "Usuario", "Revisor" });
        btnEntrar = new Button();
        btnEntrar.Location = new Point(145, 155);
        btnEntrar.Size = new Size(110, 32);
        btnEntrar.Name = "btnEntrar";
        btnEntrar.Text = "Entrar";
        btnEntrar.Click += Entrar;
        btnCancelar = new Button();
        btnCancelar.Location = new Point(265, 155);
        btnCancelar.Size = new Size(110, 32);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Text = "Cancelar";
        btnCancelar.Click += Cancelar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(410, 205);
        Controls.Add(lblEmail);
        Controls.Add(txtEmail);
        Controls.Add(lblClave);
        Controls.Add(txtClave);
        Controls.Add(lblTipo);
        Controls.Add(cmbTipo);
        Controls.Add(btnEntrar);
        Controls.Add(btnCancelar);
        Name = "IULogin";
        Text = "Iniciar sesión";
        StartPosition = FormStartPosition.CenterScreen;
        ResumeLayout(false);
        PerformLayout();
    }
}
