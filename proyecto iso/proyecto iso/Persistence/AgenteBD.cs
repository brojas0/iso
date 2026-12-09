using MySqlConnector;
using System.Data;
namespace TCG_CSharp.Persistence;
public sealed class AgenteBD
{
    private static readonly AgenteBD instancia = new();
    private AgenteBD() { }
    public static AgenteBD GetAgente() => instancia;
    public MySqlConnection Conectar()
    {
        string cadena = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "conexion.txt")).Trim();
        var c = new MySqlConnection(cadena);
        try { c.Open(); return c; } catch { c.Dispose(); throw; }
    }
    public MySqlCommand Preparar(MySqlConnection c, MySqlTransaction? t, string sql, params object?[] datos)
    {
        var cmd = new MySqlCommand(sql, c, t);
        for (int i = 0; i < datos.Length; i++) cmd.Parameters.AddWithValue("@p" + i, datos[i] ?? DBNull.Value);
        return cmd;
    }
    public DataTable Select(string sql, params object?[] datos)
    {
        using var c = Conectar(); using var cmd = Preparar(c, null, sql, datos);
        using var r = cmd.ExecuteReader(); var tabla = new DataTable(); tabla.Load(r); return tabla;
    }
    public int Insert(string sql, params object?[] datos) => Ejecutar(sql, datos);
    public int Update(string sql, params object?[] datos) => Ejecutar(sql, datos);
    public int Delete(string sql, params object?[] datos) => Ejecutar(sql, datos);
    private int Ejecutar(string sql, object?[] datos)
    {
        using var c = Conectar(); using var cmd = Preparar(c, null, sql, datos); return cmd.ExecuteNonQuery();
    }
}
