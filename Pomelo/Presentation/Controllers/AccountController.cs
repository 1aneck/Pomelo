using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Pomelo.Application.Dtos;
using Pomelo.Application.Services;
using Pomelo.Domain.Entities;

namespace Pomelo.Presentation.Controllers
{
    //    public class AccountController : Controller
    //    {
    //        private readonly IAccountService _accountService;

    //        public AccountController(IAccountService accountService)
    //        {
    //            _accountService = accountService;
    //        }
    //        [Authorize(Policy = "RequirePM")]
    //        public IActionResult Register()
    //        {
    //            ViewBag.Roles = new List<string> { "PM", "Member", "Guest" };
    //            return View();
    //        }

    //        [Authorize(Policy = "RequirePM")]
    //        [HttpPost]
    //        [ValidateAntiForgeryToken]
    //        public async Task<IActionResult> Register(RegisterDto dto)
    //        {
    //            if (ModelState.IsValid)
    //            {
    //                var (success, errors) = await _accountService.RegisterUserAsync(dto);

    //                if (success)
    //                {
    //                    return RedirectToAction("Index", "Home");
    //                }

    //                foreach (var error in errors)
    //                {
    //                    ModelState.AddModelError(string.Empty, error);
    //                }
    //            }
    //            ViewBag.Roles = new List<string> { "PM", "Member", "Guest" };
    //            return View(dto);
    //        }
    //    }
    //}

    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly SignInManager<AppUser> _signInManager;

        public AccountController(IAccountService accountService, IHttpContextAccessor httpContextAccessor, SignInManager<AppUser> signInManager)
        {
            _accountService = accountService;
            _httpContextAccessor = httpContextAccessor;
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Email a heslo musí být vyplněny.");
                return View();
            }

            if (await _accountService.LoginAsync(email, password))
            {
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Neplatné přihlašovací údaje.");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            //await _httpContextAccessor.HttpContext!.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [Authorize(Policy = "RequirePM")]
        public IActionResult Register()
        {
            ViewBag.Roles = new List<string> { "PM", "Member" };
            return View();
        }

        [Authorize(Policy = "RequirePM")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (ModelState.IsValid)
            {
                var (success, errors) = await _accountService.RegisterUserAsync(dto);
                if (success)
                    return RedirectToAction("Index", "Home");

                foreach (var error in errors)
                    ModelState.AddModelError(string.Empty, error);
            }
            ViewBag.Roles = new List<string> { "PM", "Member" };
            return View(dto);
        }
    }
}