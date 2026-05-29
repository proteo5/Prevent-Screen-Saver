using System.Threading;

namespace PreventScreenSaver;

static class Program
{
    private const string MutexName = "PreventScreenSaver.SingleInstance";

    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        using Mutex singleInstanceMutex = new(initiallyOwned: true, MutexName, out bool createdNew);

        if (!createdNew)
        {
            return;
        }

        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        Application.Run(new Form1());
    }
}