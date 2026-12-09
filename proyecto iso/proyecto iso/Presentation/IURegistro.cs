using TCG_CSharp.Domain;
namespace TCG_CSharp.Presentation;
public partial class IURegistro : Form
{
public IURegistro() { InitializeComponent(); cmbRol.SelectedIndex=0; }
    private void Registrar(object? s, EventArgs e)
    {
        try { new GestorUsuarios().Registrar(txtNombre.Text,txtEmail.Text,txtClave.Text,cmbRol.Text); MessageBox.Show("Usuario registrado."); Close(); }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }
    private void Cancelar(object? s, EventArgs e) => Close();
}
