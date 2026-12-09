namespace TCG_CSharp.Domain;

internal static class Contrasenas
{
    public static string Crear(string clave)
    {
        return clave;
    }

    public static bool Comprobar(string clave, string guardada)
    {
        return clave == guardada;
    }
}
