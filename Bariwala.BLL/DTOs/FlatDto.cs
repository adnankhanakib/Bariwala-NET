namespace Bariwala.BLL.DTOs
{
    public class FlatDto
    {
        public int Id { get; set; }
        public string FlatNo { get; set; } = "";
        public string Address { get; set; } = "";
        public int Bedrooms { get; set; }
        public decimal Rent { get; set; }
        public int OwnerId { get; set; }
        public string? OwnerName { get; set; }
        public int? TenantId { get; set; }
        public string? TenantName { get; set; }
    }
}
