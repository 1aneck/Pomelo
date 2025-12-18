using Pomelo.Application.Dtos;
using Pomelo.Domain.Entities;

namespace Pomelo.Application.Services
{
    public static class WedgeMapper
    {
        public static WedgeDto ToDto(Wedge wedge)
        {
            return new WedgeDto
            {
                Id = wedge.Id,
                Title = wedge.Title,
                Description = wedge.Description,
                Status = wedge.Status,
                Priority = wedge.Priority,
                DueDate = wedge.DueDate,

                PomeloId = wedge.PomeloId,
                PickerId = wedge.PickerId,

                PomeloName = wedge.Pomelo?.Name ?? "Unknown project",
                PickerDisplayName = wedge.Picker?.AppUser?.DisplayName ?? "Not assigned"
            };
        }

        public static Wedge ToEntity(WedgeDto dto)
        {
            return new Wedge
            {
                Id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id,
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,
                Priority = dto.Priority,
                DueDate = dto.DueDate,
                PomeloId = dto.PomeloId,
                PickerId = dto.PickerId
            };
        }

        public static void UpdateEntity(Wedge entity, WedgeDto dto)
        {
            entity.Title = dto.Title;
            entity.Description = dto.Description;
            entity.Status = dto.Status;
            entity.Priority = dto.Priority;
            entity.DueDate = dto.DueDate;
            entity.PomeloId = dto.PomeloId;
            entity.PickerId = dto.PickerId;
        }
    }
}
