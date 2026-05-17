using QLTHUVIEN.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace QLTHUVIEN.Controllers
{
    public class WishlistController : Controller
    {
        private LibriXDbEntities2 db = new LibriXDbEntities2();

        public ActionResult Index()
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");

            int userId = (int)Session["UserId"];
            var user = db.Users.Find(userId);

            string wishlistStr = user.Wishlist;

            List<int> bookIds = new List<int>();
            if (!string.IsNullOrEmpty(wishlistStr))
            {
                bookIds = wishlistStr.Split(',')
                                     .Select(s => int.TryParse(s, out int n) ? n : 0)
                                     .Where(n => n > 0)
                                     .ToList();
            }

            var books = db.Books.Where(b => bookIds.Contains(b.Id)).ToList();

            return View(books);
        }

        [HttpPost]
        public ActionResult Toggle(int bookId)
        {
            if (Session["UserId"] == null)
                return Json(new { success = false, message = "Cần đăng nhập" });

            int userId = (int)Session["UserId"];
            var user = db.Users.Find(userId);

            string currentStr = user.Wishlist ?? "";
            List<int> listIds = currentStr.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                          .Select(s => int.Parse(s))
                                          .ToList();

            bool isAdded = false;
            if (listIds.Contains(bookId))
            {
                listIds.Remove(bookId); 
                isAdded = false;
            }
            else
            {
                listIds.Add(bookId);   
                isAdded = true;
            }

            user.Wishlist = string.Join(",", listIds);
            db.SaveChanges();

            return Json(new { success = true, status = isAdded ? "added" : "removed" });
        }
    }
}