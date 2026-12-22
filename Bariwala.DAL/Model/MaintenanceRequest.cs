using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bariwala.DAL.Model
{
    [Table("maintenance_requests")]
    public class MaintenanceRequest
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(100)]
        public string Title { get; set; } = "";

        [MaxLength(500)]
        public string Description { get; set; } = "";

        [MaxLength(20)]
        public string Status { get; set; } = RequestStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int FlatId { get; set; }
        public Flat? Flat { get; set; }

        public int TenantId { get; set; }
        public User? Tenant { get; set; }

        public int? VendorId { get; set; }
        public Vendor? Vendor { get; set; }
    }
}
