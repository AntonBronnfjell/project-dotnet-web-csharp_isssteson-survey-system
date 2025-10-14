using ISSSTESON_V2.Controllers;
using ISSSTESON_V2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ISSSTESON_V2.Filters
{
    public class VerificaSession : ActionFilterAttribute
    {
        private Usuarios oUsuario;
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            try
            {
                base.OnActionExecuted(filterContext);
                oUsuario = (Usuarios)HttpContext.Current.Session["User"];
                if (oUsuario == null)
                {
                    if (filterContext.Controller is LogController == false)
                    {
                        filterContext.HttpContext.Response.Redirect("/Log/LogIn");
                    }
                }
            }
            catch (Exception)
            {
                filterContext.Result = new RedirectResult("~/Log/LogIn");
            }
            
        }
    }
}