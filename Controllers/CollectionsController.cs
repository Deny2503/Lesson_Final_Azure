using Lesson_Final_Azure.Models;
using Lesson_Final_Azure.Models.ViewModels;
using Lesson_Final_Azure.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lesson_Final_Azure.Controllers
{
    public class CollectionsController : Controller
    {
        private readonly CosmosRepository _repo;

        public CollectionsController(CosmosRepository repo) => _repo = repo;

        public async Task<IActionResult> My()
        {
            var userId = GetUserId();
            var vm = new MyCollectionsViewModel
            {
                Collections = await _repo.GetMyCollectionsAsync(userId)
            };
            return View(vm);
        }

        [HttpGet]
        public IActionResult Create() => View("Edit", new CollectionEditViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CollectionEditViewModel vm)
        {
            var userId = GetUserId();

            if (string.IsNullOrWhiteSpace(vm.Name))
            {
                vm.Error = "Name is required";
                return View("Edit", vm);
            }

            var col = new CollectionDoc
            {
                id = Guid.NewGuid().ToString("N"),
                collectionId = Guid.NewGuid().ToString("N"),
                ownerId = userId,
                name = vm.Name.Trim(),
                description = vm.Description?.Trim() ?? "",
                isPublic = vm.IsPublic
            };

            await _repo.UpsertCollectionAsync(col);

            return RedirectToAction("My");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string collectionId)
        {
            var userId = GetUserId();
            var col = await _repo.GetCollectionAsync(userId, collectionId);
            if (col == null) return NotFound();

            var vm = new CollectionEditViewModel
            {
                CollectionId = col.collectionId,
                Name = col.name,
                Description = col.description,
                IsPublic = col.isPublic
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CollectionEditViewModel vm)
        {
            var userId = GetUserId();
            if (string.IsNullOrWhiteSpace(vm.CollectionId)) return BadRequest();

            var col = await _repo.GetCollectionAsync(userId, vm.CollectionId);
            if (col == null) return NotFound();

            col.name = vm.Name.Trim();
            col.description = vm.Description?.Trim() ?? "";
            col.isPublic = vm.IsPublic;

            await _repo.UpsertCollectionAsync(col);

            return RedirectToAction("My");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string collectionId)
        {
            var userId = GetUserId();
            var col = await _repo.GetCollectionAsync(userId, collectionId);
            if (col == null) return NotFound();

            await _repo.DeleteCollectionAsync(col);
            return RedirectToAction("My");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddImage(string collectionId, string imageId)
        {
            var userId = GetUserId();
            await _repo.AddImageToCollectionAsync(userId, collectionId, imageId);
            return RedirectToAction("Details", "Images", new { imageId });
        }

        [HttpGet]
        public async Task<IActionResult> Public(string? q)
        {
            var vm = new PublicCollectionsViewModel { Query = q ?? "" };

            if (!string.IsNullOrWhiteSpace(q))
            {
                var tokens = q.ToLowerInvariant()
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                vm.Results = await _repo.SearchPublicCollectionsAsync(tokens);
            }

            return View(vm);
        }

        private string GetUserId()
            => User?.Identity?.IsAuthenticated == true
                ? (User.Identity!.Name ?? "demo-user")
                : "demo-user";
    }
}
