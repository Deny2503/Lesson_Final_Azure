namespace Lesson_Final_Azure.Models.ViewModels
{
    public class MyCollectionsViewModel
    {
        public List<CollectionDoc> Collections { get; set; } = new();
        public string? Message { get; set; }
    }
}
