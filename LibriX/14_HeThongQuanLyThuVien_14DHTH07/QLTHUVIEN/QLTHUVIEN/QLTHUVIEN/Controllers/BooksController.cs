using Newtonsoft.Json.Linq;
using QLTHUVIEN.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Mvc;

public class BooksController : Controller
{
    private LibriXDbEntities2 db = new LibriXDbEntities2();

    public ActionResult Index()
    {
        return RedirectToAction("Store");
    }

    public ActionResult Store(string activeTab = "BORROW", string searchTerm = "", string categoryFilter = "All")
    {
        // 1. Get Current User ID
        int currentUserId = (Session["UserId"] != null) ? (int)Session["UserId"] : 0;

        var allBooks = db.Books.ToList();

        // 2. Filter Logic
        var filteredBooks = allBooks.Where(b =>
        {
            bool matchesTab = activeTab == "BORROW" ? (b.BorrowStock > 0 || (b.BorrowStock == 0 && b.SaleStock == 0)) : b.SaleStock > 0;
            bool matchesSearch = string.IsNullOrEmpty(searchTerm) || b.Title.ToLower().Contains(searchTerm.ToLower()) || b.Author.ToLower().Contains(searchTerm.ToLower());
            bool matchesCategory = categoryFilter == "All" || b.Category == categoryFilter;

            return matchesTab && matchesSearch && matchesCategory;
        }).ToList();

        // 3. Prepare Categories
        var categories = allBooks.Select(b => b.Category).Distinct().ToList();
        categories.Insert(0, "All");

        // 4. MAP DATA TO VIEW MODEL 
        var bookList = filteredBooks.Select(b => new BookStoreItem
        {
            Id = b.Id,
            Title = b.Title,
            Author = b.Author,
            CoverUrl = b.CoverUrl,
            Price = b.Price,
            BorrowStock = b.BorrowStock,
            SaleStock = b.SaleStock,
            Category = b.Category,

            AverageRating = db.Reviews.Any(r => r.BookId == b.Id)
                            ? db.Reviews.Where(r => r.BookId == b.Id).Average(r => r.Rating ?? 0)
                            : 0,

            IsLiked = db.Favorites.Any(f => f.BookId == b.Id && f.UserId == currentUserId)
        }).ToList();

        var model = new StoreViewModel
        {
            ActiveTab = activeTab,
            SearchTerm = searchTerm,
            CategoryFilter = categoryFilter,
            Books = bookList,
            Categories = categories
        };

        return View(model);
    }

    [HttpPost]
    public ActionResult ToggleFavorite(int bookId)
    {
        if (Session["UserId"] == null)
        {
            return Json(new { success = false, message = "LoginRequired" });
        }

        int userId = (int)Session["UserId"];

        var existingLike = db.Favorites.FirstOrDefault(f => f.BookId == bookId && f.UserId == userId);
        bool isLikedNow;

        if (existingLike != null)
        {
            db.Favorites.Remove(existingLike);
            isLikedNow = false;
        }
        else
        {
            var newLike = new Favorites { BookId = bookId, UserId = userId };
            db.Favorites.Add(newLike);
            isLikedNow = true;
        }

        db.SaveChanges();
        return Json(new { success = true, isLiked = isLikedNow });
    }

    public ActionResult Detail(int id)
    {
        var book = db.Books.Find(id);
        if (book == null) return HttpNotFound();

        var userId = (Session["UserId"] != null) ? (int)Session["UserId"] : 0;

        var model = new BookDetailViewModel
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            CoverUrl = book.CoverUrl,
            Description = book.Description,
            Category = book.Category,
            BorrowStock = book.BorrowStock.GetValueOrDefault(),
            SaleStock = book.SaleStock.GetValueOrDefault(),
            Price = book.Price.GetValueOrDefault(),
            IsAdmin = Session["Role"]?.ToString() == "Admin",

            IsLiked = db.Favorites.Any(f => f.BookId == book.Id && f.UserId == userId),

            Reviews = db.Reviews
                .Where(r => r.BookId == book.Id)
                .Select(r => new ReviewViewModel
                {
                    Id = r.Id,
                    UserName = r.Users.Name,
                    UserAvatar = r.Users.Avatar,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    Date = r.Date
                }).ToList()
        };

        return View(model);
    }

    // --- ADD TO CART --
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult AddToCart(int id, int quantity)
    {
        if (Session["UserId"] == null)
            return RedirectToAction("Login", "Account");

        var cart = Session["Cart"] as List<CartItemViewModel> ?? new List<CartItemViewModel>();
        var book = db.Books.Find(id);
        if (book == null) return RedirectToAction("Store");

        var type = book.SaleStock > 0 ? "BUY" : "BORROW";
        var item = cart.FirstOrDefault(c => c.BookId == id && c.Type == type);

        if (item != null) item.Quantity += quantity;
        else cart.Add(new CartItemViewModel
        {
            BookId = id,
            Type = type,
            Title = book.Title,
            Author = book.Author,
            CoverUrl = book.CoverUrl,
            Price = book.Price,
            Quantity = quantity
        });

        Session["Cart"] = cart;
        return RedirectToAction("Index", "Cart");
    }

    // --- ADD REVIEW ---
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult AddReview(int bookId, int rating, string comment)
    {
        if (Session["UserId"] == null)
        {
            TempData["ErrorMessage"] = "Bạn cần đăng nhập để đánh giá sách.";
            return RedirectToAction("Detail", new { id = bookId });
        }

        int userId = (int)Session["UserId"];
        var user = db.Users.Find(userId);

        if (user != null)
        {
            var review = new Reviews
            {
                BookId = bookId,
                UserId = userId,
                UserName = user.Name,
                UserAvatar = user.Avatar,
                Rating = rating,
                Comment = comment,
                Date = DateTime.Now
            };
            db.Reviews.Add(review);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Đánh giá đã được gửi!";
        }
        return RedirectToAction("Detail", new { id = bookId });
    }

    // --- TRANG DANH SÁCH YÊU THÍCH ---
    public ActionResult Wishlist()
    {
        // 1. Kiểm tra đăng nhập
        if (Session["UserId"] == null)
        {
            return RedirectToAction("Login", "Account");
        }

        int userId = (int)Session["UserId"];

        // 2. Lấy danh sách sách đã tim từ bảng Favorites
        var likedBooks = db.Favorites
            .Where(f => f.UserId == userId)
            .Select(f => f.Books)
            .ToList();

        return View(likedBooks);
    }

    // --- HÀM XÓA KHỎI WISHLIST ---
    [HttpPost]
    public ActionResult RemoveFromWishlist(int bookId)
    {
        if (Session["UserId"] == null) return Json(new { success = false });

        int userId = (int)Session["UserId"];
        var fav = db.Favorites.FirstOrDefault(f => f.BookId == bookId && f.UserId == userId);

        if (fav != null)
        {
            db.Favorites.Remove(fav);
            db.SaveChanges();
        }

        return Json(new { success = true });
    }
}