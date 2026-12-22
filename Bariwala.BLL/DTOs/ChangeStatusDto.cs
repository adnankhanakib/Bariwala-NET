using System.ComponentModel.DataAnnotations;

namespace Bariwala.BLL.DTOs
{
    public class ChangeStatusDto
    {
        [Required(ErrorMessage = "Status is required")]
        [RegularExpression("^(InProgress|Completed|Rejected)$", ErrorMessage = "Status must be InProgress, Completed or Rejected")]
        public string Status { get; set; } = "";

        // Optional
        public int? VendorId { get; set; }
    }
}
