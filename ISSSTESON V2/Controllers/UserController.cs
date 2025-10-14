using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using ISSSTESON_V2.Models;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using ISSSTESON_V2.Filters;

namespace ISSSTESON_V2.Controllers
{
    public class UserController : Controller
    {
        Model1 db = new Model1();
        // GET: User

        [AuthorizeUser(idOperacion:2)]
        public ActionResult Index(string error)
        {
            var user = db.Usuarios.ToList();
            ViewBag.errorMessage = error;
            return View(user);
        }

        // GET: User/Create
        public ActionResult Create()
        {
            ViewBag.ID_Rol = new SelectList(db.Roles.ToList(),
               "ID_Rol", "Descripcion");
            ViewBag.ID_depto = new SelectList(db.Departamentos.ToList(),
               "ID_Depto", "Descripcion");
            return View();
        }

        // POST: User/Create
        [HttpPost]
        public ActionResult Create([Bind(Include = "ID_rol,ID_Depto,Nombre,Contraseña")] Usuarios user)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Usuarios.Add(user); //INSERT. blablabla
                    db.SaveChanges();
                    return RedirectToAction("Index", "User");
                }
            }
            catch (Exception ex)
            {
                var exception = ex.ToString();
                return RedirectToAction("Create", new { message = "Error: " + exception });
            }

            return View();
        }

        // GET: User/Edit/5
        public ActionResult Edit(int id, string message = "")
        {
            ViewBag.ID_Rol = new SelectList(db.Roles.ToList(),
               "ID_Rol", "Descripcion");
            ViewBag.ID_depto = new SelectList(db.Departamentos.ToList(),
               "ID_Depto", "Descripcion");
            ViewBag.errorMessage = message;
            var user = db.Usuarios.Where(u => u.ID_Usuario == id).FirstOrDefault(); //IQ se le llama a este tipo de consultas
            return View(user);
        }

        // POST: User/Edit/5
        [HttpPost]
        public ActionResult Edit([Bind(Include = "ID_Usuario,ID_rol,ID_Depto,Nombre,Contraseña")] Usuarios user)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Entry(user).State = EntityState.Modified;
                    db.SaveChanges(); //Para guardar cambios en la base de datos
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                string error = ex.ToString();
                return RedirectToAction("Create", new { message = "Error: " + error });
            }

            return View();
        }


        // POST: User/Delete/5
        [HttpPost]
        public ActionResult Delete(int id)
        {
            try
            {
                var user = db.Usuarios.Where(u => u.ID_Usuario == id).FirstOrDefault();
                db.Usuarios.Remove(user);
                db.SaveChanges();
                return RedirectToAction("Index", new { message = "Usuario borrado" });

            }
            catch (Exception ex)
            {
                string error = ex.ToString();
                return RedirectToAction("Index", new { message = "Error: " + error });
            }
        }

        

    }
}
