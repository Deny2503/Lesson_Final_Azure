namespace Lesson_Final_Azure.Models
{
    public class SubscriptionDoc
    {
        public string id { get; set; } = default!;
        public string collectionId { get; set; } = default!;
        public string userId { get; set; } = default!;
        public DateTime createdAtUtc { get; set; } = DateTime.UtcNow;
    }
}
