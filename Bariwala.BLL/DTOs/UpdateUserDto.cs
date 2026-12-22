using System.ComponentModel.DataAnnotations;

namespace Bariwala.BLL.DTOs
{
    public class UpdateUserDto
    {
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(50)]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Phone is required")]
        [RegularExpression(@"^01[3-9]\d{8}$", ErrorMessage = "Phone must be like 01712345678")]
        public string Phone { get; set; } = "";
    }
}
