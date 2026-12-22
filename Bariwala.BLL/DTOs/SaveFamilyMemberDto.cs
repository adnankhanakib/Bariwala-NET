using System.ComponentModel.DataAnnotations;

namespace Bariwala.BLL.DTOs
{
    // Used for both create and update
    public class SaveFamilyMemberDto
    {
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(50)]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Relationship is required")]
        [MaxLength(30)]
        public string Relationship { get; set; } = "";

        // Optional, a child may not have a phone
        [RegularExpression(@"^01[3-9]\d{8}$", ErrorMessage = "Phone must be like 01712345678")]
        public string? Phone { get; set; }
    }
}
