using MindMapApp.Models;
using System.Threading.Tasks;

namespace MindMapApp.Services
{
    public interface IFileService
    {
        Task SaveMapAsync(NodeModel rootNode, string filePath);
        Task<NodeModel> LoadMapAsync(string filePath);
        Task ExportToPngAsync(object canvasOrElement, string filePath);
    }
}
