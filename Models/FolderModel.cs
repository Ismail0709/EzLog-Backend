using System.Collections.Generic;

namespace FolderApi.Models
{
    public class FolderNode
    {
        public string Name { get; set;} = string.Empty;
        public string FullPath { get; set; } = string.Empty;
        public long? Size { get; set; } = 0;
        public List<FolderNode> Children { get; set;} = new List<FolderNode>();
        public bool isFile { get; set; } = false;
    }
}