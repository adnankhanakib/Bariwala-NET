namespace Bariwala.BLL.DTOs
{
    public class PaymentDto
    {
        public int Id { get; set; }
        public int BillId { get; set; }
        public string? FlatNo { get; set; }
        public string? Month { get; set; }
        public decimal Amount { get; set; }
        public string Method { get; set; } = "";
        public DateTime PaidAt { get; set; }
    }
}
