using TCG_CSharp.Presentation;
namespace TCG_CSharp;
internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new IUPrincipal());
    }
}
