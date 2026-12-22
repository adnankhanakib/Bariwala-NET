using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bariwala.DAL.Model
{
    [Table("bills")]
    [Index(nameof(FlatId), nameof(Month), IsUnique = true)]
    public class Bill
    {
        [Key]
        public int Id { get; set; }

        // Example: 2026-12
        [MaxLength(7)]
        public string Month { get; set; } = "";

        [Precision(10, 2)]
        public decimal Rent { get; set; }

        [Precision(10, 2)]
        public decimal Gas { get; set; }

        [Precision(10, 2)]
        public decimal Water { get; set; }

        [Precision(10, 2)]
        public decimal Electricity { get; set; }

        public DateOnly DueDate { get; set; }

        // Calculated, not saved in the database
        [NotMapped]
        public decimal Total => Rent + Gas + Water + Electricity;

        public int FlatId { get; set; }
        public Flat? Flat { get; set; }

        // The tenant who lived in the flat when the bill was made
        public int TenantId { get; set; }
        public User? Tenant { get; set; }

        // null means the bill is not paid yet
        public Payment? Payment { get; set; }
    }
}
