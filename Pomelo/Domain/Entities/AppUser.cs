using Microsoft.AspNetCore.Identity;

namespace Pomelo.Domain.Entities
{
    public class AppUser : IdentityUser
    {
        public string Jmeno { get; set; } = string.Empty;
        public string Prijmeni { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public Picker? PickerProfile
        {
            get; set;
        }
    }
}
