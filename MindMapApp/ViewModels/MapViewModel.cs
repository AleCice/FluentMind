using CommunityToolkit.Mvvm.ComponentModel;
using MindMapApp.Models;
using MindMapApp.Services;
using System.Collections.ObjectModel;

namespace MindMapApp.ViewModels
{
    public partial class MapViewModel : ObservableObject
    {
        private readonly IMindMapLayoutService _layoutService;

        [ObservableProperty]
        private ObservableCollection<NodeModel> nodes = new ObservableCollection<NodeModel>();

        [ObservableProperty]
        private NodeModel rootNode;

        public MapViewModel(IMindMapLayoutService layoutService)
        {
            _layoutService = layoutService;
            InitializeSampleMap();
        }

        private void InitializeSampleMap()
        {
            RootNode = new NodeModel("root", "Project Alpha");

            var child1 = new NodeModel("c1", "Design");
            var child2 = new NodeModel("c2", "Development");
            var child3 = new NodeModel("c3", "Marketing");

            child1.Children.Add(new NodeModel("c1-1", "UI Mockups"));
            child1.Children.Add(new NodeModel("c1-2", "User Research"));

            child2.Children.Add(new NodeModel("c2-1", "Frontend"));
            child2.Children.Add(new NodeModel("c2-2", "Backend API"));
            child2.Children.Add(new NodeModel("c2-3", "Database"));

            RootNode.Children.Add(child1);
            RootNode.Children.Add(child2);
            RootNode.Children.Add(child3);

            // Apply layout starting roughly in the center
            _layoutService.LayoutNodes(RootNode, 500, 2000); // 2000 is vertical center of our 4000x4000 canvas

            Nodes.Add(RootNode);
        }
    }
}
