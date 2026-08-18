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
    public class accessController : Controller
    {
        private dbconstructoraEntities db = new dbconstructoraEntities();

        // GET: access
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(tbadmin.BindModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var admin = db.tbadmins.FirstOrDefault(u => u.email == model.email && u.password == model.password);
                    if (admin != null)
                    {
                        // Autenticación exitosa
                        Session["UserId"] = admin.PK_admin;
                        Session["UserName"] = admin.firstName + " " + admin.lastName;
                        Session["UserEmail"] = admin.email;
                        Session["UserCI"] = admin.CI;
                        Session["UserProfileImage"] = admin.profileImage;
                        Session["UserStatus"] = admin.status;
                        Session["UserCreatedAt"] = admin.createdAt;
                        Session["UserUpdatedAt"] = admin.updatedAt;

                        // Asignar roles
                        var roles = new List<string> { admin.role }; // Puedes tener varios roles si es necesario

                        // Establecer la cookie de autenticación con roles
                        var authTicket = new FormsAuthenticationTicket(
                            1,                                  // Versión del ticket
                            admin.email,                        // Nombre del usuario (identificador único)
                            DateTime.Now,                       // Fecha y hora de emisión
                            DateTime.Now.AddMinutes(30),        // Fecha y hora de expiración
                            false,                              // No persistente
                            string.Join(",", roles)             // Roles separados por comas
                        );

                        var encryptedTicket = FormsAuthentication.Encrypt(authTicket);
                        var authCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket)
                        {
                            HttpOnly = true
                        };

                        Response.Cookies.Add(authCookie);

                        return RedirectToAction("Index", "administrator");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Correo electrónico o contraseña incorrectos");
                    }
                }
                // Si llegamos aquí, algo salió mal, vuelve a mostrar la vista con los errores
                return View(model);
            }
            catch (Exception ex)
            {
                // Manejar la excepción: Puedes imprimir el mensaje de excepción o realizar otras acciones
                ModelState.AddModelError("", "Se produjo un error durante el inicio de sesión. Detalles: " + ex.Message);
                return View(model);
            }
        }



        // GET: access/Details/5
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

        // GET: access/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: access/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "PK_admin,CI,firstName,lastName,email,password,role,profileImage,status,createdAt,updatedAt")] tbadmin tbadmin)
        {
            if (ModelState.IsValid)
            {
                db.tbadmins.Add(tbadmin);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(tbadmin);
        }

        // GET: access/Edit/5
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

        // POST: access/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "PK_admin,CI,firstName,lastName,email,password,role,profileImage,status,createdAt,updatedAt")] tbadmin tbadmin)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tbadmin).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(tbadmin);
        }

        // GET: access/Delete/5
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

        // POST: access/Delete/5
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
