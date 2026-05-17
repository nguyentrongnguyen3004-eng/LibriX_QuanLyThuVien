using QLTHUVIEN.Models;
using QLTHUVIEN.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLTHUVIEN.Controllers
{
    public class HomeController : Controller
    {
        LibriXDbEntities2 db = new LibriXDbEntities2();
        // Trang chủ
        public ActionResult Index()
        {
            var model = new HomeViewModel
            {
                LatestBooks = db.Books
                    .OrderByDescending(b => b.Id)
                    .Take(4)
                    .ToList(),

                MostBorrowedBooks = db.Books
                    .OrderByDescending(b => b.TotalReviews)
                    .Take(3)
                    .ToList(),

                Announcements = db.Announcements
                    .OrderByDescending(a => a.Date)
                    .ToList()
            };

            return View(model);
        }
        // Giới thiệu
        public ActionResult About()
        {
            return View();
        }

        // Dịch vụ thư viện
        public ActionResult Services()
        {
            ViewBag.Services = db.DigitalResources.ToList();
            return View();
        }
    }
}
