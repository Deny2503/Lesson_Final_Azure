namespace Lesson_Final_Azure.Models.ViewModels
{
    public class UploadViewModel
    {
        public IFormFile? File { get; set; }
        public string? Title { get; set; }
        public bool IsPublic { get; set; } = true;

        public string? Error { get; set; }
        public string? Success { get; set; }
        public string? UploadedUrl { get; set; }
        public List<string> Tags { get; set; } = new();
    }
}
