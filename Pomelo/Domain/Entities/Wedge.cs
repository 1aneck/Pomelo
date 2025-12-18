namespace Pomelo.Domain.Entities
{
    public class Wedge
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

        // vztahy
        public Guid PomeloId
        {
            get; set;
        }
        public Pomelo Pomelo { get; set; } = null!;

        public string? PickerId
        {
            get; set;
        }
        public Picker? Picker
        {
            get; set;
        }
    }
}
