using QLTHUVIEN.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLTHUVIEN.Controllers
{
    public class UsersController : Controller
    {
        LibriXDbEntities2 db = new LibriXDbEntities2();

        public ActionResult Profile()
        {
            var user = (Users)Session["User"];
            return View(user);
        }

        public ActionResult Index()
        {
            return View(db.Users.ToList());
        }
    }

}