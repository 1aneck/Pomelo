using System.ComponentModel.DataAnnotations;

namespace Pomelo.Application.Dtos
{
    public class RegisterDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        [StringLength(100, ErrorMessage = "Heslo musí mít minimálně {2} a maximálně {1} znaků.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Hesla se neshodují.")]
        public string ConfirmPassword { get; set; } = string.Empty;
        [Required]
        public string Jmeno { get; set; } = string.Empty;
        [Required]
        public string Prijmeni { get; set; } = string.Empty;
        [Required]
        public string Role { get; set; } = string.Empty;
    }
}
