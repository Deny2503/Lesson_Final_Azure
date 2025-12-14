namespace Lesson_Final_Azure.Models
{
    public class UserProfileDoc
    {
        public string id { get; set; } = default!;
        public string userId { get; set; } = default!;
        public string displayName { get; set; } = "";
        public List<string> favoriteTags { get; set; } = new();
        public List<string> searchHistory { get; set; } = new();
        public bool isBanned { get; set; } = false;
        public string role { get; set; } = "user";
        public DateTime updatedAtUtc { get; set; } = DateTime.UtcNow;

    }
}
