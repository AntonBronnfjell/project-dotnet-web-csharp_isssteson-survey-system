using ISSSTESON_V2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ISSSTESON_V2.Filters
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
    public class AuthorizeUser : AuthorizeAttribute
    {
        private Usuarios oUsuario;
        private Model1 db = new Model1();
        private int idOperacion;

        public AuthorizeUser(int idOperacion = 0)
        {
            this.idOperacion = idOperacion;
        }


        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            try
            {
                oUsuario = (Usuarios)HttpContext.Current.Session["User"];
                var lstMisOperaciones = from m in db.Permiso_Roles
                                        where m.ID_rol == oUsuario.ID_rol
                                            && m.ID_permiso == idOperacion
                                        select m;


                if (lstMisOperaciones.ToList().Count() == 0)
                {
                    filterContext.Result = new RedirectResult("/Error/Index");
                }
            }
            catch (Exception ex)
            {
                filterContext.Result = new RedirectResult("/Error/Index");
            }
        }
    }
}