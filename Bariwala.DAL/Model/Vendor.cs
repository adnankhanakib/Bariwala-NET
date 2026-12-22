using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bariwala.DAL.Model
{
    [Table("vendors")]
    public class Vendor
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(50)]
        public string Name { get; set; } = "";

        [MaxLength(11)]
        public string Phone { get; set; } = "";

        // Plumber, Electrician etc.
        [MaxLength(50)]
        public string ServiceType { get; set; } = "";
    }
}
