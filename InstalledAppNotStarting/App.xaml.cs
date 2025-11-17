using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Configuration;
using System.Data;
using System.Windows;

namespace InstalledAppNotStarting
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private readonly CLIOptions _cliOptions;

        public App(CLIOptions cliOptions)
            : base()
        {
            _cliOptions = cliOptions;
            InitializeComponent();
        }

        public IServiceProvider ServiceProvider { get; private set; } = null!; // initialized on App startup, so assume it's correct

        public new MainWindow MainWindow
        {
            get => (MainWindow)base.MainWindow;
            set => base.MainWindow = value;
        }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            var hostBuilder = Host.CreateApplicationBuilder();

            var host = hostBuilder.Build();
            ServiceProvider = host.Services;

            try
            {
                var mainWindow = new MainWindow();
                MainWindow = mainWindow;

                host.Start();

                mainWindow.ShowDialog();
            }
            finally
            {
                host.StopAsync().GetAwaiter().GetResult();
            }
        }
    }
}
