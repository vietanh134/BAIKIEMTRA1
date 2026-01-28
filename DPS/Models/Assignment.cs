using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DPS.Models
{
    [Table("044_Assignments")]
    public class Assignment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MemberId { get; set; }

        [Required]
        public int DeadlineId { get; set; }

        [Range(0, 3)]
        public int Status { get; set; }

        public string? Comment { get; set; }

        public DateTime AssignedDate { get; set; } = DateTime.Now;

        [Timestamp]
        public byte[] RowVersion { get; set; } = null!;

        // Navigation
        public Member Member { get; set; } = null!;
        public Deadline Deadline { get; set; } = null!;
    }
}
