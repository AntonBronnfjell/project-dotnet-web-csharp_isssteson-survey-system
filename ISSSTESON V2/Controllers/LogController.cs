using ISSSTESON_V2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ISSSTESON_V2.Controllers
{
    public class LogController : Controller
    {
        // GET: Log
        public ActionResult LogIn()
        {
            return View();
        }
        [HttpPost]
        public ActionResult LogIn(string name, string pass)
        {
            try
            {
                using (Model1 db = new Model1())
                {
                    var oUser = (from d in db.Usuarios
                                 where d.Nombre == name.Trim() && d.Contraseña == pass.Trim()
                                 select d).FirstOrDefault();
                    if (oUser == null)
                    {
                        ViewData["ErrorMessage"] = "Your Error Message";
                        return Json(new { success = false }, JsonRequestBehavior.AllowGet);
                    }

                    Session["User"] = oUser;
                }
                return Json(new { success = true}, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
            
        }
    }
}