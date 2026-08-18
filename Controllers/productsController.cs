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
    public class productsController : Controller
    {
        private dbconstructoraEntities db = new dbconstructoraEntities();

        // GET: products
        public ActionResult Index()
        {
            var tbproducts = db.tbproducts.Include(t => t.tbbrand).Include(t => t.tbcategory).Include(t => t.tbsupplier).Include(t => t.tbunitsofmeasure);
            return View(tbproducts.ToList());
        }

        // GET: products/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbproduct tbproduct = db.tbproducts.Find(id);
            if (tbproduct == null)
            {
                return HttpNotFound();
            }
            return View(tbproduct);
        }

        // GET: products/Create
        public ActionResult Create()
        {
            ViewBag.FK_brand = new SelectList(db.tbbrands, "PK_brand", "brandName");
            ViewBag.FK_category = new SelectList(db.tbcategories, "PK_category", "categoryName");
            ViewBag.FK_supplier = new SelectList(db.tbsuppliers, "PK_supplier", "supplierName");
            ViewBag.FK_unitMeasure = new SelectList(db.tbunitsofmeasures, "PK_unitMeasure", "unitMeasureName");
            return View();
        }

        // POST: products/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "PK_product,FK_unitMeasure,FK_supplier,FK_brand,FK_category,productName,image,description,price,priceOffer,stock")] tbproduct tbproduct)
        {
             try
            {
                if (ModelState.IsValid)
                {
                    TempData["SuccessMessage"] = "Material creado exitosamente.";
                        db.tbproducts.Add(tbproduct);
                db.SaveChanges();
                return RedirectToAction("Index");

                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear el Material: " + ex.Message);
            }
          

            ViewBag.FK_brand = new SelectList(db.tbbrands, "PK_brand", "brandName", tbproduct.FK_brand);
            ViewBag.FK_category = new SelectList(db.tbcategories, "PK_category", "categoryName", tbproduct.FK_category);
            ViewBag.FK_supplier = new SelectList(db.tbsuppliers, "PK_supplier", "supplierName", tbproduct.FK_supplier);
            ViewBag.FK_unitMeasure = new SelectList(db.tbunitsofmeasures, "PK_unitMeasure", "unitMeasureName", tbproduct.FK_unitMeasure);
            return View(tbproduct);
        }

        // GET: products/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbproduct tbproduct = db.tbproducts.Find(id);
            if (tbproduct == null)
            {
                return HttpNotFound();
            }
            ViewBag.FK_brand = new SelectList(db.tbbrands, "PK_brand", "brandName", tbproduct.FK_brand);
            ViewBag.FK_category = new SelectList(db.tbcategories, "PK_category", "categoryName", tbproduct.FK_category);
            ViewBag.FK_supplier = new SelectList(db.tbsuppliers, "PK_supplier", "supplierName", tbproduct.FK_supplier);
            ViewBag.FK_unitMeasure = new SelectList(db.tbunitsofmeasures, "PK_unitMeasure", "unitMeasureName", tbproduct.FK_unitMeasure);
            return View(tbproduct);
        }

        // POST: products/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "PK_product,FK_unitMeasure,FK_supplier,FK_brand,FK_category,productName,image,description,price,priceOffer,stock,status,createdAt,updatedAt")] tbproduct tbproduct)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tbproduct).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.FK_brand = new SelectList(db.tbbrands, "PK_brand", "brandName", tbproduct.FK_brand);
            ViewBag.FK_category = new SelectList(db.tbcategories, "PK_category", "categoryName", tbproduct.FK_category);
            ViewBag.FK_supplier = new SelectList(db.tbsuppliers, "PK_supplier", "supplierName", tbproduct.FK_supplier);
            ViewBag.FK_unitMeasure = new SelectList(db.tbunitsofmeasures, "PK_unitMeasure", "unitMeasureName", tbproduct.FK_unitMeasure);
            return View(tbproduct);
        }

        // GET: products/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbproduct tbproduct = db.tbproducts.Find(id);
            if (tbproduct == null)
            {
                return HttpNotFound();
            }
            return View(tbproduct);
        }

        // POST: products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            tbproduct tbproduct = db.tbproducts.Find(id);
            db.tbproducts.Remove(tbproduct);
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
