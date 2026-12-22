using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bariwala.DAL.Model
{
    [Table("family_members")]
    public class FamilyMember
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(50)]
        public string Name { get; set; } = "";

        [MaxLength(30)]
        public string Relationship { get; set; } = "";

        [MaxLength(11)]
        public string? Phone { get; set; }

        public int TenantId { get; set; }
        public User? Tenant { get; set; }
    }
}
