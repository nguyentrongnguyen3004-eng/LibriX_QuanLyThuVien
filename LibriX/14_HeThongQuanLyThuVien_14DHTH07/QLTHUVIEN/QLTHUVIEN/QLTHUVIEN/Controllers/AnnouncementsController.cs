using System.Linq;
using System.Web.Mvc;
using QLTHUVIEN.Models;

namespace QLTHUVIEN.Controllers
{
    public class AnnouncementsController : Controller
    {
        LibriXDbEntities2 db = new LibriXDbEntities2();

        // GET: Announcements
        public ActionResult Index()
        {
            return View(db.Announcements.ToList());
        }

        // GET: Announcements/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Announcements/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Announcements model)
        {
            if (ModelState.IsValid)
            {
                db.Announcements.Add(model);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // GET: Announcements/Edit/5
        public ActionResult Edit(int id)
        {
            var item = db.Announcements.Find(id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        // POST: Announcements/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Announcements model)
        {
            if (ModelState.IsValid)
            {
                db.Entry(model).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // GET: Announcements/Delete/5
        public ActionResult Delete(int id)
        {
            var item = db.Announcements.Find(id);
            if (item == null) return HttpNotFound();

            db.Announcements.Remove(item);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
