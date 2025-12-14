using Lesson_Final_Azure.Models;
using Lesson_Final_Azure.Models.ViewModels;
using Lesson_Final_Azure.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lesson_Final_Azure.Controllers
{
    public class UploadController : Controller
    {
        private readonly VisionModerationService _vision;
        private readonly BlobStorageService _blob;
        private readonly CosmosRepository _repo;

        public UploadController(VisionModerationService vision, BlobStorageService blob, CosmosRepository repo)
        {
            _vision = vision;
            _blob = blob;
            _repo = repo;
        }

        [HttpGet]
        public IActionResult Index() => View(new UploadViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(UploadViewModel vm)
        {
            if (vm.File == null || vm.File.Length == 0)
            {
                vm.Error = "Файл не вибрано.";
                return View(vm);
            }

            var userId = GetUserId();

            var profile = await _repo.GetOrCreateProfileAsync(userId);
            if (profile.isBanned) return Forbid();

            using var ms = new MemoryStream();
            await vm.File.CopyToAsync(ms);
            ms.Position = 0;

            var (adult, racy, tags) = await _vision.CheckAsync(ms);
            if (adult > 0.5 || racy > 0.5)
            {
                vm.Error = $"Зображення відхилено. Adult={adult:F2}, Racy={racy:F2}";
                return View(vm);
            }

            ms.Position = 0;
            var safeName = $"{Guid.NewGuid():N}_{Path.GetFileName(vm.File.FileName)}";
            var url = await _blob.UploadAsync(ms, safeName, vm.File.ContentType);

            var img = new ImageDoc
            {
                id = Guid.NewGuid().ToString("N"),
                imageId = Guid.NewGuid().ToString("N"),
                ownerId = userId,
                blobUrl = url,
                title = vm.Title ?? "",
                tags = tags.Select(t => t!.ToLowerInvariant()).Distinct().ToList(),
                isPublic = vm.IsPublic,
                adultScore = adult,
                racyScore = racy
            };

            await _repo.CreateImageAsync(img);

            vm.Success = "Завантажено ✅";
            vm.UploadedUrl = url;
            vm.Tags = img.tags;

            return View(vm);
        }

        private string GetUserId()
            => User?.Identity?.IsAuthenticated == true
                ? (User.Identity!.Name ?? "demo-user")
                : "demo-user";

    }
}
