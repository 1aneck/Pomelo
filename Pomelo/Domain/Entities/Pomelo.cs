namespace Pomelo.Domain.Entities
{
    public class Pomelo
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
        public DateTimeOffset CreatedAt
        {
            get; set;
        } = DateTimeOffset.UtcNow;

        public ICollection<Wedge> Wedges { get; set; } = new List<Wedge>();
        public ICollection<Picker> Pickers { get; set; } = new List<Picker>();
    }
}
