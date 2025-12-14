using Lesson_Final_Azure.Models;

namespace Lesson_Final_Azure.Services
{
    public class RecommendationService
    {
        private readonly CosmosRepository _repo;

        public RecommendationService(CosmosRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<ImageDoc>> GetRecommendedAsync(string userId, int take = 24)
        {
            var profile = await _repo.GetOrCreateProfileAsync(userId);
            var candidates = await _repo.GetRecentPublicImagesAsync(300);

            var fav = profile.favoriteTags.Select(t => t.ToLowerInvariant()).ToHashSet();

            var histTokens = profile.searchHistory
                .SelectMany(q => q.ToLowerInvariant()
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                .Distinct()
                .Take(50)
                .ToHashSet();

            double Score(ImageDoc img)
            {
                var tags = img.tags.Select(t => t.ToLowerInvariant()).ToHashSet();

                int favHits = tags.Count(t => fav.Contains(t));
                int histHits = tags.Count(t => histTokens.Contains(t));

                double score = 0;
                score += favHits * 2.0;
                score += histHits * 1.0;
                score += img.likesCount * 0.15;
                score += (DateTime.UtcNow - img.createdAtUtc).TotalDays < 3 ? 0.5 : 0.0;

                return score;
            }

            if (fav.Count == 0 && histTokens.Count == 0)
            {
                return candidates
                    .OrderByDescending(x => x.likesCount)
                    .ThenByDescending(x => x.createdAtUtc)
                    .Take(take)
                    .ToList();
            }

            return candidates
                .Select(i => (img: i, score: Score(i)))
                .OrderByDescending(x => x.score)
                .ThenByDescending(x => x.img.createdAtUtc)
                .Take(take)
                .Select(x => x.img)
                .ToList();
        }
    }
}
