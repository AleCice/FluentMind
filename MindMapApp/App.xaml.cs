using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using MindMapApp.Services;
using MindMapApp.ViewModels;
using MindMapApp.Views;
using System;

namespace MindMapApp
{
    public partial class App : Application
    {
        public new static App Current => (App)Application.Current;
        public IServiceProvider Services { get; }
        private Window m_window;

        public App()
        {
            this.InitializeComponent();

            Services = ConfigureServices();
        }

        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            m_window = new MainWindow();
            m_window.Activate();
        }

        private static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            // Services
            services.AddSingleton<IFileService, JsonFileService>();
            services.AddSingleton<IMindMapLayoutService, BoundingBoxLayoutService>();

            // ViewModels
            services.AddTransient<MainViewModel>();
            services.AddTransient<MapViewModel>();

            return services.BuildServiceProvider();
        }
    }
}
