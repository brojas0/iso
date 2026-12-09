using MySqlConnector;
using TCG_CSharp.Persistence;
namespace TCG_CSharp.Domain;
public class SancionDAO
{
    public Sancion Insertar(MySqlConnection c, MySqlTransaction t, int informe, int usuario, TipoSancion tipo)
    {
        var agente = AgenteBD.GetAgente();
        using var cmd = agente.Preparar(c,t,"INSERT INTO sancion(id_informe,id_usuario,tipo) VALUES(@p0,@p1,@p2)",informe,usuario,tipo.ToString());
        cmd.ExecuteNonQuery(); int id = (int)cmd.LastInsertedId;
        if (tipo != TipoSancion.AVISO)
        {
            using var actualizar = agente.Preparar(c,t,"UPDATE usuario SET estado=@p0 WHERE id_usuario=@p1 AND estado<>'EXPULSADO'",tipo==TipoSancion.SUSPENSION?"SUSPENDIDO":"EXPULSADO",usuario);
            actualizar.ExecuteNonQuery();
        }
        return new Sancion(id,informe,usuario,tipo);
    }
}
