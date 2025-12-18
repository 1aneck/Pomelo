using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pomelo.Domain.Entities
{
    public class Picker
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string Id { get; set; }
        public AppUser AppUser { get; set; }
        public ProjectRole ProjectRole
        {
            get; set;
        }
        public ICollection<Wedge> Wedges { get; set; } = new List<Wedge>();
        public ICollection<Pomelo> Pomelos { get; set; } = new List<Pomelo>();
    }
}
