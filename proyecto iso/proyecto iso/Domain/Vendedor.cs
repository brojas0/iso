namespace TCG_CSharp.Domain;
public record Vendedor(int IdUsuario, string Nombre, string Email) : Usuario(IdUsuario, Nombre, Email);
