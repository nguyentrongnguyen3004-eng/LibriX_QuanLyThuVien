using QLTHUVIEN.Models;
using QLTHUVIEN.Models.ViewModels;
using System;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using System.Data.Entity;

namespace QLTHUVIEN.Controllers
{
    public class AccountController : Controller
    {
        LibriXDbEntities2 db = new LibriXDbEntities2();

        // -------------------------
        // HÀM LOGIN, REGISTER, LOGOUT
        // -------------------------
        public ActionResult Login() { return View(); }
        [HttpPost] public ActionResult Login(string email, string password) {  var user = db.Users.FirstOrDefault(u => u.Email == email && u.PasswordHash == password); if (user != null) { Session["UserId"] = user.Id; Session["FullName"] = user.Name; Session["Role"] = user.Role; return RedirectToAction("Index", "Books"); } FormsAuthentication.SetAuthCookie(user?.Email, false); ViewBag.Error = "Sai tài khoản hoặc mật khẩu"; return View(); }
        public ActionResult Register() { return View(); }
        [HttpPost][ValidateAntiForgeryToken] public ActionResult Register(RegisterViewModel model) {  if (!ModelState.IsValid) return View(model); if (db.Users.Any(u => u.Email == model.Email)) { ModelState.AddModelError("", "Email đã tồn tại trong hệ thống"); return View(model); } Users user = new Users { Role = "User", Email = model.Email, PasswordHash = model.Password, Status = "Active", Name = model.Name, Dob = model.Dob, Gender = model.Gender, NationalId = model.NationalId, Phone = model.Phone, Address = model.Address, JoinDate = DateTime.Now, CardType = model.CardType, MaxBorrows = 3, MaxDays = 14 }; db.Users.Add(user); db.SaveChanges(); return RedirectToAction("Login"); }
        public ActionResult Logout() { Session.Clear(); return RedirectToAction("Login"); }


        // -------------------------
        // HÀM PROFILE (SỬA LỖI MODEL)
        // -------------------------
        public ActionResult Profile(int? id) 
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login");

            int currentUserId = (int)Session["UserId"];
            string currentUserRole = Session["Role"]?.ToString();

            int targetId = (id.HasValue && currentUserRole == "Admin") ? id.Value : currentUserId;

            var user = db.Users.Find(targetId);
            if (user == null)
                return RedirectToAction("Login");

            // 1. Đếm sách đang mượn
            var currentBorrowsCount = db.Transactions
                .Where(t => t.UserId == targetId && t.Status == "Borrowed")
                .SelectMany(t => t.TransactionItems)
                .Count();

            // 2. Lấy Lịch sử giao dịch 
            var history = db.Transactions
                .Include(t => t.TransactionItems.Select(i => i.Books))
                .Where(t => t.UserId == targetId)
                .OrderByDescending(t => t.Date)
                .ToList();

            var model = new UserViewModel
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                Phone = user.Phone,
                Address = user.Address,
                Dob = user.Dob,
                Gender = user.Gender,
                NationalId = user.NationalId,
                JoinDate = user.JoinDate,
                PasswordHash = user.PasswordHash,
                Avatar = string.IsNullOrEmpty(user.Avatar) ? $"https://ui-avatars.com/api/?name={user.Name}&background=random" : user.Avatar,
                Status = user.Status,
                CardType = user.CardType,
                MaxBorrows = user.MaxBorrows,
                CurrentBorrows = currentBorrowsCount,
                OverdueCount = 0,
                TransactionHistory = history
            };

            return View(model);
        }

        // 3. CẬP NHẬT THÔNG TIN & MẬT KHẨU
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateProfile(UserViewModel model)
        {
            if (Session["UserId"] == null) return RedirectToAction("Login");
            int userId = (int)Session["UserId"];
            var user = db.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null) return RedirectToAction("Login");
            user.Name = model.Name; user.Phone = model.Phone; user.Address = model.Address;
            if (!string.IsNullOrEmpty(model.NewPassword)) user.PasswordHash = model.NewPassword;
            db.SaveChanges();
            Session["FullName"] = user.Name;
            TempData["Success"] = "Cập nhật thông tin thành công!";
            return RedirectToAction("Profile");
        }
    }
}