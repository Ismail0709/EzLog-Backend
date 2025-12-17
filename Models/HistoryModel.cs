using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace HistoryApi.Models
{
    [Table("LogHistory")]
    public class LogHistory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath {get; set; } = string.Empty;
        public DateTime VisitedAt { get; set; } = DateTime.UtcNow;
    }
}