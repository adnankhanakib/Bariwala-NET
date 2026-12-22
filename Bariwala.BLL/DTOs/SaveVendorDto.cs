using System.ComponentModel.DataAnnotations;

namespace Bariwala.BLL.DTOs
{
    // Used for both create and update
    public class SaveVendorDto
    {
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(50)]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Phone is required")]
        [RegularExpression(@"^01[3-9]\d{8}$", ErrorMessage = "Phone must be like 01712345678")]
        public string Phone { get; set; } = "";

        [Required(ErrorMessage = "Service type is required")]
        [MaxLength(50)]
        public string ServiceType { get; set; } = "";
    }
}
