using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using MindMapApp.ViewModels;

namespace MindMapApp.Views
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            this.InitializeComponent();

            // Set Mica backdrop
            SystemBackdrop = new MicaBackdrop();

            // Setup custom title bar
            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);

            // Set DataContext
            this.Content.DataContext = App.Current.Services.GetService<MainViewModel>();
        }
    }
}
