using CommunityToolkit.Mvvm.ComponentModel;

namespace MindMapApp.Models
{
    public partial class RelationshipModel : ObservableObject
    {
        [ObservableProperty]
        private NodeModel source;

        [ObservableProperty]
        private NodeModel target;

        [ObservableProperty]
        private string label;

        public RelationshipModel(NodeModel source, NodeModel target)
        {
            Source = source;
            Target = target;
        }
    }
}
