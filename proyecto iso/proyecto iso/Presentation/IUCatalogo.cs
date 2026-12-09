using TCG_CSharp.Domain;
namespace TCG_CSharp.Presentation;
public partial class IUCatalogo : Form
{
private int idComprador;
    private readonly GestorCompras gestor = new();
    public IUCatalogo() { InitializeComponent(); }
    public IUCatalogo(int id) : this() { idComprador=id; Load += (_,_) => Cargar(); }
    private void Cargar() { try { tabla.DataSource=gestor.ListarDisponibles(); } catch(Exception ex) { MessageBox.Show(ex.Message); } }
    private void Comprar(object? s, EventArgs e)
    {
        if (tabla.CurrentRow?.DataBoundItem is not Publicacion p) { MessageBox.Show("Selecciona un artículo."); return; }
        if (MessageBox.Show($"¿Comprar {p.Nombre} por {p.Precio:0.00} €?", "Confirmar",MessageBoxButtons.YesNo)!=DialogResult.Yes) return;
        try { gestor.Comprar(idComprador,p.IdPublicacion); MessageBox.Show("Compra registrada."); Cargar(); } catch(Exception ex) { MessageBox.Show(ex.Message); Cargar(); }
    }
    private void Actualizar(object? s, EventArgs e) => Cargar();
    private void Volver(object? s, EventArgs e) => Close();
}
