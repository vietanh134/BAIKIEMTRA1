using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DPS.Models
{
    [Table("044_Members")]
    public class Member
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = null!;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = null!;

        [Range(1, 100)]
        public int PanicLevel { get; set; } = 30;

        public string Role { get; set; } = "Member";

        [Timestamp]
        public byte[] RowVersion { get; set; } = null!;

        // Navigation
        public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
    }
}
