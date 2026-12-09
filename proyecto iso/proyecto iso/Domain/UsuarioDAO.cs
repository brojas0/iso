using System.Windows.Forms;
using TCG_CSharp.Persistence;
namespace TCG_CSharp.Domain;
public class UsuarioDAO
{
    private readonly AgenteBD agente = AgenteBD.GetAgente();
    public void Insertar(string nombre, string email, string clave, string rol)
        => agente.Insert("INSERT INTO usuario(nombre,email,contrasena,rol) VALUES(@p0,@p1,@p2,@p3)", nombre, email, Contrasenas.Crear(clave), rol);
    public Usuario? LeerPorEmail(string email, string clave)
    {
        email = email.Trim();

        var tabla = agente.Select(
            "SELECT * FROM usuario WHERE email=@p0 AND estado='ACTIVO'",
            email
        );

        if (tabla.Rows.Count == 0)
        {
            MessageBox.Show("No se encuentra el usuario: " + email);
            return null;
        }

        var r = tabla.Rows[0];

        if (!Contrasenas.Comprobar(clave, (string)r["contrasena"]))
        {
            MessageBox.Show("La contraseña no coincide");
            return null;
        }

        int id = Convert.ToInt32(r["id_usuario"]);
        string nombre = (string)r["nombre"];
        string rol = (string)r["rol"];

        if (rol == "COMPRADOR")
        {
            return new Comprador(id, nombre, email);
        }
        else if (rol == "VENDEDOR")
        {
            return new Vendedor(id, nombre, email);
        }

        MessageBox.Show("Rol desconocido: " + rol);
        return null;
    }
    public System.Data.DataTable Listar() => agente.Select("SELECT id_usuario, CONCAT(nombre,' (',email,')') AS nombre FROM usuario ORDER BY nombre");
}
