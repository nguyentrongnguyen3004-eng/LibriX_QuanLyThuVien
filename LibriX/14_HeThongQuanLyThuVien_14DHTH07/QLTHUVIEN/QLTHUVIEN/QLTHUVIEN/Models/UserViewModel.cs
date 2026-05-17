using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLTHUVIEN.Models
{
    public class UserViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; } // Admin | User
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Avatar { get; set; }
        public string Status { get; set; } // Active / Blocked
        public Nullable<System.DateTime> Dob { get; set; }
        public string Gender { get; set; }
        public string NationalId { get; set; }
        public Nullable<System.DateTime> JoinDate { get; set; }
        public string PasswordHash { get; set; }

        // User only
        public string CardType { get; set; }
        public int? MaxBorrows { get; set; }
        public int? CurrentBorrows { get; set; }
        public int? OverdueCount { get; set; }

        // đổi mật khẩu
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
        public List<Transactions> TransactionHistory { get; set; }
    }
}