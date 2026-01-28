using System.ComponentModel.DataAnnotations;

namespace DPS.Models
{
    public class MemberCreateViewModel
    {
        [Required(ErrorMessage = "Họ và tên không được để trống")]
        [StringLength(100, ErrorMessage = "Họ và tên không vượt quá 100 ký tự")]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(100, ErrorMessage = "Email không vượt quá 100 ký tự")]
        public string Email { get; set; } = null!;

        [Range(1, 100, ErrorMessage = "Mức độ hoảng loạn phải từ 1 đến 100")]
        public int PanicLevel { get; set; } = 30;

        [Required(ErrorMessage = "Vai trò không được để trống")]
        public string Role { get; set; } = "Member";
    }
}
