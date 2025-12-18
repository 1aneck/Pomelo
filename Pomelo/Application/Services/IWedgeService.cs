using Pomelo.Application.Dtos;

namespace Pomelo.Application.Services
{
    public interface IWedgeService
    {
        Task<IEnumerable<WedgeDto>> GetAllWedgesAsync();
        Task<WedgeDto?> GetWedgeByIdAsync(Guid id);
        Task<IEnumerable<WedgeDto>> GetWedgesByPomeloIdAsync(Guid pomeloId);
        Task<Guid> CreateWedgeAsync(WedgeDto dto);
        Task UpdateWedgeAsync(WedgeDto dto);
        Task<bool> DeleteWedgeAsync(Guid id);

    }
}
