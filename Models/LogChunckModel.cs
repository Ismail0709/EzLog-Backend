using Microsoft.AspNetCore.Http;

namespace LogViewerApi.Models
{
    public class ChunkUploadDto
    {
        public IFormFile? File { get; set; }
        public string? UploadId { get; set; }
        public string? FileName { get; set; }
        public int ChunkIndex { get; set; }
        public int TotalChunks { get; set; }
    }
}