using FolderApi.Models;

namespace FolderApi.Services
{
    public class FolderState
    {
        public FolderNode? RootNode { get; set; }
        public bool isInitialized { get; set; } = false;
    }

    public interface IFolderService
    {
        // public void LoadFolderStructure();
        FolderNode GetFolderStructure();
    }
}