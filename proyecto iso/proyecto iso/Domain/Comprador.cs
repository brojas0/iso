namespace TCG_CSharp.Domain;
public record Comprador(int IdUsuario, string Nombre, string Email) : Usuario(IdUsuario, Nombre, Email);
