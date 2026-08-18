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
    public class salesController : Controller
    {
        private dbconstructoraEntities db = new dbconstructoraEntities();

        // GET: sales
        public ActionResult Index()
        {
            var tbsales = db.tbsales.Include(t => t.tbadmin).Include(t => t.tbclient);
            return View(tbsales.ToList());
        }

        // GET: sales/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbsale tbsale = db.tbsales.Find(id);
            if (tbsale == null)
            {
                return HttpNotFound();
            }
            return View(tbsale);
        }

        // GET: sales/Create
        public ActionResult Create()
        {
            ViewBag.FK_admin = new SelectList(db.tbadmins, "PK_admin", "CI");
            ViewBag.FK_client = new SelectList(db.tbclients, "PK_client", "userName");
            return View();
        }

        // POST: sales/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "PK_sale,FK_client,FK_admin,saleDate,totalSale,paymentImage,discount,saleType,saleStatus")] tbsale tbsale)
        {
             try
            {
                if (ModelState.IsValid)
                {
                    TempData["SuccessMessage"] = "Venta creado exitosamente.";
                       db.tbsales.Add(tbsale);
                db.SaveChanges();
                return RedirectToAction("Index");

                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear el Venta: " + ex.Message);
            }
          

            ViewBag.FK_admin = new SelectList(db.tbadmins, "PK_admin", "CI", tbsale.FK_admin);
            ViewBag.FK_client = new SelectList(db.tbclients, "PK_client", "userName", tbsale.FK_client);
            return View(tbsale);
        }

        // GET: sales/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbsale tbsale = db.tbsales.Find(id);
            if (tbsale == null)
            {
                return HttpNotFound();
            }
            ViewBag.FK_admin = new SelectList(db.tbadmins, "PK_admin", "CI", tbsale.FK_admin);
            ViewBag.FK_client = new SelectList(db.tbclients, "PK_client", "userName", tbsale.FK_client);
            return View(tbsale);
        }

        // POST: sales/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "PK_sale,FK_client,FK_admin,saleDate,totalSale,paymentImage,discount,saleType,saleStatus,createdAt,updatedAt")] tbsale tbsale)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tbsale).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.FK_admin = new SelectList(db.tbadmins, "PK_admin", "CI", tbsale.FK_admin);
            ViewBag.FK_client = new SelectList(db.tbclients, "PK_client", "userName", tbsale.FK_client);
            return View(tbsale);
        }

        // GET: sales/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbsale tbsale = db.tbsales.Find(id);
            if (tbsale == null)
            {
                return HttpNotFound();
            }
            return View(tbsale);
        }

        // POST: sales/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            tbsale tbsale = db.tbsales.Find(id);
            db.tbsales.Remove(tbsale);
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
