using System.ComponentModel.DataAnnotations;

namespace Bariwala.BLL.DTOs
{
    // Used for both create and update
    public class SaveFlatDto
    {
        [Required(ErrorMessage = "Flat number is required")]
        [MaxLength(10)]
        public string FlatNo { get; set; } = "";

        [Required(ErrorMessage = "Address is required")]
        [MaxLength(100)]
        public string Address { get; set; } = "";

        [Range(1, 20, ErrorMessage = "Bedrooms must be between 1 and 20")]
        public int Bedrooms { get; set; }

        [Range(1, 1000000, ErrorMessage = "Rent must be between 1 and 1000000")]
        public decimal Rent { get; set; }
    }
}
