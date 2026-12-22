using System.ComponentModel.DataAnnotations;

namespace Bariwala.BLL.DTOs
{
    public class UpdateBillDto
    {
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
