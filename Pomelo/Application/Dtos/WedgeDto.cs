using Pomelo.Domain.Entities;

namespace Pomelo.Application.Dtos
{
    public class WedgeDto
    {
        public Guid Id
        {
            get; set;
        }
        public string Title { get; set; } = string.Empty;
        public string? Description
        {
            get; set;
        }
        public WedgeStatus Status
        {
            get; set;
        }
        public WedgePriority Priority
        {
            get; set;
        }
        public DateTimeOffset? DueDate
        {
            get; set;
        }
        public Guid PomeloId
        {
            get; set;
        }
        public string? PickerId
        {
            get; set;
        }
        public string PomeloName { get; set; } = string.Empty;
        public string? PickerDisplayName
        {
            get; set;
        }
    }
}
