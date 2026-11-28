using System.Windows;
using Blazing.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using WpfExample.Views;

namespace WpfExample;

/// <summary>
/// Main application class for the WPF Example.
/// </summary>
public partial class App : Application
{
    /// <summary>
    /// Handles the application startup event and configures services.
    /// </summary>
    /// <param name="e">Startup event arguments.</param>
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Configure services using Blazing.Extensions.DependencyInjection
        this.ConfigureServices(services =>
        {
            // Register HttpClient with factory
            services.AddHttpClient("DownloadClient", client =>
            {
                client.Timeout = TimeSpan.FromMinutes(30);
            });

            // Register all services, ViewModels, and Views marked with the AutoRegister attribute (source generated)
            services.Register();
        });

        // Resolve and show main window
        var serviceProvider = this.GetServices();
        var mainWindow = serviceProvider!.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }
}
