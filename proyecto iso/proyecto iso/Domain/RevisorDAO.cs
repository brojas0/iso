using TCG_CSharp.Persistence;
namespace TCG_CSharp.Domain;
public class RevisorDAO
{
    public Revisor? LeerPorEmail(string email, string clave)
    {
        var tabla = AgenteBD.GetAgente().Select("SELECT * FROM revisor WHERE email=@p0", email);
        if (tabla.Rows.Count == 0) return null;
        var r = tabla.Rows[0];
        return Contrasenas.Comprobar(clave, (string)r["contrasena"]) ? new Revisor(Convert.ToInt32(r["id_revisor"]),(string)r["nombre"],email) : null;
    }
}
