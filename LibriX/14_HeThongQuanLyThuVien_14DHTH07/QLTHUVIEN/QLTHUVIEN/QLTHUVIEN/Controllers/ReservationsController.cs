using System;
using System.Linq;
using System.Web.Mvc;
using QLTHUVIEN.Models;

namespace QLTHUVIEN.Controllers
{
    public class ReservationsController : Controller
    {
        LibriXDbEntities2 db = new LibriXDbEntities2();

        public ActionResult Create(int bookId)
        {
            int userId = (int)Session["UserId"];

            db.Reservations.Add(new Reservations
            {
                BookId = bookId,
                UserId = userId,
                Date = DateTime.Now,
                Status = "Pending"
            });
            db.SaveChanges();

            return RedirectToAction("Index", "Books");
        }

        // ADMIN
        public ActionResult Index()
        {
            return View(db.Reservations.ToList());
        }
    }
}
