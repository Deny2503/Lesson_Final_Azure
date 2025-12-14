namespace Lesson_Final_Azure.Models
{
    public class ReportDoc  
    {
        public string id { get; set; } = default!;
        public string targetType { get; set; } = "image";
        public string targetId { get; set; } = default!;
        public string reporterUserId { get; set; } = default!;
        public string reason { get; set; } = "";
        public DateTime createdAtUtc { get; set; } = DateTime.UtcNow;
        public string status { get; set; } = "open";
    }
}
