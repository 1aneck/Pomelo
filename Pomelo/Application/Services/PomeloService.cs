using Microsoft.EntityFrameworkCore;
using Pomelo.Application.Dtos;
using Pomelo.Infrastructure;

namespace Pomelo.Application.Services
{
    public class PomeloService : IPomeloService
    {
        private readonly ApplicationDbContext _context;

        public PomeloService(ApplicationDbContext context)
        {
            _context = context;
        }
        private static PomeloDto MapToDto(Domain.Entities.Pomelo pomelo)
        {
            // POZOR: Při mapování zpět do DTO byste museli načíst i Wedges a Pickers,
            // pro zjednodušení je zde vynechám, nebo použiji zjednodušené DTO

            return new PomeloDto
            {
                Id = pomelo.Id,
                Name = pomelo.Name,
                Description = pomelo.Description,
                CreatedAt = pomelo.CreatedAt,
                // Prozatím ignorujeme Wedges a Pickers, aby nedošlo k chybě (null)
                // U reálné aplikace by zde byla logická projekce do WedgeDto a PickerDto
            };
        }

        private static Domain.Entities.Pomelo MapToEntity(PomeloDto dto)
        {
            return new Domain.Entities.Pomelo
            {
                // Id se nastavuje pouze u Update, u Create necháme Guid.Empty nebo default
                Id = dto.Id != Guid.Empty ? dto.Id : Guid.NewGuid(),
                Name = dto.Name,
                Description = dto.Description,
                CreatedAt = dto.CreatedAt,
                // Při vytváření/úpravě ignorujeme kolekce DTO
            };
        }
        public async Task<Guid> CreatePomeloAsync(PomeloDto dto)
        {
            var pomelo = new Pomelo.Domain.Entities.Pomelo
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Description = dto.Description
            };

            _context.Pomelos.Add(pomelo);
            await _context.SaveChangesAsync();
            return pomelo.Id;
        }

        public async Task<bool> DeletePomeloAsync(Guid id)
        {
            var pomelo = await _context.Pomelos.FindAsync(id);

            if (pomelo == null)
            {
                return false;
            }
            _context.Pomelos.Remove(pomelo);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<PomeloDto>> GetAllPomelosAsync()
        {
            // Projekce do DTO přímo v dotazu pro efektivitu (Query Projection)
            var pomelos = await _context.Pomelos
                                        .Select(p => new PomeloDto
                                        {
                                            Id = p.Id,
                                            Name = p.Name,
                                            Description = p.Description,
                                            CreatedAt = p.CreatedAt
                                        })
                                        .ToListAsync();

            return pomelos;
        }

        public async Task<PomeloDto?> GetPomeloByIdAsync(Guid id)
        {
            //var pomelo = await _context.Pomelos
            //                           .Select(p => new PomeloDto
            //                           {
            //                               Id = p.Id,
            //                               Name = p.Name,
            //                               Description = p.Description,
            //                               CreatedAt = p.CreatedAt,
            //                               // Zde byste mohli načítat detaily Wedge/Picker
            //                               // Např.: Wedges = p.Wedges.Select(w => new WedgeDto { ... }).ToList()
            //                           })
            //                           .FirstOrDefaultAsync(p => p.Id == id);

            //return pomelo;
            var pomelo = await _context.Pomelos
                .Include(p => p.Pickers)
                .Select(p => new PomeloDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    CreatedAt = p.CreatedAt,
                    // Namapujeme lidi do DTO
                    Pickers = p.Pickers.Select(picker => new PickerDto
                    {
                        Id = picker.Id,
                        DisplayName = picker.AppUser.DisplayName,
                        ProjectRole = picker.ProjectRole
                    }).ToList()
                })
                .FirstOrDefaultAsync(p => p.Id == id);

            return pomelo;
        }
        public async Task UpdateProjectTeamAsync(Guid pomeloId, string[] selectedPickerIds)
        {
            var project = await _context.Pomelos
                .Include(p => p.Pickers)
                .FirstOrDefaultAsync(p => p.Id == pomeloId);

            if (project == null)
                return;

            // Vyčistíme stávající členy
            project.Pickers.Clear();

            // Najdeme v DB všechny vybrané lidi a přidáme je do kolekce projektu
            var selectedPickers = await _context.Pickers
                .Where(p => selectedPickerIds.Contains(p.Id))
                .ToListAsync();

            foreach (var picker in selectedPickers)
            {
                project.Pickers.Add(picker);
            }

            await _context.SaveChangesAsync();
        }

        public async Task<PomeloDto> UpdatePomeloAsync(PomeloDto pomeloDto)
        {
            var existingPomelo = await _context.Pomelos.FindAsync(pomeloDto.Id);

            if (existingPomelo == null)
            {
                throw new KeyNotFoundException($"ID {pomeloDto.Id} not found");
            }
            existingPomelo.Name = pomeloDto.Name;
            existingPomelo.Description = pomeloDto.Description;
            await _context.SaveChangesAsync();

            return MapToDto(existingPomelo);
        }
    }
}
