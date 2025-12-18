using Pomelo.Application.Dtos;
using Pomelo.Domain.Entities;

namespace Pomelo.Application.Services
{
    public interface IPickerService
    {
        Task<IEnumerable<PickerDto>> GetAllAppUsersAsync();
        Task<PickerDto?> GetPickerByIdAsync(string id);
        Task<IEnumerable<PickerDto>> GetAllPickersAsync(string? searchPrijmeni = null, string? searchEmail = null, ProjectRole? searchRole = null);
        Task UpdatePickerAsync(PickerDto dto);
        Task<bool> DeletePickerAsync(string id);
    }
}
