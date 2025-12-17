


namespace LogViewerApi.Models
{
    public class LogEntry
    {
        public string UploadId { get; set; } = "LiveView";
        public int OriginalLineId { get; set; }
        public string? Timestamp { get; set;}
        public string? Level { get; set; }
        public string? Thread { get; set; }
        public string? Logger { get; set; }   
        public string? Summary { get; set; }
        public string? Details { get; set; }
        public string? StackTrace { get; set; }
        public string? RequestPayload { get; set; }
        public string? ResponsePayload { get; set; }  
        public string? MetaData { get; set; }

    }
}