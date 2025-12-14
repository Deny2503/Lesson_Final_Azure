namespace Lesson_Final_Azure.Models
{
    public class CollectionDoc
    {
        public string id { get; set; } = default!;
        public string collectionId { get; set; } = default!;
        public string ownerId { get; set; } = default!;
        public string name { get; set; } = "";
        public string description { get; set; } = "";
        public bool isPublic { get; set; } = false;
        public List<string> imageIds { get; set; } = new();
        public DateTime createdAtUtc { get; set; } = DateTime.UtcNow;
        public bool isBlocked { get; set; } = false;
        public string blockedReason { get; set; } = "";

    }
}
