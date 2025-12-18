using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Pomelo.Application.Dtos;
using Pomelo.Domain.Entities;
using Pomelo.Infrastructure;
using System.Security.Claims;

namespace Pomelo.Application.Services
{
    //    public class AccountService : IAccountService
    //    {
    //        private readonly UserManager<AppUser> _userManager;
    //        private readonly ApplicationDbContext _context;

    //        public AccountService(UserManager<AppUser> userManager, ApplicationDbContext context)
    //        {
    //            _userManager = userManager;
    //            _context = context;
    //        }

    //        public async Task<(bool Success, IEnumerable<string> Errors)> RegisterUserAsync(RegisterDto dto)
    //        {
    //            var user = new AppUser
    //            {
    //                UserName = dto.Email,
    //                Email = dto.Email,
    //                Jmeno = dto.Jmeno,
    //                Prijmeni = dto.Prijmeni,
    //                DisplayName = $"{dto.Jmeno} {dto.Prijmeni}"
    //            };

    //            var result = await _userManager.CreateAsync(user, dto.Password);

    //            if (result.Succeeded)
    //            {
    //                await _userManager.AddToRoleAsync(user, dto.Role);

    //                if (dto.Role == "Member" || dto.Role == "PM")
    //                {
    //                    var picker = new Picker
    //                    {
    //                        Id = user.Id,
    //                        ProjectRole = Domain.Entities.ProjectRole.Developer
    //                    };
    //                    _context.Pickers.Add(picker);
    //                    await _context.SaveChangesAsync();
    //                }
    //                return (true, Enumerable.Empty<string>());
    //            }
    //            return (false, result.Errors.Select(e => e.Description));
    //        }
    //    }
    //}

    public class AccountService : IAccountService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor; // Potřebné pro přihlášení
        private readonly SignInManager<AppUser> _signInManager;

        public AccountService(UserManager<AppUser> userManager, ApplicationDbContext context, IHttpContextAccessor httpContextAccessor, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _signInManager = signInManager;
        }

        public async Task<(bool Success, IEnumerable<string> Errors)> RegisterUserAsync(RegisterDto dto)
        {
            var user = new AppUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                Jmeno = dto.Jmeno,
                Prijmeni = dto.Prijmeni,
                DisplayName = $"{dto.Jmeno} {dto.Prijmeni}"
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (result.Succeeded)
            {
                var projectRole = dto.Role == "PM" ? ProjectRole.ScrumMaster : ProjectRole.Developer;

                var picker = new Picker
                {
                    Id = user.Id,
                    ProjectRole = projectRole
                };

                _context.Pickers.Add(picker);
                await _context.SaveChangesAsync();

                return (true, Enumerable.Empty<string>());
            }
            return (false, result.Errors.Select(e => e.Description));
        }

        public async Task<bool> LoginAsync(string email, string password)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user != null && await _userManager.CheckPasswordAsync(user, password))
            {
                var picker = await _context.Pickers.FirstOrDefaultAsync(p => p.Id == user.Id);

                string roleValue = (picker?.ProjectRole == Domain.Entities.ProjectRole.ScrumMaster) ? "PM" : "Member";

                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Email!),
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim("ProjectRole", roleValue)
        };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                await _httpContextAccessor.HttpContext!.SignInAsync(
                    IdentityConstants.ApplicationScheme,
                    new ClaimsPrincipal(claimsIdentity));

                return true;
            }
            return false;
        }

        public async Task LogoutAsync()
        {
            //await _httpContextAccessor.HttpContext!.SignOutAsync(IdentityConstants.ApplicationScheme);
            await _signInManager.SignOutAsync();
        }
    }
}
