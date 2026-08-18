using constructora.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using System.Net;


namespace constructora.Controllers
{
    public class HomeController : Controller

    {


        private dbconstructoraEntities db = new dbconstructoraEntities();
        public ActionResult Index()
        {

            return RedirectToAction("Login", "access");
        
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult materials()
        {
            var tbproducts = db.tbproducts.Include(t => t.tbbrand).Include(t => t.tbcategory).Include(t => t.tbsupplier).Include(t => t.tbunitsofmeasure);
            return View(tbproducts.ToList());
        }
        public ActionResult materialsdetails(int? id)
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

        public ActionResult categories()
        {
            return View(db.tbcategories.ToList());
        }

        // GET: categories/Details/5
        public ActionResult categoriesdetails(int? id)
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

        public ActionResult brands()
        {
            return View(db.tbbrands.ToList());
        }

        // GET: brands/Details/5
        public ActionResult brandsdetails(int? id)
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
        // GET: suppliers
        public ActionResult suppliers()
        {
            return View(db.tbsuppliers.ToList());
        }

        // GET: suppliers/Details/5
        public ActionResult suppliersdetails(int? id)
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
    }
}