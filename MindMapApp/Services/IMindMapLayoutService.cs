using MindMapApp.Models;

namespace MindMapApp.Services
{
    public interface IMindMapLayoutService
    {
        void LayoutNodes(NodeModel rootNode, double startX, double startY);
    }
}
