using QLTHUVIEN.Models;
using System.Linq;
using System.Web.Mvc;
using System.Xml.Linq;

namespace QLTHUVIEN.Controllers
{
    public class DocumentsController : Controller
    {
        LibriXDbEntities2 db = new LibriXDbEntities2();

        public ActionResult Index()
        {
            return View(db.Documents.ToList());
        }
        public ActionResult IndexUpdate()
        {
            return View(db.Documents.ToList());
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Documents model)
        {
            if (ModelState.IsValid)
            {
                db.Documents.Add(model);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public ActionResult Edit(int id)
        {
            var item = db.Documents.Find(id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Documents model)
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
            var item = db.Documents.Find(id);
            if (item == null) return HttpNotFound();

            db.Documents.Remove(item);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
