using Pomelo.Application.Dtos;

namespace Pomelo.Application.Services
{
    public interface IPomeloService
    {
        Task<Guid> CreatePomeloAsync(PomeloDto dto);
        Task<IEnumerable<PomeloDto>> GetAllPomelosAsync();
        Task<PomeloDto?> GetPomeloByIdAsync(Guid id);
        Task<PomeloDto> UpdatePomeloAsync(PomeloDto pomeloDto);
        Task<bool> DeletePomeloAsync(Guid id);
        Task UpdateProjectTeamAsync(Guid pomeloId, string[] selectedPickerIds);
    }
}
