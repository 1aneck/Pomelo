using Pomelo.Domain.Entities;

namespace Pomelo.Application.Dtos
{
    public class PomeloDto
    {
        public Guid Id
        {
            get; set;
        }
        public string Name { get; set; } = string.Empty;
        public string? Description
        {
            get; set;
        }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public ICollection<WedgeDto>? Wedges { get; set; } = new List<WedgeDto>();
        public ICollection<PickerDto>? Pickers { get; set; } = new List<PickerDto>();
    }
}
