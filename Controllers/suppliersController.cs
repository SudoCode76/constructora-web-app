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
    public class suppliersController : Controller
    {
        private dbconstructoraEntities db = new dbconstructoraEntities();

        // GET: suppliers
        public ActionResult Index()
        {
            return View(db.tbsuppliers.ToList());
        }

        // GET: suppliers/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbsupplier tbsupplier = db.tbsuppliers.Find(id);
            if (tbsupplier == null)
            {
                return HttpNotFound();
            }
            return View(tbsupplier);
        }

        // GET: suppliers/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: suppliers/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "PK_supplier,supplierName,address,phoneNumber")] tbsupplier tbsupplier)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    TempData["SuccessMessage"] = "Proveedor creado exitosamente.";
                    db.tbsuppliers.Add(tbsupplier);
                    db.SaveChanges();
                    return RedirectToAction("Index");

                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear el proveedor: " + ex.Message);
            }


            return View(tbsupplier);
        }

        // GET: suppliers/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbsupplier tbsupplier = db.tbsuppliers.Find(id);
            if (tbsupplier == null)
            {
                return HttpNotFound();
            }
            return View(tbsupplier);
        }

        // POST: suppliers/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "PK_supplier,supplierName,address,phoneNumber,status,createdAt,updatedAt")] tbsupplier tbsupplier)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tbsupplier).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(tbsupplier);
        }

        // GET: suppliers/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbsupplier tbsupplier = db.tbsuppliers.Find(id);
            if (tbsupplier == null)
            {
                return HttpNotFound();
            }
            return View(tbsupplier);
        }

        // POST: suppliers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            tbsupplier tbsupplier = db.tbsuppliers.Find(id);
            db.tbsuppliers.Remove(tbsupplier);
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
