using Pomelo.Application.Dtos;

namespace Pomelo.Application.Services
{
    public interface IAccountService
    {
        Task<(bool Success, IEnumerable<string> Errors)> RegisterUserAsync(RegisterDto dto);
        Task<bool> LoginAsync(string email, string password);
        Task LogoutAsync();
    }
}
