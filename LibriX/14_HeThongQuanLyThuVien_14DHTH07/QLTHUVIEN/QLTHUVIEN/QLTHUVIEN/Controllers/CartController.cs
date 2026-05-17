using QLTHUVIEN.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;

namespace QLTHUVIEN.Controllers
{
    public class CartController : Controller
    {
        private LibriXDbEntities2 db = new LibriXDbEntities2();

        // 1. HIỂN THỊ GIỎ HÀNG
        public ActionResult Index()
        {
            var cart = Session["Cart"] as List<CartItemViewModel> ?? new List<CartItemViewModel>();
            var vm = new CartViewModel { Items = cart };
            return View(vm);
        }

        // 2. THÊM VÀO GIỎ 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddToCart(int id, int quantity)
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");

            var cart = Session["Cart"] as List<CartItemViewModel> ?? new List<CartItemViewModel>();
            var book = db.Books.Find(id);
            if (book == null) return RedirectToAction("Store", "Books");

            // Xác định loại (Mượn hay Mua) dựa trên kho
            var type = book.SaleStock > 0 ? "BUY" : "BORROW";

            var item = cart.FirstOrDefault(c => c.BookId == id && c.Type == type);
            if (item != null)
            {
                item.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItemViewModel
                {
                    BookId = id,
                    Type = type,
                    Title = book.Title,
                    Author = book.Author,
                    CoverUrl = book.CoverUrl,
                    Price = book.Price,
                    Quantity = quantity
                });
            }

            Session["Cart"] = cart;

            // Thông báo nhỏ
            TempData["Success"] = "Đã thêm vào giỏ hàng!";
            return RedirectToAction("Index");
        }

        // 3. XÓA SẢN PHẨM KHỎI GIỎ 
        public ActionResult Remove(int bookId, string type)
        {
            var cart = Session["Cart"] as List<CartItemViewModel>;
            if (cart != null)
            {
                var item = cart.FirstOrDefault(c => c.BookId == bookId && c.Type == type);
                if (item != null)
                {
                    cart.Remove(item);
                    Session["Cart"] = cart;
                    TempData["Success"] = "Đã xóa sản phẩm khỏi giỏ hàng.";
                }
            }
            return RedirectToAction("Index");
        }

        // 4. XỬ LÝ THANH TOÁN (CHECKOUT)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(List<int> selectedItems)
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");

            if (selectedItems == null || !selectedItems.Any())
            {
                TempData["Error"] = "Bạn chưa chọn sản phẩm nào để thanh toán.";
                return RedirectToAction("Index");
            }

            using (var transaction = db.Database.BeginTransaction()) 
            {
                try
                {
                    int userId = (int)Session["UserId"];
                    var user = db.Users.Find(userId);
                    var cart = Session["Cart"] as List<CartItemViewModel> ?? new List<CartItemViewModel>();

                    // Tạo đơn hàng mới
                    var order = new Transactions
                    {
                        UserId = userId,
                        UserName = !string.IsNullOrEmpty(user.Name) ? user.Name : (user.Email ?? "Khách hàng"),
                        Date = DateTime.Now,
                        Status = "Pending", // Chờ duyệt
                        TransactionItems = new List<TransactionItems>()
                    };

                    decimal tongTien = 0;
                    var itemsToRemove = new List<CartItemViewModel>();

                    foreach (int bookId in selectedItems)
                    {
                        var cartItem = cart.FirstOrDefault(c => c.BookId == bookId);

                        if (cartItem == null) continue;

                        var book = db.Books.Find(bookId);
                        if (book == null) continue;

                        bool isMua = (cartItem.Type == "BUY" || cartItem.Type == "Sale");

                        // KIỂM TRA TỒN KHO TRƯỚC KHI BÁN
                        if (isMua && (book.SaleStock ?? 0) < cartItem.Quantity)
                        {
                            throw new Exception($"Sách '{book.Title}' không đủ số lượng tồn kho để bán.");
                        }

                        // Tạo chi tiết đơn hàng
                        var detail = new TransactionItems
                        {
                            BookId = bookId,
                            Quantity = cartItem.Quantity,
                            Type = isMua ? "Sale" : "Borrow",
                            OrderStatus = "Processing",
                            IsReturned = isMua,
                            IsLost = false,
                            DueDate = isMua ? (DateTime?)null : DateTime.Now.AddDays(14),
                            FineAmount = 0
                        };

                        if (isMua)
                        {
                            tongTien += (decimal)(book.Price ?? 0) * cartItem.Quantity;

                            book.SaleStock -= cartItem.Quantity;
                        }
                        else
                        {
                        }

                        order.TransactionItems.Add(detail);
                        itemsToRemove.Add(cartItem);
                    }

                    order.TotalAmount = tongTien;

                    db.Transactions.Add(order);
                    db.SaveChanges(); 

                    transaction.Commit(); 

                    foreach (var item in itemsToRemove)
                    {
                        cart.Remove(item);
                    }
                    Session["Cart"] = cart;

                    TempData["Success"] = "Đặt hàng thành công! Đơn hàng đang chờ duyệt.";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    TempData["Error"] = "Giao dịch thất bại: " + ex.Message;
                    return RedirectToAction("Index");
                }
            }
        }

        // 5. XÓA TOÀN BỘ GIỎ
        [HttpPost]
        public ActionResult Clear()
        {
            Session["Cart"] = new List<CartItemViewModel>();
            TempData["Success"] = "Đã xóa toàn bộ giỏ hàng.";
            return RedirectToAction("Index");
        }
    }
}