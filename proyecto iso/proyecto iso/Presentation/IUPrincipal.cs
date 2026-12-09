using TCG_CSharp.Domain;
namespace TCG_CSharp.Presentation;
public partial class IUPrincipal : Form
{
private Usuario? usuario;
    private Revisor? revisor;
    public IUPrincipal() { InitializeComponent(); Actualizar(); }
    private void Actualizar()
    {
        bool libre = usuario == null && revisor == null;
        lblSesion.Text = libre ? "Sin sesión" : "Sesión: " + (usuario?.Nombre ?? revisor?.Nombre);
        btnLogin.Enabled = btnRegistro.Enabled = libre;
        btnComprar.Enabled = usuario is Comprador; btnRevisar.Enabled = revisor != null; btnCerrar.Enabled = !libre;
    }
    private void Login(object? s, EventArgs e) { using var f = new IULogin(); if (f.ShowDialog(this) == DialogResult.OK) { usuario=f.UsuarioActual; revisor=f.RevisorActual; Actualizar(); } }
    private void Registro(object? s, EventArgs e) { using var f = new IURegistro(); f.ShowDialog(this); }
    private void Comprar(object? s, EventArgs e) { if (usuario is Comprador c) { using var f = new IUCatalogo(c.IdUsuario); f.ShowDialog(this); } }
    private void Revisar(object? s, EventArgs e) { if (revisor != null) { using var f = new IURevision(revisor.IdRevisor); f.ShowDialog(this); } }
    private void Cerrar(object? s, EventArgs e) { usuario=null; revisor=null; Actualizar(); }
    private void Salir(object? s, EventArgs e) => Close();
}
