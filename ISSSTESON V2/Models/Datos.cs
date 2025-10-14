using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVC_SQL.Models
{
    public class Datos
    {
        public List<List<string>> preguntaNombres { get; set; }
        public List<List<int>> Respuestas { get; set; }
        public List<List<string>> Respuestas_string { get; set; }
        public List<List<int>> numeroPregunta { get; set; }
        public List<List<int>> numeroRespuesta { get; set; }
    }
}