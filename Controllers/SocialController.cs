using Lesson_Final_Azure.Models;
using Lesson_Final_Azure.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lesson_Final_Azure.Controllers
{
    public class SocialController : Controller
    {
        private readonly CosmosRepository _repo;

        public SocialController(CosmosRepository repo) => _repo = repo;

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Like(string imageId)
        {
            var userId = GetUserId();

            var img = await _repo.GetImageByIdAsync(imageId);
            if (img == null) return NotFound();

            await _repo.TryAddLikeAsync(img, userId);

            return RedirectToAction("Details", "Images", new { imageId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Comment(string imageId, string text)
        {
            var userId = GetUserId();

            if (string.IsNullOrWhiteSpace(text))
                return RedirectToAction("Details", "Images", new { imageId });

            var img = await _repo.GetImageByIdAsync(imageId);
            if (img == null) return NotFound();

            var c = new CommentDoc
            {
                id = Guid.NewGuid().ToString("N"),
                imageId = imageId,
                userId = userId,
                text = text.Trim()
            };

            await _repo.AddCommentAsync(c);

            return RedirectToAction("Details", "Images", new { imageId });
        }

        private string GetUserId()
            => User?.Identity?.IsAuthenticated == true
                ? (User.Identity!.Name ?? "demo-user")
                : "demo-user";
    }
}
