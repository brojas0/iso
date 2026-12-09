using TCG_CSharp.Domain;
namespace TCG_CSharp.Presentation;
public partial class IULogin : Form
{
public Usuario? UsuarioActual { get; private set; }
    public Revisor? RevisorActual { get; private set; }
    public IULogin() { InitializeComponent(); cmbTipo.SelectedIndex=0; }
    private void Entrar(object? s, EventArgs e)
    {
        try
        {
            if (cmbTipo.SelectedIndex==0) UsuarioActual=new GestorUsuarios().IniciarSesion(txtEmail.Text,txtClave.Text);
            else RevisorActual=new GestorRevisiones().IniciarSesion(txtEmail.Text,txtClave.Text);
            if (UsuarioActual==null && RevisorActual==null) { MessageBox.Show("Credenciales incorrectas o cuenta no activa."); return; }
            DialogResult=DialogResult.OK; Close();
        } catch(Exception ex) { MessageBox.Show(ex.Message); }
    }
    private void Cancelar(object? s, EventArgs e) => Close();
}
