using QLTHUVIEN.Models;
using QLTHUVIEN.Models.ViewModels;
using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLTHUVIEN.Controllers
{
    public class AdminController : Controller
    {
        private LibriXDbEntities2 db = new LibriXDbEntities2();

        // 1. DASHBOARD
        public ActionResult Dashboard()
        {
            if (Session["UserId"] == null || Session["Role"]?.ToString() != "Admin")
                return RedirectToAction("Login", "Account");

            var model = BuildDashboardViewModel();
            return View(model);
        }

        private AdminViewModel BuildDashboardViewModel()
        {
            var transactions = db.Transactions
                .Include(t => t.TransactionItems.Select(i => i.Books))
                .Include(t => t.Users)
                .OrderByDescending(t => t.Date)
                .ToList();

            var borrowItems = transactions.SelectMany(t => t.TransactionItems.Where(i => i.Type == "BORROW" || i.Type == "Borrow")).ToList();
            var saleItems = transactions.SelectMany(t => t.TransactionItems.Where(i => i.Type == "BUY" || i.Type == "Sale")).ToList();

            // --- LẤY DANH SÁCH ĐƠN HÀNG BÁN ---
            var buyOrders = transactions
                .Where(t => t.TransactionItems.Any(i => i.Type == "BUY" || i.Type == "Sale"))
                .Select(t => new DashboardOrderViewModel
                {
                    TransactionId = t.Id,
                    UserName = t.UserName,
                    OrderDate = t.Date,
                    TotalAmount = t.TotalAmount ?? 0,
                    Status = t.Status,
                    Items = t.TransactionItems.Where(i => i.Type == "BUY" || i.Type == "Sale").ToList()
                })
                .ToList();

            // --- BIỂU ĐỒ ---
            var chart1 = db.TransactionItems
                .Where(x => x.Type == "Borrow" || x.Type == "BORROW")
                .Where(x => x.Books != null)
                .GroupBy(x => x.Books.Category)
                .Select(g => new DashboardChartData { Name = g.Key, Value = g.Count() })
                .ToList();

            var sevenDaysAgo = DateTime.Now.Date.AddDays(-6);
            var rawSales = db.Transactions
                .Where(t => t.Date >= sevenDaysAgo && t.TotalAmount > 0)
                .ToList();

            var chart2 = rawSales
                .GroupBy(t => t.Date.Value.Date)
                .Select(g => new DashboardChartData
                {
                    Name = g.Key.ToString("dd/MM"),
                    DecimalValue = g.Sum(x => x.TotalAmount ?? 0)
                })
                .OrderBy(x => x.Name).ToList();

            return new AdminViewModel
            {
                TotalBorrows = borrowItems.Count,
                TotalBooksSold = saleItems.Sum(i => i.Quantity ?? 0),
                TotalSalesRevenue = saleItems.Sum(i => (i.Quantity ?? 0) * (i.Books.Price ?? 0m)),
                TotalUsers = db.Users.Count(),
                Transactions = transactions,
                Books = db.Books.OrderByDescending(b => b.Id).ToList(),
                Users = db.Users.ToList(),
                BuyOrders = buyOrders,
                BorrowByCategory = chart1,
                SalesByDate = chart2
            };
        }

        // --- CẬP NHẬT TRẠNG THÁI ĐƠN HÀNG ---
        [HttpPost]
        public ActionResult UpdateOrderStatus(int id, string status)
        {
            var order = db.Transactions.Find(id);
            if (order != null)
            {
                order.Status = status;

                if (status == "Cancelled")
                {
                    foreach (var item in order.TransactionItems)
                    {
                        var book = db.Books.Find(item.BookId);
                        if (book != null) book.SaleStock = (book.SaleStock ?? 0) + item.Quantity;
                    }
                }
                db.SaveChanges();
            }
            return RedirectToAction("Dashboard");
        }

        // --- XÓA GIAO DỊCH  ---
        [HttpPost]
        public ActionResult DeleteTransaction(int id)
        {
            using (var db = new LibriXDbEntities2())
            {
                var trans = db.Transactions.Find(id);
                if (trans != null)
                {
                    // 1. Xóa chi tiết 
                    var items = db.TransactionItems.Where(i => i.TransactionId == id).ToList();
                    if (items.Any())
                    {
                        db.TransactionItems.RemoveRange(items);
                    }

                    // 2. Xóa đơn hàng chính
                    db.Transactions.Remove(trans);

                    // 3. Lưu thay đổi
                    db.SaveChanges();
                }
            }
            return RedirectToAction("Dashboard");
        }

        // --- CÁC HÀM KHÁC GIỮ NGUYÊN ---
        public ActionResult BookForm(int? id) { var book = (id == null || id == 0) ? new Books() : db.Books.Find(id); return PartialView("_BookForm", book); }
        [HttpPost][ValidateAntiForgeryToken] public ActionResult BookForm(Books book, HttpPostedFileBase coverImage) { if (coverImage != null && coverImage.ContentLength > 0) { string fileName = Guid.NewGuid() + Path.GetExtension(coverImage.FileName); string path = Path.Combine(Server.MapPath("/Content/Images/"), fileName); if (!Directory.Exists(Server.MapPath(""))) Directory.CreateDirectory(Server.MapPath("")); coverImage.SaveAs(path); book.CoverUrl = "" + fileName; } else if (book.Id > 0) { var old = db.Books.AsNoTracking().FirstOrDefault(b => b.Id == book.Id); if (old != null) book.CoverUrl = old.CoverUrl; } if (book.Id == 0) db.Books.Add(book); else db.Entry(book).State = EntityState.Modified; db.SaveChanges(); return RedirectToAction("Dashboard"); }
        [HttpPost] public ActionResult DeleteBook(int id) { var book = db.Books.Find(id); if (book != null) { db.Books.Remove(book); db.SaveChanges(); } return RedirectToAction("Dashboard"); }
        [HttpPost] public ActionResult ApproveBorrow(int transactionId) { var trans = db.Transactions.Find(transactionId); if (trans != null) { trans.Status = "Borrowed"; db.SaveChanges(); } return RedirectToAction("Dashboard"); }
        [HttpPost] public ActionResult ReturnBook(int transactionId) { var trans = db.Transactions.Include(t => t.TransactionItems).FirstOrDefault(t => t.Id == transactionId); if (trans != null) { trans.Status = "Completed"; foreach (var item in trans.TransactionItems) { item.IsReturned = true; item.ReturnDate = DateTime.Now; var book = db.Books.Find(item.BookId); if (book != null) book.BorrowStock = (book.BorrowStock ?? 0) + item.Quantity; } db.SaveChanges(); } return RedirectToAction("Dashboard"); }
    }
}