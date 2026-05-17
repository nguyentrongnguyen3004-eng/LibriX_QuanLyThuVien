using System;
using System.Linq;
using System.Web.Mvc;
using QLTHUVIEN.Models;

namespace QLTHUVIEN.Controllers
{
    public class ReviewsController : Controller
    {
        LibriXDbEntities2 db = new LibriXDbEntities2();

        [HttpPost]
        public JsonResult Create(int bookId, int rating, string comment)
        {
            int userId = (int)Session["UserId"];
            var user = db.Users.Find(userId);

            if (user == null)
            {
                return Json(new { success = false, message = "User không tồn tại." });
            }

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

            return Json(new
            {
                success = true,
                review = new
                {
                    UserName = review.UserName,
                    UserAvatar = review.UserAvatar,
                    Rating = review.Rating,
                    Comment = review.Comment,
                    Date = review.Date
                }
            });
        }
    }
}
