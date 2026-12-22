using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bariwala.DAL.Model
{
    [Table("flats")]
    [Index(nameof(FlatNo), nameof(Address), IsUnique = true)]
    public class Flat
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(10)]
        public string FlatNo { get; set; } = "";

        [MaxLength(100)]
        public string Address { get; set; } = "";

        public int Bedrooms { get; set; }

        [Precision(10, 2)]
        public decimal Rent { get; set; }

        public int OwnerId { get; set; }
        public User? Owner { get; set; }

        // null means the flat is empty
        public int? TenantId { get; set; }
        public User? Tenant { get; set; }
    }
}
