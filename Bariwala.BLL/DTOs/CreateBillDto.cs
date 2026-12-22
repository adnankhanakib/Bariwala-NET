using System.ComponentModel.DataAnnotations;

namespace Bariwala.BLL.DTOs
{
    // Rent is not here because it comes from the flat
    public class CreateBillDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Flat id is required")]
        public int FlatId { get; set; }

        [Required(ErrorMessage = "Month is required")]
        [RegularExpression(@"^20\d{2}-(0[1-9]|1[0-2])$", ErrorMessage = "Month must be like 2026-12")]
        public string Month { get; set; } = "";

        [Range(0, 1000000)]
        public decimal Gas { get; set; }

        [Range(0, 1000000)]
        public decimal Water { get; set; }

        [Range(0, 1000000)]
        public decimal Electricity { get; set; }

        [Required(ErrorMessage = "Due date is required")]
        public DateOnly? DueDate { get; set; }
    }
}
