using Lesson_Final_Azure.Models;
using Lesson_Final_Azure.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Lesson_Final_Azure.Services
{
    public class SearchService
    {
        private readonly CosmosRepository _repo;

        public SearchService(CosmosRepository repo) => _repo = repo;

        public Task<List<ImageDoc>> SearchAsync(string q)
        {
            var tokens = q.ToLowerInvariant()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            return _repo.SearchPublicByTagsAsync(tokens);
        }
    }
}
