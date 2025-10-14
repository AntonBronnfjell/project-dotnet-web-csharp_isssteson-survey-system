using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ISSSTESON_V2.Models;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.Entity;
using ISSSTESON_V2.Filters;

namespace ISSSTESON_V2.Controllers
{
    public class DepartamentoController : Controller
    {
        Model1 db = new Model1();
        // GET: Departamento
        [AuthorizeUser(idOperacion: 3)]
        public ActionResult Index(string error)
        {
            var user = db.Departamentos.ToList();
            ViewBag.errorMessage = error;
            return View(user);
        }
        // GET: Departamento/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Departamento/Create
        [HttpPost]
        public ActionResult Create([Bind(Include = "Descripcion")] Departamentos dept)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Departamentos.Add(dept); //INSERT. blablabla
                    db.SaveChanges();
                    return RedirectToAction("Index", "Departamento");
                }
            }
            catch (Exception ex)
            {
                var exception = ex.ToString();
                return RedirectToAction("Create", new { message = "Error: " + exception });
            }

            return View();
        }

        // GET: Departamento/Edit/5
        public ActionResult Edit(int id)
        {
            var dep = db.Departamentos.Where(u => u.ID_Depto == id).FirstOrDefault(); //IQ se le llama a este tipo de consultas
            return View(dep);
        }

        // POST: Departamento/Edit/5
        [HttpPost]
        public ActionResult Edit([Bind(Include = "ID_Depto,Descripcion")] Departamentos dep)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Entry(dep).State = EntityState.Modified;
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

 

        // POST: Departamento/Delete/5
        [HttpPost]
        public ActionResult Delete(int id)
        {
            try
            {
                var user = db.Departamentos.Where(u => u.ID_Depto == id).FirstOrDefault();
                db.Departamentos.Remove(user);
                db.SaveChanges();
                return RedirectToAction("Index", new { message = "Departamento borrado" });

            }
            catch (Exception ex)
            {
                string error = ex.ToString();
                return RedirectToAction("Index", new { message = "Error: " + error });
            }
        }
    }
}
