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
    public class adminsController : Controller
    {
        private dbconstructoraEntities db = new dbconstructoraEntities();

     
        public ActionResult Index()
        {
            return View(db.tbadmins.ToList());
        }

        // GET: admins/Details/5
     
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbadmin tbadmin = db.tbadmins.Find(id);
            if (tbadmin == null)
            {
                return HttpNotFound();
            }
            return View(tbadmin);
        }

        // GET: admins/Create
      

        public ActionResult Create()
        {
            return View();
        }

        // POST: admins/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "PK_admin,CI,firstName,lastName,email,password,role")] tbadmin tbadmin)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.tbadmins.Add(tbadmin);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Administrador creado exitosamente.";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear el administrador: " + ex.Message);
            }

            return View(tbadmin);
        }


        // GET: admins/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbadmin tbadmin = db.tbadmins.Find(id);
            if (tbadmin == null)
            {
                return HttpNotFound();
            }
            return View(tbadmin);
        }

        // POST: admins/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "PK_admin,CI,firstName,lastName,email,password,role,status,createdAt")] tbadmin tbadmin)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    TempData["SuccessMessage"] = "Administrador editado exitosamente.";
                    tbadmin.updatedAt = DateTime.Now;

                    db.Entry(tbadmin).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");

                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al editar el administrador: " + ex.Message);
            }
            return View(tbadmin);
        }

        // GET: admins/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbadmin tbadmin = db.tbadmins.Find(id);
            if (tbadmin == null)
            {
                return HttpNotFound();
            }
            return View(tbadmin);
        }

        // POST: admins/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            tbadmin tbadmin = db.tbadmins.Find(id);
            db.tbadmins.Remove(tbadmin);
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
