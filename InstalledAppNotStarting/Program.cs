using System.Windows;
using CommandLine;

#if DEBUG
using Windows.Win32;
#endif

namespace InstalledAppNotStarting;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        AppDomain.CurrentDomain.UnhandledException += UnhandledExceptionHandler;

        Parser
            .Default.ParseArguments<CLIOptions>(args)
            .WithParsed(cliOptions =>
            {
                // Release now builds with WinEXE subsystem, so no console is allocated by default
#if DEBUG

                    PInvoke.FreeConsole();
#endif
                new App(cliOptions).Run();
            });
    }

    private static void UnhandledExceptionHandler(object sender, UnhandledExceptionEventArgs e)
    {
        MessageBox.Show(
            $"Un unhandled exception occurred:\n\n{e}",
            "Unhandled Exception",
            MessageBoxButton.OK,
            MessageBoxImage.Error
        );
    }
}
