using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DPS.Models
{
    [Table("044_Deadlines")]
    public class Deadline
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên công việc không được để trống")]
        [StringLength(200)]
        public string TaskName { get; set; } = null!;

        public string? Description { get; set; }

        public DateTime DueDate { get; set; }

        [Range(1, 5)]
        public int Complexity { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Timestamp]
        public byte[] RowVersion { get; set; } = null!;

        // Navigation
        public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
    }
}
