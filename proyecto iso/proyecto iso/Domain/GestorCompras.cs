using TCG_CSharp.Persistence;
namespace TCG_CSharp.Domain;
public class GestorCompras
{
    private readonly PublicacionDAO publicaciones = new();
    public List<Publicacion> ListarDisponibles() => publicaciones.LeerDisponibles();
    public Compra Comprar(int comprador, int publicacion)
    {
        var agente = AgenteBD.GetAgente(); using var c = agente.Conectar(); using var t = c.BeginTransaction();
        using var cmd = agente.Preparar(c,t,"SELECT id_usuario FROM usuario WHERE id_usuario=@p0 AND rol='COMPRADOR' AND estado='ACTIVO' FOR UPDATE",comprador);
        if (cmd.ExecuteScalar() == null) throw new InvalidOperationException("Comprador no autorizado.");
        if (!publicaciones.MarcarVendida(c,t,publicacion)) throw new InvalidOperationException("El artículo ya no está disponible.");
        var compra = new CompraDAO().Insertar(c,t,comprador,publicacion); t.Commit(); return compra;
    }
}
