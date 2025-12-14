namespace Lesson_Final_Azure.Models.ViewModels
{
    public class ImageDetailsViewModel
    {
        public ImageDoc? Image { get; set; }
        public List<CommentDoc> Comments { get; set; } = new();
        public bool LikedByMe { get; set; }
        public string? Error { get; set; }
        public string? NewComment { get; set; }
    }
}
