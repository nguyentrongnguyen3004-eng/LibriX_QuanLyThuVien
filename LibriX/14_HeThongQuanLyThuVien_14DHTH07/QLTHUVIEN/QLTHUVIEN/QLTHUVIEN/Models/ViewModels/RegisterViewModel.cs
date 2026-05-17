using System;
using System.ComponentModel.DataAnnotations;

namespace QLTHUVIEN.Models.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        [Display(Name = "Họ và tên")]
        public string Name { get; set; }

        [Required, EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required, DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string Password { get; set; }

        [Required]
        [Display(Name = "CMND/CCCD hoặc MSSV")]
        public string NationalId { get; set; }

        [Required]
        [Display(Name = "Ngày sinh")]
        public DateTime? Dob { get; set; }

        public string Gender { get; set; }

        [Required]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }

        public string Address { get; set; }

        [Display(Name = "Đối tượng")]
        public string CardType { get; set; }
    }
}
