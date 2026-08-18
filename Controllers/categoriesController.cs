using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using constructora.Models;

namespace constructora.Controllers
{
    [Authorize]
    public class categoriesController : Controller
    {
        private dbconstructoraEntities db = new dbconstructoraEntities();

        // GET: categories
        public ActionResult Index()
        {
            return View(db.tbcategories.ToList());
        }

        // GET: categories/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbcategory tbcategory = db.tbcategories.Find(id);
            if (tbcategory == null)
            {
                return HttpNotFound();
            }
            return View(tbcategory);
        }

        // GET: categories/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: categories/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "PK_category,categoryName")] tbcategory tbcategory)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    TempData["SuccessMessage"] = "Categoria creado exitosamente.";
                    db.tbcategories.Add(tbcategory);
                    db.SaveChanges();
                    return RedirectToAction("Index");

                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear la Categoria: " + ex.Message);
            }

            return View(tbcategory);
        }

        // GET: categories/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbcategory tbcategory = db.tbcategories.Find(id);
            if (tbcategory == null)
            {
                return HttpNotFound();
            }
            return View(tbcategory);
        }

        // POST: categories/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "PK_category,categoryName,status,createdAt")] tbcategory tbcategory)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    TempData["SuccessMessage"] = "Categoria editado exitosamente.";
                    tbcategory.updatedAt = DateTime.Now;

                    db.Entry(tbcategory).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");

                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al editar la categoria: " + ex.Message);
            }
         
            return View(tbcategory);
        }

        // GET: categories/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbcategory tbcategory = db.tbcategories.Find(id);
            if (tbcategory == null)
            {
                return HttpNotFound();
            }
            return View(tbcategory);
        }

        // POST: categories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            tbcategory tbcategory = db.tbcategories.Find(id);
            db.tbcategories.Remove(tbcategory);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
