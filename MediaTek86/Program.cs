using MediaTek86.controleur;
using MediaTek86.vue;

namespace MediaTek86;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        
        Controle controle = new Controle();
        Application.Run(new FrmAuthentification(controle));
    }    
}