namespace Lesson_Final_Azure.Models
{
    public class ImageDoc
    {
        public string id { get; set; } = default!;
        public string imageId { get; set; } = default!;
        public string ownerId { get; set; } = default!;
        public string blobUrl { get; set; } = default!;
        public List<string> tags { get; set; } = new();
        public string title { get; set; } = "";
        public bool isPublic { get; set; } = true;

        public double adultScore { get; set; }
        public double racyScore { get; set; }

        public int likesCount { get; set; } = 0;
        public DateTime createdAtUtc { get; set; } = DateTime.UtcNow;
        public bool isBlocked { get; set; } = false;
        public string blockedReason { get; set; } = "";
    }
}
