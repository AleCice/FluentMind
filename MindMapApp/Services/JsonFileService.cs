using MindMapApp.Models;
using Newtonsoft.Json;
using System.IO;
using System.Threading.Tasks;

namespace MindMapApp.Services
{
    public class JsonFileService : IFileService
    {
        public async Task SaveMapAsync(NodeModel rootNode, string filePath)
        {
            var json = JsonConvert.SerializeObject(rootNode, Formatting.Indented);
            await File.WriteAllTextAsync(filePath, json);
        }

        public async Task<NodeModel> LoadMapAsync(string filePath)
        {
            if (!File.Exists(filePath)) return null;
            var json = await File.ReadAllTextAsync(filePath);
            return JsonConvert.DeserializeObject<NodeModel>(json);
        }

        public Task ExportToPngAsync(object canvasOrElement, string filePath)
        {
            // Placeholder for RenderTargetBitmap logic in View/ViewModel integration
            return Task.CompletedTask;
        }
    }
}
