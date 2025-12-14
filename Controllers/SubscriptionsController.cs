using Lesson_Final_Azure.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lesson_Final_Azure.Controllers
{
    public class SubscriptionsController : Controller
    {
        private readonly CosmosRepository _repo;

        public SubscriptionsController(CosmosRepository repo) => _repo = repo;

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Subscribe(string collectionId)
        {
            var userId = GetUserId();
            await _repo.TrySubscribeAsync(collectionId, userId);
            return RedirectToAction("Public", "Collections");
        }

        public async Task<IActionResult> My()
        {
            var userId = GetUserId();
            var subs = await _repo.GetMySubscriptionsAsync(userId);
            return View(subs);
        }

        private string GetUserId()
            => User?.Identity?.IsAuthenticated == true
                ? (User.Identity!.Name ?? "demo-user")
                : "demo-user";
    }
}
