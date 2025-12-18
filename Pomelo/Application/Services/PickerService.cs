using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Pomelo.Application.Dtos;
using Pomelo.Domain.Entities;
using Pomelo.Infrastructure;

namespace Pomelo.Application.Services
{
    public class PickerService : IPickerService
    {
        private readonly ApplicationDbContext _context;
        public PickerService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PickerDto?> GetPickerByIdAsync(string id)
        {
            var picker = await _context.Pickers
                .Include(p => p.AppUser)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (picker == null)
                return null;

            return new PickerDto
            {
                Id = picker.Id,
                DisplayName = picker.AppUser.DisplayName,
                Email = picker.AppUser.Email ?? string.Empty,
                ProjectRole = picker.ProjectRole
            };
        }

        public async Task UpdatePickerAsync(PickerDto dto)
        {
            var picker = await _context.Pickers.FindAsync(dto.Id);
            if (picker == null)
                throw new KeyNotFoundException("Člen nebyl nalezen.");

            picker.ProjectRole = dto.ProjectRole;
            // Tady můžeme měnit i věci v AppUser, pokud by to bylo potřeba
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeletePickerAsync(string id)
        {
            var picker = await _context.Pickers.FindAsync(id);
            if (picker == null)
                return false;

            _context.Pickers.Remove(picker);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<IEnumerable<PickerDto>> GetAllAppUsersAsync()
        {
            var pickers = await _context.Pickers
            .Include(p => p.AppUser)
            .Select(p => new PickerDto
            {
                Id = p.Id,
                DisplayName = p.AppUser.DisplayName,
                Email = p.AppUser.Email ?? string.Empty,
                ProjectRole = p.ProjectRole
            })
            .ToListAsync();

            return pickers;
        }
        public async Task<IEnumerable<PickerDto>> GetAllPickersAsync(string? searchPrijmeni = null, string? searchEmail = null, ProjectRole? searchRole = null)
        {
            var query = _context.Pickers
        .Include(p => p.AppUser)
        .AsQueryable();

            // Filtrování podle příjmení
            if (!string.IsNullOrWhiteSpace(searchPrijmeni))
            {
                query = query.Where(p => p.AppUser.Prijmeni.Contains(searchPrijmeni));
            }

            // Filtrování podle emailu
            if (!string.IsNullOrWhiteSpace(searchEmail))
            {
                query = query.Where(p => p.AppUser.Email.Contains(searchEmail));
            }

            // Filtrování podle role
            if (searchRole.HasValue)
            {
                query = query.Where(p => p.ProjectRole == searchRole.Value);
            }

            return await query.Select(p => new PickerDto
            {
                Id = p.Id,
                DisplayName = p.AppUser.DisplayName,
                Email = p.AppUser.Email ?? string.Empty,
                ProjectRole = p.ProjectRole
            }).ToListAsync();
        }
    }
}
