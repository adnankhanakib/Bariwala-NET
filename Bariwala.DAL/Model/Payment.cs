using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bariwala.DAL.Model
{
    [Table("payments")]
    public class Payment
    {
        [Key]
        public int Id { get; set; }

        [Precision(10, 2)]
        public decimal Amount { get; set; }

        // Cash, Bkash, Nagad or Bank
        [MaxLength(10)]
        public string Method { get; set; } = "";

        public DateTime PaidAt { get; set; } = DateTime.Now;

        public int BillId { get; set; }
        public Bill? Bill { get; set; }
    }
}
