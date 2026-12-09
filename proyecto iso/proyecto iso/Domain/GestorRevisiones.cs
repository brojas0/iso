using TCG_CSharp.Persistence;
namespace TCG_CSharp.Domain;
public class GestorRevisiones
{
    private readonly IncidenciaDAO incidencias = new();
    public Revisor? IniciarSesion(string email,string clave) => new RevisorDAO().LeerPorEmail(email.Trim(),clave);
    public List<Incidencia> ListarPendientes() => incidencias.LeerPendientes();
    public System.Data.DataTable ListarUsuarios() => new UsuarioDAO().Listar();
    public Informe RevisarIncidencia(int id, int revisor, string causa, int? usuario = null, TipoSancion? tipo = null)
    {
        if (string.IsNullOrWhiteSpace(causa)) throw new ArgumentException("Debes informar la causa.");
        if (tipo.HasValue && !usuario.HasValue) throw new ArgumentException("Selecciona un usuario.");
        var agente = AgenteBD.GetAgente(); using var c = agente.Conectar(); using var t = c.BeginTransaction();
        if (!incidencias.MarcarResuelta(c,t,id)) throw new InvalidOperationException("La incidencia ya no está pendiente.");
        var informe = new InformeDAO().Insertar(c,t,id,revisor,causa.Trim());
        if (tipo.HasValue && usuario.HasValue) new SancionDAO().Insertar(c,t,informe.IdInforme,usuario.Value,tipo.Value);
        t.Commit(); return informe;
    }
}
