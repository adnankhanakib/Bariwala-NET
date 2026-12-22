using System.ComponentModel.DataAnnotations;

namespace Bariwala.BLL.DTOs
{
    // Used for both create and update
    public class SaveMaintenanceDto
    {
        [Required(ErrorMessage = "Title is required")]
        [MaxLength(100)]
        public string Title { get; set; } = "";

        [Required(ErrorMessage = "Description is required")]
        [MaxLength(500)]
        public string Description { get; set; } = "";
    }
}
