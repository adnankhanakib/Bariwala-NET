using System.ComponentModel.DataAnnotations;

namespace Bariwala.BLL.DTOs
{
    // Amount is not here because it is always the bill total
    public class CreatePaymentDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Bill id is required")]
        public int BillId { get; set; }

        [Required(ErrorMessage = "Method is required")]
        [RegularExpression("^(Cash|Bkash|Nagad|Bank)$", ErrorMessage = "Method must be Cash, Bkash, Nagad or Bank")]
        public string Method { get; set; } = "";
    }
}
