namespace Lesson_Final_Azure.Models.ViewModels
{
    public class PublicCollectionsViewModel
    {
        public string Query { get; set; } = "";
        public List<CollectionDoc> Results { get; set; } = new();
    }
}
