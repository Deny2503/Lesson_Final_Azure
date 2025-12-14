using Lesson_Final_Azure.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lesson_Final_Azure.Controllers
{
    public class AdminController : Controller
    {
        private readonly CosmosRepository _repo;

        public AdminController(CosmosRepository repo) => _repo = repo;

        private bool IsAdmin() => (User?.Identity?.Name ?? "demo-user").Equals("admin", StringComparison.OrdinalIgnoreCase);

        public async Task<IActionResult> Moderation()
        {
            if (!IsAdmin()) return Forbid();

            var reports = await _repo.GetOpenReportsAsync();
            var flagged = await _repo.GetFlaggedImagesAsync();

            ViewBag.Reports = reports;
            return View(flagged);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BlockImage(string imageId, string reason)
        {
            if (!IsAdmin()) return Forbid();

            var img = await _repo.GetImageByIdAsync(imageId);
            if (img == null) return NotFound();

            await _repo.BlockImageAsync(img, reason);
            return RedirectToAction("Moderation");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UnblockImage(string imageId)
        {
            if (!IsAdmin()) return Forbid();

            var img = await _repo.GetImageByIdAsync(imageId);
            if (img == null) return NotFound();

            await _repo.UnblockImageAsync(img);
            return RedirectToAction("Moderation");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BanUser(string userId)
        {
            if (!IsAdmin()) return Forbid();
            await _repo.SetUserBannedAsync(userId, true);
            return RedirectToAction("Moderation");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UnbanUser(string userId)
        {
            if (!IsAdmin()) return Forbid();
            await _repo.SetUserBannedAsync(userId, false);
            return RedirectToAction("Moderation");
        }
    }
}
