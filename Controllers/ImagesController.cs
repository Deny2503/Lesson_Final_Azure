using Lesson_Final_Azure.Models.ViewModels;
using Lesson_Final_Azure.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lesson_Final_Azure.Controllers
{
    public class ImagesController : Controller
    {
        private readonly CosmosRepository _repo;

        public ImagesController(CosmosRepository repo) => _repo = repo;

        public async Task<IActionResult> Details(string imageId)
        {
            if (string.IsNullOrWhiteSpace(imageId))
                return BadRequest("imageId required");

            var img = await _repo.GetImageByIdAsync(imageId);
            if (img == null) return NotFound();

            var userId = GetUserId();

            var vm = new ImageDetailsViewModel
            {
                Image = img,
                Comments = await _repo.GetCommentsAsync(imageId),
                LikedByMe = await _repo.IsLikedAsync(imageId, userId)
            };

            return View(vm);
        }

        private string GetUserId()
            => User?.Identity?.IsAuthenticated == true
                ? (User.Identity!.Name ?? "demo-user")
                : "demo-user";
    }
}
