namespace Bariwala.BLL.DTOs
{
    public class BillDto
    {
        public int Id { get; set; }
        public int FlatId { get; set; }
        public string? FlatNo { get; set; }
        public string? TenantName { get; set; }
        public string Month { get; set; } = "";
        public decimal Rent { get; set; }
        public decimal Gas { get; set; }
        public decimal Water { get; set; }
        public decimal Electricity { get; set; }
        public decimal Total { get; set; }
        public DateOnly DueDate { get; set; }
        public bool IsPaid { get; set; }
    }
}
