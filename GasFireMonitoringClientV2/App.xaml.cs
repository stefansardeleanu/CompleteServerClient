using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Windows;

namespace GasFireMonitoringClientV2
{
    /// <summary>
    /// Application startup and configuration
    /// This runs when the program starts
    /// </summary>
    public partial class App : Application
    {
        // This holds all our services (like a toolbox)
        private ServiceProvider? _serviceProvider;

        /// <summary>
        /// This runs when the application starts up
        /// </summary>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Set up our services (dependency injection)
            var services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();

            // Create and show the main window
            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        /// <summary>
        /// Configure all the services our application needs
        /// Think of this as setting up our toolbox
        /// </summary>
        private void ConfigureServices(IServiceCollection services)
        {
            // Add basic logging
            services.AddLogging(builder =>
            {
                builder.SetMinimumLevel(LogLevel.Information);
            });

            // Add HTTP client for talking to the server
            services.AddHttpClient("GasFireMonitoringAPI", client =>
            {
                // TODO: We'll set the server URL here later
                client.BaseAddress = new Uri("https://atsdhala2.ddns.net/");
                client.Timeout = TimeSpan.FromSeconds(30);
            });

            // Register our windows
            services.AddTransient<MainWindow>();

            // TODO: We'll add more services here as we build them:
            // - Authentication service
            // - API service  
            // - SignalR service
            // - ViewModels
        }

        /// <summary>
        /// This runs when the application is shutting down
        /// Clean up resources
        /// </summary>
        protected override void OnExit(ExitEventArgs e)
        {
            // Clean up services
            _serviceProvider?.Dispose();
            base.OnExit(e);
        }
    }
}