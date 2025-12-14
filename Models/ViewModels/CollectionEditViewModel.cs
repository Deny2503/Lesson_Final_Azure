namespace Lesson_Final_Azure.Models.ViewModels
{
    public class CollectionEditViewModel
    {
        public string? CollectionId { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public bool IsPublic { get; set; } = false;

        public string? Error { get; set; }
        public string? Success { get; set; }
    }
}
