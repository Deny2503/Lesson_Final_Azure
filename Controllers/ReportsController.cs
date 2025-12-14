using Lesson_Final_Azure.Models;
using Lesson_Final_Azure.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lesson_Final_Azure.Controllers
{
    public class ReportsController : Controller
    {
        private readonly CosmosRepository _repo;

        public ReportsController(CosmosRepository repo) => _repo = repo;

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReportImage(string imageId, string reason)
        {
            var userId = GetUserId();
            var report = new ReportDoc
            {
                id = Guid.NewGuid().ToString("N"),
                targetType = "image",
                targetId = imageId,
                reporterUserId = userId,
                reason = (reason ?? "").Trim()
            };

            await _repo.CreateReportAsync(report);
            return RedirectToAction("Details", "Images", new { imageId });
        }

        private string GetUserId()
            => User?.Identity?.IsAuthenticated == true
                ? (User.Identity!.Name ?? "demo-user")
                : "demo-user";
    }
}
