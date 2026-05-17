using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QLTHUVIEN.Models;

namespace QLTHUVIEN.Controllers
{
    public class TransactionsController : Controller
    {
        private LibriXDbEntities2 db = new LibriXDbEntities2();

        public ActionResult My()
        {
            // 1. Kiểm tra đăng nhập
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = (int)Session["UserId"];

            // 2. Lấy danh sách giao dịch của User
            var list = db.Transactions
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.Date) 
                .Include(t => t.TransactionItems) 
                .ToList();

            return View(list);
        }
    }
}