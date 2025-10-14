using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ISSSTESON_V2.Models
{
    public class ClsFormato
    {
        public string Texto(string text)
        {
            string[] preguntasTotales = text.Split('\r');
            string texto = "";
            for (int x = 0; x < preguntasTotales.Length; x++)
            {
                if (preguntasTotales[x] != "")
                    texto += preguntasTotales[x] + "\n";
                else
                    texto += "$";
            }
            return texto;
        }

        public void PrepararPreguntas(string Texto, int noFolio, string nombreEncuesta)
        {
            string[] preguntasTotales = Texto.Split('$');
            ClsEncuesta encuestas = new ClsEncuesta(noFolio);
            encuestas.crearEncuesta(nombreEncuesta); //Registras la nueva encuesta
            for (int x = 0; x < preguntasTotales.Length; x++)
            {
                string pregunta = preguntasTotales[x];
                if (pregunta != "" && pregunta != "\n")
                {
                    string[] Seccion = pregunta.Remove(pregunta.Length - 1).Split('\n');
                    encuestas.agregarPregunta(Seccion[0], x + 1); //Agregar pregunta de la encuesta
                    for (int z = 1; z < Seccion.Length; z++)
                    {
                        encuestas.agregarRespuesta(Seccion[z], x + 1, z); //Agregar respuesta de la pregunta
                    }
                }
            }
        }
    }
}