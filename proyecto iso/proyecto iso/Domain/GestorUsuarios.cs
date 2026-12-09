namespace TCG_CSharp.Domain;
public class GestorUsuarios
{
    private readonly UsuarioDAO dao = new();
    public void Registrar(string nombre, string email, string clave, string rol)
    {
        nombre = nombre.Trim(); email = email.Trim();
        if (nombre.Length == 0 || !System.Net.Mail.MailAddress.TryCreate(email, out _) || clave.Length < 6)
            throw new ArgumentException("Introduce nombre, email válido y contraseña de al menos 6 caracteres.");
        if (rol != "COMPRADOR" && rol != "VENDEDOR") throw new ArgumentException("Rol no válido.");
        dao.Insertar(nombre,email,clave,rol);
    }
    public Usuario? IniciarSesion(string email, string clave) => dao.LeerPorEmail(email.Trim(),clave);
}
