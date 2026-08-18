using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using constructora.Models;

namespace constructora.Controllers
{
    public class CategoryController : Controller
    {
        private dbconstructoraEntities db = new dbconstructoraEntities();
        // GET: Category
        public ActionResult Index()
        {
            var categories = db.tbcategories.ToList();
            return View(categories);
            
        }
    }
}