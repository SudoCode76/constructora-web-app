using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using constructora.Models;

namespace constructora.Controllers
{
    public class accountController : Controller
    {
        private dbconstructoraEntities db = new dbconstructoraEntities();

        // GET: account
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(tbclient model)
        {
            if (ModelState.IsValid)
            {
                var user = db.tbclients.FirstOrDefault(u => u.email == model.email && u.password == model.password);
                if (user != null)
                {
                    // Autenticación exitosa
                    Session["UserId"] = user.PK_client;
                    Session["UserName"] = user.userName;
                    Session["UserEmail"] = user.email;

                    FormsAuthentication.SetAuthCookie(user.email, false);
                    return RedirectToAction("Index", "Home"); // Reemplaza "Home" con el controlador y la acción que desees
                }
                else
                {
                    ModelState.AddModelError("", "Correo electrónico o contraseña incorrectos");
                }
            }
            // Si llegamos aquí, algo salió mal, vuelve a mostrar la vista con los errores
            return View(model);
        }
        // GET: account/Details/5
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

        // GET: account/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: account/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        // POST: account/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "PK_client,userName,email,password")] tbclient tbclient)
        {
            if (ModelState.IsValid)
            {
                // Aquí deberías agregar la lógica para almacenar la contraseña de forma segura,
                // por ejemplo, hasheándola antes de guardarla en la base de datos.
                // En el ejemplo, se asume que ya se ha realizado este proceso.

                db.tbclients.Add(tbclient);
                db.SaveChanges();

                // Autenticación exitosa después de crear la cuenta
                Session["UserId"] = tbclient.PK_client;
                Session["UserName"] = tbclient.userName;
                Session["UserEmail"] = tbclient.email;

                FormsAuthentication.SetAuthCookie(tbclient.email, false);

                return RedirectToAction("Index", "Home");
            }

            return View(tbclient);
        }

        // GET: account/Edit/5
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

        // POST: account/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "PK_client,userName,email,password,profileImage,status,createdAt,updatedAt")] tbclient tbclient)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tbclient).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(tbclient);
        }

        // GET: account/Delete/5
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

        // POST: account/Delete/5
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
        public ActionResult Logout()
        {
            // Cierra la sesión
            FormsAuthentication.SignOut();

            // Redirige a la página de inicio o a donde desees después de cerrar sesión
            return RedirectToAction("Index", "Home");
        }
    }
}
