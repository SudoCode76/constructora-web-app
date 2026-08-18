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
    public class unitsofmeasuresController : Controller
    {
        private dbconstructoraEntities db = new dbconstructoraEntities();

        // GET: unitsofmeasures
        public ActionResult Index()
        {
            return View(db.tbunitsofmeasures.ToList());
        }

        // GET: unitsofmeasures/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbunitsofmeasure tbunitsofmeasure = db.tbunitsofmeasures.Find(id);
            if (tbunitsofmeasure == null)
            {
                return HttpNotFound();
            }
            return View(tbunitsofmeasure);
        }

        // GET: unitsofmeasures/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: unitsofmeasures/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "PK_unitMeasure,unitMeasureName")] tbunitsofmeasure tbunitsofmeasure)
        {
             try
            {
                if (ModelState.IsValid)
                {
                    TempData["SuccessMessage"] = "Unidades de medida creado exitosamente.";
                      db.tbunitsofmeasures.Add(tbunitsofmeasure);
                db.SaveChanges();
                return RedirectToAction("Index");

                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear unidad de medida: " + ex.Message);
            }
         

            return View(tbunitsofmeasure);
        }

        // GET: unitsofmeasures/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbunitsofmeasure tbunitsofmeasure = db.tbunitsofmeasures.Find(id);
            if (tbunitsofmeasure == null)
            {
                return HttpNotFound();
            }
            return View(tbunitsofmeasure);
        }

        // POST: unitsofmeasures/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "PK_unitMeasure,unitMeasureName,status,createdAt,updatedAt")] tbunitsofmeasure tbunitsofmeasure)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tbunitsofmeasure).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(tbunitsofmeasure);
        }

        // GET: unitsofmeasures/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbunitsofmeasure tbunitsofmeasure = db.tbunitsofmeasures.Find(id);
            if (tbunitsofmeasure == null)
            {
                return HttpNotFound();
            }
            return View(tbunitsofmeasure);
        }

        // POST: unitsofmeasures/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            tbunitsofmeasure tbunitsofmeasure = db.tbunitsofmeasures.Find(id);
            db.tbunitsofmeasures.Remove(tbunitsofmeasure);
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
