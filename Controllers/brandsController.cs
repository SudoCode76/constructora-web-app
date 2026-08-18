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
    public class brandsController : Controller
    {
        private dbconstructoraEntities db = new dbconstructoraEntities();

        // GET: brands
        public ActionResult Index()
        {
            return View(db.tbbrands.ToList());
        }

        // GET: brands/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbbrand tbbrand = db.tbbrands.Find(id);
            if (tbbrand == null)
            {
                return HttpNotFound();
            }
            return View(tbbrand);
        }

        // GET: brands/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: brands/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "PK_brand,brandName")] tbbrand tbbrand)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    TempData["SuccessMessage"] = "Marca creado exitosamente.";
                    db.tbbrands.Add(tbbrand);
                    db.SaveChanges();
                    return RedirectToAction("Index");

                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear el Marca: " + ex.Message);
            }


            return View(tbbrand);
        }

        // GET: brands/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbbrand tbbrand = db.tbbrands.Find(id);
            if (tbbrand == null)
            {
                return HttpNotFound();
            }
            return View(tbbrand);
        }

        // POST: brands/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "PK_brand,brandName,status,createdAt")] tbbrand tbbrand)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    TempData["SuccessMessage"] = "Marca editado exitosamente.";
                    tbbrand.updatedAt = DateTime.Now;
                    db.Entry(tbbrand).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");

                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al editar la marca: " + ex.Message);
            }
          
            return View(tbbrand);
        }

        // GET: brands/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbbrand tbbrand = db.tbbrands.Find(id);
            if (tbbrand == null)
            {
                return HttpNotFound();
            }
            return View(tbbrand);
        }

        // POST: brands/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            tbbrand tbbrand = db.tbbrands.Find(id);
            db.tbbrands.Remove(tbbrand);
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
