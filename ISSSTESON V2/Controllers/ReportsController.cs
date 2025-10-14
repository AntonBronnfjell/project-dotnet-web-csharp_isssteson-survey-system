using ISSSTESON_V2.Models;
using MVC_SQL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ISSSTESON_V2.Controllers
{
    public class ReportsController : Controller
    {
        // GET: Reports
        public ActionResult Initial()
        {
            var us = (Usuarios)Session["User"];
            int id = us.ID_depto;
            Reports Reportes = new Reports();
            return View(Reportes.GetDataReportData(id));
        }
        public ActionResult GenerarDashboard(int Folio, string Nombre)
        {
            Reports Reportes = new Reports();
            List<Preguntas_Respuestas> Lista = Reportes.GetFullData(Folio, Nombre).Item1;
            int Total = Reportes.GetFullData(Folio, Nombre).Item2;
            ViewBag.Encuesta = Reportes.Dashboard(Lista, Total);
            ViewBag.NombreEncuesta = Nombre;
            return View();
        }
        public ActionResult GraficaDeBarrasHorizontal(int Folio, string Nombre)
        {
            Reports Reportes = new Reports();
            List<Preguntas_Respuestas> Lista = Reportes.GetFullData(Folio, Nombre).Item1;
            int Total = Reportes.GetFullData(Folio, Nombre).Item2;
            return File(Reportes.HorizontalBarChart(Lista, Total), "application/vnd.ms-excel", string.Format("{0} - {2} - {1}.xlsx", Nombre, DateTime.Today, "Barras horizontales"));
        }
        public ActionResult GraficaDePastel(int Folio, string Nombre)
        {
            Reports Reportes = new Reports();
            List<Preguntas_Respuestas> Lista = Reportes.GetFullData(Folio, Nombre).Item1;
            int Total = Reportes.GetFullData(Folio, Nombre).Item2;
            return File(Reportes.pieChart(Lista, Total), "application/vnd.ms-excel", string.Format("{0} - {2} - {1}.xlsx", Nombre, DateTime.Today, "Pastel"));
        }
        public ActionResult GraficaDeBarrasVertical(int Folio, string Nombre)
        {
            Reports Reportes = new Reports();
            List<Preguntas_Respuestas> Lista = Reportes.GetFullData(Folio, Nombre).Item1;
            int Total = Reportes.GetFullData(Folio, Nombre).Item2;
            return File(Reportes.VerticalBarChart(Lista, Total), "application/vnd.ms-excel", string.Format("{0} - {2} - {1}.xlsx", Nombre, DateTime.Today, "Barras verticales"));
        }
        public ActionResult GraficaDeDona(int Folio, string Nombre)
        {
            Reports Reportes = new Reports();
            List<Preguntas_Respuestas> Lista = Reportes.GetFullData(Folio, Nombre).Item1;
            int Total = Reportes.GetFullData(Folio, Nombre).Item2;
            return File(Reportes.doughnutChart(Lista, Total), "application/vnd.ms-excel", string.Format("{0} - {2} - {1}.xlsx", Nombre, DateTime.Today, "Dona"));
        }
    }
}