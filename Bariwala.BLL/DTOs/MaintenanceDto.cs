namespace Bariwala.BLL.DTOs
{
    public class MaintenanceDto
    {
        public int Id { get; set; }
        public int FlatId { get; set; }
        public string? FlatNo { get; set; }
        public string? TenantName { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Status { get; set; } = "";
        public int? VendorId { get; set; }
        public string? VendorName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
