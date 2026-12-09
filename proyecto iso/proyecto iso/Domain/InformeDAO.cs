using MySqlConnector;
using TCG_CSharp.Persistence;
namespace TCG_CSharp.Domain;
public class InformeDAO
{
    public Informe Insertar(MySqlConnection c, MySqlTransaction t, int incidencia, int revisor, string causa)
    {
        using var cmd = AgenteBD.GetAgente().Preparar(c,t,"INSERT INTO informe(id_incidencia,id_revisor,causa) VALUES(@p0,@p1,@p2)",incidencia,revisor,causa);
        cmd.ExecuteNonQuery(); return new Informe((int)cmd.LastInsertedId,incidencia,revisor,causa);
    }
}
