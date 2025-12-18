using Pomelo.Domain.Entities;

namespace Pomelo.Application.Dtos
{
    public class PickerDto
    {
        public string Id { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public ProjectRole ProjectRole
        {
            get; set;
        }
    }
}
