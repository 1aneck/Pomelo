using Microsoft.EntityFrameworkCore;
using Pomelo.Application.Dtos;
using Pomelo.Domain.Entities;
using Pomelo.Infrastructure;

namespace Pomelo.Application.Services
{

    public class WedgeService : IWedgeService
    {
        private readonly ApplicationDbContext _context;

        public WedgeService(ApplicationDbContext context)
        {
            _context = context;
        }

        private IQueryable<Wedge> Query()
            => _context.Wedges
                .Include(w => w.Pomelo)
                .Include(w => w.Picker)
                    .ThenInclude(p => p.AppUser);

        public async Task<IEnumerable<WedgeDto>> GetAllWedgesAsync()
        => (await Query().ToListAsync())
                .Select(WedgeMapper.ToDto).OrderByDescending(w=>w.Priority).ThenBy(w=>w.DueDate);

        public async Task<WedgeDto?> GetWedgeByIdAsync(Guid id)
        {
            var wedge = await Query().FirstOrDefaultAsync(w => w.Id == id);
            return wedge == null ? null : WedgeMapper.ToDto(wedge);
        }

        public async Task<IEnumerable<WedgeDto>> GetWedgesByPomeloIdAsync(Guid pomeloId)
            => (await Query().Where(w => w.PomeloId == pomeloId).OrderByDescending(w => w.Priority).ThenBy(w => w.DueDate).ToListAsync())
                .Select(WedgeMapper.ToDto);

        public async Task<Guid> CreateWedgeAsync(WedgeDto dto)
        {
            if (!await _context.Pomelos.AnyAsync(p => p.Id == dto.PomeloId))
                throw new KeyNotFoundException("Pomelo neexistuje.");

            var wedge = WedgeMapper.ToEntity(dto);

            _context.Wedges.Add(wedge);
            await _context.SaveChangesAsync();

            return wedge.Id;
        }

        public async Task UpdateWedgeAsync(WedgeDto dto)
        {
            var wedge = await _context.Wedges.FindAsync(dto.Id)
                ?? throw new KeyNotFoundException();

            WedgeMapper.UpdateEntity(wedge, dto);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteWedgeAsync(Guid id)
        {
            var wedge = await _context.Wedges.FindAsync(id);
            if (wedge == null)
                return false;

            _context.Wedges.Remove(wedge);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
