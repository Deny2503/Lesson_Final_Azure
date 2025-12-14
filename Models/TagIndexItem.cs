namespace Lesson_Final_Azure.Models
{
    public class TagIndexItem
    {
        public string id { get; set; } = default!;
        public string tag { get; set; } = default!;
        public string imageId { get; set; } = default!;
        public DateTime createdAtUtc { get; set; } = DateTime.UtcNow;
    }
}
