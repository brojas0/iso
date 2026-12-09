namespace TCG_CSharp.Presentation;
partial class IURevision
{
    private System.ComponentModel.IContainer? components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }
    private DataGridView tabla = null!;
    private Label lblCausa = null!;
    private TextBox txtCausa = null!;
    private Label lblTipo = null!;
    private ComboBox cmbSancion = null!;
    private Label lblUsuario = null!;
    private ComboBox cmbUsuario = null!;
    private Button btnResolver = null!;
    private Button btnActualizar = null!;
    private Button btnVolver = null!;
    private void InitializeComponent()
    {
        SuspendLayout();
        tabla = new DataGridView();
        tabla.Location = new Point(15, 15);
        tabla.Size = new Size(730, 230);
        tabla.Name = "tabla";
        tabla.ReadOnly = true;
        tabla.AllowUserToAddRows = false;
        tabla.AllowUserToDeleteRows = false;
        tabla.MultiSelect = false;
        tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        lblCausa = new Label();
        lblCausa.Location = new Point(15, 260);
        lblCausa.Size = new Size(120, 24);
        lblCausa.Name = "lblCausa";
        lblCausa.Text = "Informar causa:";
        txtCausa = new TextBox();
        txtCausa.Location = new Point(145, 255);
        txtCausa.Size = new Size(600, 85);
        txtCausa.Name = "txtCausa";
        txtCausa.Multiline = true;
        txtCausa.ScrollBars = ScrollBars.Vertical;
        lblTipo = new Label();
        lblTipo.Location = new Point(15, 355);
        lblTipo.Size = new Size(120, 24);
        lblTipo.Name = "lblTipo";
        lblTipo.Text = "Sanción opcional:";
        cmbSancion = new ComboBox();
        cmbSancion.Location = new Point(145, 350);
        cmbSancion.Size = new Size(240, 28);
        cmbSancion.Name = "cmbSancion";
        cmbSancion.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSancion.Items.AddRange(new object[] { "Sin sanción", "AVISO", "SUSPENSION", "EXPULSION" });
        lblUsuario = new Label();
        lblUsuario.Location = new Point(15, 395);
        lblUsuario.Size = new Size(130, 24);
        lblUsuario.Name = "lblUsuario";
        lblUsuario.Text = "Usuario a sancionar:";
        cmbUsuario = new ComboBox();
        cmbUsuario.Location = new Point(145, 390);
        cmbUsuario.Size = new Size(600, 28);
        cmbUsuario.Name = "cmbUsuario";
        cmbUsuario.DropDownStyle = ComboBoxStyle.DropDownList;
        
        btnResolver = new Button();
        btnResolver.Location = new Point(80, 460);
        btnResolver.Size = new Size(180, 35);
        btnResolver.Name = "btnResolver";
        btnResolver.Text = "Resolver incidencia";
        btnResolver.Click += Resolver;
        btnActualizar = new Button();
        btnActualizar.Location = new Point(290, 460);
        btnActualizar.Size = new Size(180, 35);
        btnActualizar.Name = "btnActualizar";
        btnActualizar.Text = "Actualizar";
        btnActualizar.Click += Actualizar;
        btnVolver = new Button();
        btnVolver.Location = new Point(500, 460);
        btnVolver.Size = new Size(180, 35);
        btnVolver.Name = "btnVolver";
        btnVolver.Text = "Volver";
        btnVolver.Click += Volver;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(760, 515);
        Controls.Add(tabla);
        Controls.Add(lblCausa);
        Controls.Add(txtCausa);
        Controls.Add(lblTipo);
        Controls.Add(cmbSancion);
        Controls.Add(lblUsuario);
        Controls.Add(cmbUsuario);
        Controls.Add(btnResolver);
        Controls.Add(btnActualizar);
        Controls.Add(btnVolver);
        Name = "IURevision";
        Text = "Revisar incidencia";
        StartPosition = FormStartPosition.CenterScreen;
        ResumeLayout(false);
        PerformLayout();
    }
}
