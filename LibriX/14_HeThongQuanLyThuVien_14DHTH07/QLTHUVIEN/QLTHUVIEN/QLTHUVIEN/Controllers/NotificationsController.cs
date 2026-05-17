using QLTHUVIEN.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLTHUVIEN.Controllers
{
    public class NotificationsController : Controller
    {
        LibriXDbEntities2 db = new LibriXDbEntities2();

        public ActionResult Index() 
        {
            int userId = ((Users)Session["User"]).Id;
            return View(db.Notifications.Where(n => n.UserId == userId).ToList());
        }

        public ActionResult MarkRead(int id)
        {
            var n = db.Notifications.Find(id);
            n.IsRead = true;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }

}