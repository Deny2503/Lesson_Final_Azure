using Lesson_Final_Azure.Models.ViewModels;
using Lesson_Final_Azure.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lesson_Final_Azure.Controllers
{
    public class SearchController : Controller
    {
        private readonly CosmosRepository _repo;
        private readonly RecommendationService _reco;

        public SearchController(CosmosRepository repo, RecommendationService reco)
        {
            _repo = repo;
            _reco = reco;
        }

        public async Task<IActionResult> Index(string? q)
        {
            var userId = GetUserId();

            var vm = new SearchViewModel { Query = q ?? "" };

            if (!string.IsNullOrWhiteSpace(q))
            {
                await _repo.AppendSearchAsync(userId, q);

                var tokens = q.ToLowerInvariant()
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Distinct()
                    .Take(5)
                    .ToArray();

                var map = new Dictionary<string, int>();

                foreach (var t in tokens)
                {
                    var ids = await _repo.GetImageIdsByTagAsync(t, take: 200);
                    foreach (var id in ids)
                    {
                        map.TryGetValue(id, out var s);
                        map[id] = s + 1;
                    }
                }

                var topIds = map
                    .OrderByDescending(kv => kv.Value)
                    .Take(80)
                    .Select(kv => kv.Key)
                    .ToList();

                var imgs = await _repo.GetImagesByImageIdsAsync(topIds, take: 30);

                var scoreDict = map;
                vm.Results = imgs
                    .OrderByDescending(i => scoreDict.TryGetValue(i.imageId, out var sc) ? sc : 0)
                    .ThenByDescending(i => i.likesCount)
                    .ToList();
            }

            return View(vm);
        }

        private string GetUserId()
            => User?.Identity?.IsAuthenticated == true
                ? (User.Identity!.Name ?? "demo-user")
                : "demo-user";
    }
}
