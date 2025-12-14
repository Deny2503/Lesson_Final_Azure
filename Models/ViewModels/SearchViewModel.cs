namespace Lesson_Final_Azure.Models.ViewModels
{
    public class SearchViewModel
    {
        public string Query { get; set; } = "";
        public List<ImageDoc> Results { get; set; } = new();
        public List<ImageDoc> Recommended { get; set; } = new();
    }
}
