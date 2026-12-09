using MySqlConnector;
using TCG_CSharp.Persistence;
namespace TCG_CSharp.Domain;
public class CompraDAO
{
    public Compra Insertar(MySqlConnection c, MySqlTransaction t, int comprador, int publicacion)
    {
        using var cmd = AgenteBD.GetAgente().Preparar(c,t,"INSERT INTO compra(id_comprador,id_publicacion) VALUES(@p0,@p1)",comprador,publicacion);
        cmd.ExecuteNonQuery(); return new Compra((int)cmd.LastInsertedId,comprador,publicacion);
    }
}
