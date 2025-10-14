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
    public class RolesController : Controller
    {
        // GET: Roles
        Model1 db = new Model1();
        [AuthorizeUser(idOperacion: 6)]
        public ActionResult Index(string error)
        {
            var roles = db.Roles.ToList();
            ViewBag.errorMessage = error;
            return View(roles);
        }      

        // GET: Roles/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Roles/Create
        [HttpPost]
        public ActionResult Create([Bind(Include = "Descripcion")] Roles rol)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Roles.Add(rol); //INSERT. blablabla
                    db.SaveChanges();
                    return RedirectToAction("Index", "Roles");
                }
            }
            catch (Exception ex)
            {
                var exception = ex.ToString();
                return RedirectToAction("Create", new { message = "Error: " + exception });
            }

            return View();
        }

        // GET: Roles/Edit/5
        public ActionResult Edit(int id)
        {
            var rol = db.Roles.Where(u => u.ID_Rol == id).FirstOrDefault(); //IQ se le llama a este tipo de consultas
            return View(rol);
        }

        // POST: Roles/Edit/5
        [HttpPost]
        public ActionResult Edit([Bind(Include = "ID_rol,Descripcion")] Roles rol)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Entry(rol).State = EntityState.Modified;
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
        

        // POST: Roles/Delete/5
        [HttpPost]
        public ActionResult Delete(int id)
        {
            
            try
            {
                var rol = db.Roles.Where(u => u.ID_Rol == id).FirstOrDefault();
                db.Roles.Remove(rol);
                db.SaveChanges();
                return RedirectToAction("Index", new { message = "Rol borrado" });

            }
            catch (Exception ex)
            {
                string error = ex.ToString();
                return RedirectToAction("Index", new { message = "Error: " + error });
            }
        }


        public ActionResult Permisos(int id)
        {
            var user = db.Roles.Where(u => u.ID_Rol == id).FirstOrDefault(); //IQ se le llama a este tipo de consultas          
            string permisos = "";
            using (SqlConnection connection = new SqlConnection("Data Source=DESKTOP-P116L59\\SQLEXPRESS; Initial Catalog = BD_Encuestas; User ID = user; Password = 1234"))
            {
                connection.Open();
                string query = "Select dbo.permisosRoles (@paramId);";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@paramId", id);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (!reader.IsDBNull(0))
                            {
                                permisos = reader.GetString(0);
                            }

                        }
                    }
                }
                connection.Close();
            }
            if (permisos == "")
            {
                permisos = "No tiene permisos";
            }
            string[] per = permisos.Split(';');
            List<string> list = new List<string>();
            for (int i = 0; i < per.Length; i++)
            {
                list.Add(per[i]);
            }

            ViewBag.Permisos = list;
            return View(user);
        }

        [HttpPost]
        public ActionResult Permisos(int id, string checkboxes_value)
        {
            try
            {
                //Borramos todos los registros
                using (SqlConnection conn = new SqlConnection("Data Source=DESKTOP-P116L59\\SQLEXPRESS; Initial Catalog = BD_Encuestas; User ID = user; Password = 1234"))
                {
                    conn.Open();

                    string sql = @"DELETE FROM Permiso_Roles WHERE ID_rol = @paramId";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@paramId", id);

                    cmd.ExecuteNonQuery();
                }

                string query = "Insert Into Permiso_Roles Values";
                string[] per = checkboxes_value.Split(',');
                for (int i = 0; i < per.Length; i++)
                {
                    switch (per[i].ToString())
                    {
                        case "Encuestas":
                            query += " (" + id + ",1),";
                            break;
                        case "Administrar usuarios":
                            query += " (" + id + ",2),";
                            break;
                        case "Administrar departamentos":
                            query += " (" + id + ",3),";
                            break;
                        case "Reportes":
                            query += " (" + id + ",4),";
                            break;
                        case "Aplicar encuestas":
                            query += " (" + id + ",5),";
                            break;
                        case "Administrar roles":
                            query += " (" + id + ",6),";
                            break;
                    }
                }
                query = query.Substring(0, query.Length - 1);
                using (SqlConnection conn = new SqlConnection("Data Source=DESKTOP-P116L59\\SQLEXPRESS; Initial Catalog = BD_Encuestas; User ID = user; Password = 1234"))
                {
                    conn.Open();

                    string sql = query;
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.ExecuteNonQuery();
                }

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
