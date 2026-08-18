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
    public class salesdetailsController : Controller
    {
        private dbconstructoraEntities db = new dbconstructoraEntities();

        // GET: salesdetails
        public ActionResult Index()
        {
            var tbsalesdetails = db.tbsalesdetails.Include(t => t.tbproduct).Include(t => t.tbsale);
            return View(tbsalesdetails.ToList());
        }

        // GET: salesdetails/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbsalesdetail tbsalesdetail = db.tbsalesdetails.Find(id);
            if (tbsalesdetail == null)
            {
                return HttpNotFound();
            }
            return View(tbsalesdetail);
        }

        // GET: salesdetails/Create
        public ActionResult Create()
        {
            ViewBag.FK_product = new SelectList(db.tbproducts, "PK_product", "productName");
            ViewBag.FK_sale = new SelectList(db.tbsales, "PK_sale", "paymentImage");
            return View();
        }

        // POST: salesdetails/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "PK_detail,FK_sale,FK_product,quantity,unitPrice,subtotal,discount")] tbsalesdetail tbsalesdetail)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    TempData["SuccessMessage"] = "Detalle de venta creado exitosamente.";
                    db.tbsalesdetails.Add(tbsalesdetail);
                    db.SaveChanges();
                    return RedirectToAction("Index");

                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear detalle de venta: " + ex.Message);
            }


            ViewBag.FK_product = new SelectList(db.tbproducts, "PK_product", "productName", tbsalesdetail.FK_product);
            ViewBag.FK_sale = new SelectList(db.tbsales, "PK_sale", "paymentImage", tbsalesdetail.FK_sale);
            return View(tbsalesdetail);
        }

        // GET: salesdetails/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbsalesdetail tbsalesdetail = db.tbsalesdetails.Find(id);
            if (tbsalesdetail == null)
            {
                return HttpNotFound();
            }
            ViewBag.FK_product = new SelectList(db.tbproducts, "PK_product", "productName", tbsalesdetail.FK_product);
            ViewBag.FK_sale = new SelectList(db.tbsales, "PK_sale", "paymentImage", tbsalesdetail.FK_sale);
            return View(tbsalesdetail);
        }

        // POST: salesdetails/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "PK_detail,FK_sale,FK_product,quantity,unitPrice,subtotal,discount,createdAt,updatedAt")] tbsalesdetail tbsalesdetail)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tbsalesdetail).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.FK_product = new SelectList(db.tbproducts, "PK_product", "productName", tbsalesdetail.FK_product);
            ViewBag.FK_sale = new SelectList(db.tbsales, "PK_sale", "paymentImage", tbsalesdetail.FK_sale);
            return View(tbsalesdetail);
        }

        // GET: salesdetails/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbsalesdetail tbsalesdetail = db.tbsalesdetails.Find(id);
            if (tbsalesdetail == null)
            {
                return HttpNotFound();
            }
            return View(tbsalesdetail);
        }

        // POST: salesdetails/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            tbsalesdetail tbsalesdetail = db.tbsalesdetails.Find(id);
            db.tbsalesdetails.Remove(tbsalesdetail);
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
