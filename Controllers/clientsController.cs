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

    public class clientsController : Controller
    {
        private dbconstructoraEntities db = new dbconstructoraEntities();

        // GET: clients

        public ActionResult Index()
        {
            return View(db.tbclients.ToList());
        }

        // GET: clients/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbclient tbclient = db.tbclients.Find(id);
            if (tbclient == null)
            {
                return HttpNotFound();
            }
            return View(tbclient);
        }

        // GET: clients/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: clients/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "PK_client,userName,email,password")] tbclient tbclient)
        {

            try
            {
                if (ModelState.IsValid)
                {
                    TempData["SuccessMessage"] = "Cliente creado exitosamente.";
                    db.tbclients.Add(tbclient);
                    db.SaveChanges();
                    return RedirectToAction("Index");

                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear el Cliente: " + ex.Message);
            }


            return View(tbclient);
        }



        // GET: clients/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbclient tbclient = db.tbclients.Find(id);
            if (tbclient == null)
            {
                return HttpNotFound();
            }
            return View(tbclient);
        }

        // POST: clients/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "PK_client,userName,email,status,createdAt")] tbclient tbclient)
        {
            if (ModelState.IsValid)
            {
                tbclient.updatedAt = DateTime.Now;

                db.Entry(tbclient).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(tbclient);
        }

        // GET: clients/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbclient tbclient = db.tbclients.Find(id);
            if (tbclient == null)
            {
                return HttpNotFound();
            }
            return View(tbclient);
        }

        // POST: clients/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            tbclient tbclient = db.tbclients.Find(id);
            db.tbclients.Remove(tbclient);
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
