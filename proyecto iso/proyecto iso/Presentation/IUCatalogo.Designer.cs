namespace TCG_CSharp.Presentation;
partial class IUCatalogo
{
    private System.ComponentModel.IContainer? components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }
    private DataGridView tabla = null!;
    private Button btnComprar = null!;
    private Button btnActualizar = null!;
    private Button btnVolver = null!;
    private void InitializeComponent()
    {
        SuspendLayout();
        tabla = new DataGridView();
        tabla.Location = new Point(15, 15);
        tabla.Size = new Size(620, 275);
        tabla.Name = "tabla";
        tabla.ReadOnly = true;
        tabla.AllowUserToAddRows = false;
        tabla.AllowUserToDeleteRows = false;
        tabla.MultiSelect = false;
        tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        btnComprar = new Button();
        btnComprar.Location = new Point(75, 305);
        btnComprar.Size = new Size(150, 35);
        btnComprar.Name = "btnComprar";
        btnComprar.Text = "Comprar";
        btnComprar.Click += Comprar;
        btnActualizar = new Button();
        btnActualizar.Location = new Point(250, 305);
        btnActualizar.Size = new Size(150, 35);
        btnActualizar.Name = "btnActualizar";
        btnActualizar.Text = "Actualizar";
        btnActualizar.Click += Actualizar;
        btnVolver = new Button();
        btnVolver.Location = new Point(425, 305);
        btnVolver.Size = new Size(150, 35);
        btnVolver.Name = "btnVolver";
        btnVolver.Text = "Volver";
        btnVolver.Click += Volver;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(650, 360);
        Controls.Add(tabla);
        Controls.Add(btnComprar);
        Controls.Add(btnActualizar);
        Controls.Add(btnVolver);
        Name = "IUCatalogo";
        Text = "Comprar artículo";
        StartPosition = FormStartPosition.CenterScreen;
        ResumeLayout(false);
        PerformLayout();
    }
}
