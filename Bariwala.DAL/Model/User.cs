using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bariwala.DAL.Model
{
    [Table("users")]
    [Index(nameof(Email), IsUnique = true)]
    public class User
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(50)]
        public string Name { get; set; } = "";

        [MaxLength(100)]
        public string Email { get; set; } = "";

        [MaxLength(11)]
        public string Phone { get; set; } = "";

        // Hashed password, never the real one
        [MaxLength(200)]
        public string Password { get; set; } = "";

        [MaxLength(10)]
        public string Role { get; set; } = Roles.Tenant;
    }
}
