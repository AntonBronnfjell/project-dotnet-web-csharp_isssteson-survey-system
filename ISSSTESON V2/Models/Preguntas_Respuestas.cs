using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVC_SQL.Models
{
    public class Preguntas_Respuestas
    {
        public string encuestaNombre { get; set; }
        public string preguntaNombre { get; set; }
        public int Folio { get; set; }
        public int cantidadRespuestas { get; set; }
        public int numeroPregunta { get; set; }
        public int numeroRespuesta { get; set; }
        public string Respuesta { get; set; }
        public List<List<int>> Respuestas { get; set; }
        public List<string> Respuestas_string { get; set; }
    }
}