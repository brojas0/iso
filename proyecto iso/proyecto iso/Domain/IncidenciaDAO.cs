using MySqlConnector;
using TCG_CSharp.Persistence;
namespace TCG_CSharp.Domain;
public class IncidenciaDAO
{
    private readonly AgenteBD agente = AgenteBD.GetAgente();
    public List<Incidencia> LeerPendientes()
    {
        var lista = new List<Incidencia>();
        foreach (System.Data.DataRow r in agente.Select("SELECT id_incidencia,tipo,motivo,id_autor,id_publicacion,id_valoracion FROM incidencia WHERE estado='PENDIENTE' ORDER BY id_incidencia").Rows)
            lista.Add(new Incidencia(Convert.ToInt32(r[0]),(string)r[1],(string)r[2],Convert.ToInt32(r[3]),r.IsNull(4)?null:Convert.ToInt32(r[4]),r.IsNull(5)?null:Convert.ToInt32(r[5])));
        return lista;
    }
    public bool MarcarResuelta(MySqlConnection c, MySqlTransaction t, int id)
    {
        using var cmd = agente.Preparar(c,t,"UPDATE incidencia SET estado='RESUELTA' WHERE id_incidencia=@p0 AND estado='PENDIENTE'",id);
        return cmd.ExecuteNonQuery() == 1;
    }
}
