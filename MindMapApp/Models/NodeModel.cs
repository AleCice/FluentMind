using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace MindMapApp.Models
{
    public partial class NodeModel : ObservableObject
    {
        [ObservableProperty]
        private string id;

        [ObservableProperty]
        private string text;

        [ObservableProperty]
        private double x;

        [ObservableProperty]
        private double y;

        [ObservableProperty]
        private double width;

        [ObservableProperty]
        private double height;

        [ObservableProperty]
        private bool isSelected;

        [ObservableProperty]
        private string color;

        public ObservableCollection<NodeModel> Children { get; } = new ObservableCollection<NodeModel>();

        public NodeModel(string id, string text = "New Node")
        {
            Id = id;
            Text = text;
            Width = 120;
            Height = 60;
            Color = "#FF003366"; // Navy blue default
        }
    }
}
