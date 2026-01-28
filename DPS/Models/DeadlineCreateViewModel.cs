using System.ComponentModel.DataAnnotations;

namespace DPS.Models
{
    public class DeadlineCreateViewModel
    {
        [Required(ErrorMessage = "Tên công việc không được để trống")]
        [StringLength(200)]
        public string TaskName { get; set; } = null!;

        public string? Description { get; set; }

        [Required(ErrorMessage = "Ngày hạn chót không được để trống")]
        public string DueDate { get; set; } = null!; // datetime-local string from browser

        [Range(1, 5, ErrorMessage = "Độ phức tạp phải từ 1 đến 5")]
        public int Complexity { get; set; }
    }
}