using System.Security.Claims;
using Lesson_Final_Azure.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lesson_Final_Azure.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly CosmosRepository _repo;

        public AccountController(CosmosRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string? returnUrl = null)
        {
            username = (username ?? "").Trim();

            if (string.IsNullOrWhiteSpace(username))
            {
                ViewBag.Error = "Введите имя пользователя";
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            var profile = await _repo.GetOrCreateProfileAsync(username, displayName: username);

            if (profile.isBanned)
            {
                ViewBag.Error = "Этот пользователь заблокирован администратором.";
                return View();
            }

            await SignInAsync(username);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Search");
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string username, string displayName)
        {
            username = (username ?? "").Trim();
            displayName = (displayName ?? "").Trim();

            if (string.IsNullOrWhiteSpace(username))
            {
                ViewBag.Error = "Username обязателен";
                return View();
            }

            var profile = await _repo.GetOrCreateProfileAsync(username, displayName: displayName.Length > 0 ? displayName : username);

            if (profile.isBanned)
            {
                ViewBag.Error = "Этот пользователь заблокирован администратором.";
                return View();
            }

            await SignInAsync(username);
            return RedirectToAction("Index", "Search");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        public IActionResult Denied() => Content("Access denied.");

        private async Task SignInAsync(string username)
        {
            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, username)
        };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        }
    }
}