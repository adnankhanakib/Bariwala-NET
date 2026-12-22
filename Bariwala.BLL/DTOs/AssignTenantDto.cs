using System.ComponentModel.DataAnnotations;

namespace Bariwala.BLL.DTOs
{
    public class AssignTenantDto
    {
        [Required(ErrorMessage = "Tenant email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string TenantEmail { get; set; } = "";
    }
}
