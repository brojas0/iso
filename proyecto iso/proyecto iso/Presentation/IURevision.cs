using TCG_CSharp.Domain;
namespace TCG_CSharp.Presentation;
public partial class IURevision : Form
{
private int idRevisor;
    private readonly GestorRevisiones gestor = new();
    public IURevision() { InitializeComponent(); cmbSancion.SelectedIndex=0; cmbUsuario.Enabled=false; cmbSancion.SelectedIndexChanged += (_,_) => cmbUsuario.Enabled=cmbSancion.SelectedIndex>0; }
    public IURevision(int id) : this() { idRevisor=id; Load += (_,_) => Cargar(); }
    private void Cargar()
    {
        try { tabla.DataSource=gestor.ListarPendientes(); cmbUsuario.DisplayMember="nombre"; cmbUsuario.ValueMember="id_usuario"; cmbUsuario.DataSource=gestor.ListarUsuarios(); cmbUsuario.SelectedIndex=-1; }
        catch(Exception ex) { MessageBox.Show(ex.Message); }
    }
    private void Resolver(object? s, EventArgs e)
    {
        if (tabla.CurrentRow?.DataBoundItem is not Incidencia i) { MessageBox.Show("Selecciona una incidencia."); return; }
        try
        {
            TipoSancion? tipo = cmbSancion.SelectedIndex>0 ? Enum.Parse<TipoSancion>(cmbSancion.Text) : null;
            int? usuario = tipo.HasValue && cmbUsuario.SelectedValue != null ? Convert.ToInt32(cmbUsuario.SelectedValue) : null;
            gestor.RevisarIncidencia(i.IdIncidencia,idRevisor,txtCausa.Text,usuario,tipo);
            MessageBox.Show("Incidencia resuelta."); txtCausa.Clear(); cmbSancion.SelectedIndex=0; Cargar();
        } catch(Exception ex) { MessageBox.Show(ex.Message); }
    }
    private void Actualizar(object? s, EventArgs e) => Cargar();
    private void Volver(object? s, EventArgs e) => Close();
}
