namespace Lesson_Final_Azure.Models
{
    public class LikeDoc
    {
        public string id { get; set; } = default!;
        public string imageId { get; set; } = default!;
        public string userId { get; set; } = default!;
        public DateTime createdAtUtc { get; set; } = DateTime.UtcNow;
    }
}
