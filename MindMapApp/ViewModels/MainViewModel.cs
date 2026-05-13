using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;

namespace MindMapApp.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private MapViewModel mapViewModel;

        public MainViewModel()
        {
            MapViewModel = App.Current.Services.GetService<MapViewModel>();
        }
    }
}
