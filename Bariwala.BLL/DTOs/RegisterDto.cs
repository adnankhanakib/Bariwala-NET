using System.ComponentModel.DataAnnotations;

namespace Bariwala.BLL.DTOs
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(50)]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [MaxLength(100)]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Phone is required")]
        [RegularExpression(@"^01[3-9]\d{8}$", ErrorMessage = "Phone must be like 01712345678")]
        public string Phone { get; set; } = "";

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long")]
        public string Password { get; set; } = "";

        // Nobody can register as Admin
        [Required(ErrorMessage = "Role is required")]
        [RegularExpression("^(Owner|Tenant)$", ErrorMessage = "Role must be Owner or Tenant")]
        public string Role { get; set; } = "";
    }
}
