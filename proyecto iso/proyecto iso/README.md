# TCG Management — C# Windows Forms

Requisitos: Visual Studio con la carga de trabajo Desarrollo de escritorio de .NET, SDK .NET 8, MySQL 8 y conexión a NuGet para restaurar MySqlConnector 2.3.7.

1. Descomprimir el ZIP y abrir TCG_CSharp.csproj en Visual Studio.
2. Si no existe ya la base tcg_simple, ejecutar base_datos.sql en MySQL Workbench. El script está pensado para una base nueva; si ya ejecutaste el SQL de la versión Java no hace falta volver a ejecutarlo.
3. Editar conexion.txt con los datos de MySQL, especialmente Password. No subir este archivo con credenciales reales a repositorios.
4. F5 para ejecutar. Para editar las ventanas: Presentation > IUPrincipal.cs (clic derecho, Ver diseñador), y lo mismo para los demás formularios.

## Pruebas
- comprador@tcg.es / demo123 (tipo Usuario): comprar una carta.
- revisor@tcg.es / demo123 (tipo Revisor): revisar una incidencia; introducir una causa y, opcionalmente, elegir sanción y destinatario.
- vendedor@tcg.es / demo123 (tipo Usuario): iniciar sesión; sus otros casos no están implementados.
- Registrar un comprador nuevo y comprobar que inicia sesión.

## Estructura
Domain: entidades, DAO y gestores. Persistence: AgenteBD (Singleton, ADO.NET, parámetros SQL). Presentation: Windows Forms con lógica y Designer separados. Las operaciones de compra y revisión se guardan en transacciones.

No hay pagos reales. Los revisores no se registran desde la interfaz pública. Las cuentas de prueba son únicamente para la práctica. Proyecto generado sin posibilidad de compilar o ejecutar WinForms/MySQL en el entorno de creación.
