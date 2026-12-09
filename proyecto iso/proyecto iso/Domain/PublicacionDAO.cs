using MySqlConnector;
using TCG_CSharp.Persistence;
namespace TCG_CSharp.Domain;
public class PublicacionDAO
{
    private readonly AgenteBD agente = AgenteBD.GetAgente();
    public List<Publicacion> LeerDisponibles()
    {
        var lista = new List<Publicacion>();
        foreach (System.Data.DataRow r in agente.Select("SELECT id_publicacion,nombre,juego,precio FROM publicacion WHERE estado='PUBLICADA' ORDER BY id_publicacion").Rows)
            lista.Add(new Publicacion(Convert.ToInt32(r[0]),(string)r[1],(string)r[2],Convert.ToDecimal(r[3])));
        return lista;
    }
    public bool MarcarVendida(MySqlConnection c, MySqlTransaction t, int id)
    {
        using var cmd = agente.Preparar(c,t,"UPDATE publicacion SET estado='VENDIDA' WHERE id_publicacion=@p0 AND estado='PUBLICADA'",id);
        return cmd.ExecuteNonQuery() == 1;
    }
}
