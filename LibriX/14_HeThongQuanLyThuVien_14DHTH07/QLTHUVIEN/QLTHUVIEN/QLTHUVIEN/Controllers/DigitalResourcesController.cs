using System.Linq;
using System.Web.Mvc;
using QLTHUVIEN.Models;

namespace QLTHUVIEN.Controllers
{
    public class DigitalResourcesController : Controller
    {
        LibriXDbEntities2 db = new LibriXDbEntities2();

        public ActionResult Index()
        {
            return View(db.DigitalResources.ToList());
        }
        public ActionResult IndexUpdate()
        {
            return View(db.DigitalResources.ToList());
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DigitalResources model)
        {
            if (ModelState.IsValid)
            {
                db.DigitalResources.Add(model);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public ActionResult Edit(int id)
        {
            var item = db.DigitalResources.Find(id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(DigitalResources model)
        {
            if (ModelState.IsValid)
            {
                db.Entry(model).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public ActionResult Delete(int id)
        {
            var item = db.DigitalResources.Find(id);
            if (item == null) return HttpNotFound();

            db.DigitalResources.Remove(item);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
