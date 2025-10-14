using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Helpers;
using System.IO;
using System.Web.WebSockets;
using System.Web.Mvc;
using System.Drawing;
using System.Xml.Schema;
using OfficeOpenXml.Drawing.Chart;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace MVC_SQL.Models
{
    public class Reports
    {
        private SqlConnection con;
        private void Conectar()
        {
            string constr = @"server=JARODSANUDO\SQL_JAROD; database=BD_Encuestas; Integrated Security = True";
            con = new SqlConnection(constr);
        }
        public List<Folios_Encuestas> GetDataReportData(int id)
        {
            Conectar();
            SqlDataReader Reader;
            List<Folios_Encuestas> TestingStill = new List<Folios_Encuestas>();
            using (SqlCommand cmd = new SqlCommand("ObtenerFoliosyEncuestas", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID_Dep", id);
                con.Open();
                Reader = cmd.ExecuteReader();
            }
            while (Reader.Read())
            {
                Folios_Encuestas Encuesta = new Folios_Encuestas
                {
                    encuestaFolio = int.Parse(Reader["Folio"].ToString()),
                    encuestaNombre = Reader["Nombre"].ToString()
                };
                TestingStill.Add(Encuesta);

            }
            con.Close();
            return TestingStill;
        }
        public Tuple<List<Preguntas_Respuestas>, int> GetFullData(int Folio, string Nombre)
        {
            Conectar();
            SqlDataReader Reader;
            List<Folios_Encuestas> TestingStill = new List<Folios_Encuestas>();
            using (SqlCommand cmd = new SqlCommand("ContarPreguntas", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Folio", Folio);
                con.Open();
                Reader = cmd.ExecuteReader();
            }
            int TotalPreguntas = 0;
            while (Reader.Read())
            {
                TotalPreguntas = int.Parse(Reader["MaxPreguntas"].ToString());
            }
            con.Close();
            List<Preguntas_Respuestas> Lista_Preguntas = new List<Preguntas_Respuestas>();
            List<List<int>> Respuestas_Pregunta = new List<List<int>>();
            for (int i = 1; i <= TotalPreguntas; i++)
            {
                int TotalRespuestas = 0;
                using (SqlCommand cmd = new SqlCommand("ContarRespuestas", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Folio", Folio);
                    cmd.Parameters.AddWithValue("@NumPregunta", i);
                    con.Open();
                    Reader = cmd.ExecuteReader();
                    while (Reader.Read())
                    {
                        TotalRespuestas = int.Parse(Reader["TotalRespuestas"].ToString());
                    }
                    con.Close();
                    List<int> Respuestas_Ind = new List<int>();
                    for (int j = 1; j <= TotalRespuestas; j++)
                    {
                        using (SqlCommand cmd2 = new SqlCommand("ContarRespondidas", con))
                        {
                            cmd2.CommandType = CommandType.StoredProcedure;
                            cmd2.Parameters.AddWithValue("@Folio", Folio);
                            cmd2.Parameters.AddWithValue("@NumRespuesta", j);
                            cmd2.Parameters.AddWithValue("@NumPregunta", i);
                            con.Open();
                            Reader = cmd2.ExecuteReader();
                            if (Reader.HasRows)
                            {
                                while (Reader.Read())
                                {
                                    string Pregunta = Reader["Pregunta"].ToString();
                                    Lista_Preguntas.Add(new Preguntas_Respuestas
                                    {
                                        cantidadRespuestas = int.Parse(Reader["TotalRespuestas"].ToString()),
                                        preguntaNombre = Reader["Pregunta"].ToString(),
                                        Folio = Folio,
                                        encuestaNombre = Nombre,
                                        numeroPregunta = i,
                                        numeroRespuesta = j,
                                        Respuesta = Reader["Respuesta"].ToString()
                                    });
                                }
                                con.Close();
                            }
                            else
                            {
                                con.Close();
                                using (SqlCommand cmd3 = new SqlCommand("TomarValoresNulos", con))
                                {
                                    cmd3.CommandType = CommandType.StoredProcedure;
                                    cmd3.Parameters.AddWithValue("@Folio", Folio);
                                    cmd3.Parameters.AddWithValue("@NumRespuesta", j);
                                    cmd3.Parameters.AddWithValue("@NumPregunta", i);
                                    con.Open();
                                    Reader = cmd3.ExecuteReader();
                                    while (Reader.Read())
                                    {
                                        Lista_Preguntas.Add(new Preguntas_Respuestas
                                        {
                                            cantidadRespuestas = 0,
                                            preguntaNombre = Reader["Pregunta"].ToString(),
                                            Folio = Folio,
                                            encuestaNombre = Nombre,
                                            numeroPregunta = i,
                                            numeroRespuesta = j,
                                            Respuesta = Reader["Respuesta"].ToString()
                                        });
                                    }
                                    con.Close();

                                }

                            }

                        }
                    }
                }
            }
            return Tuple.Create(Lista_Preguntas, TotalPreguntas);
        }
        public byte[] HorizontalBarChart(List<Preguntas_Respuestas> Lista_Preguntas, int Cant_Preguntas)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            var excelPackage = new ExcelPackage();
            List<Datos> Datos_grafica = new List<Datos>();
            List<List<string>> stringRespuestas = new List<List<string>>();
            List<List<int>> intRespuestas = new List<List<int>>();
            List<List<string>> NombresPreguntas = new List<List<string>>();
            List<List<int>> PreguntasNum = new List<List<int>>();
            List<List<int>> RespuestasNum = new List<List<int>>();
            for (int i = 1; i <= Cant_Preguntas; i++)
            {
                List<int> tempRespuestas = new List<int>();
                List<string> tempNombres = new List<string>();
                List<int> TempNumpPreg = new List<int>();
                List<int> TempNumRes = new List<int>();
                List<string> TempRespStri = new List<string>();
                for (int j = 0; j < Lista_Preguntas.Count; j++)
                {
                    if (Lista_Preguntas[j].numeroPregunta == i)
                    {
                        // stringRespuestas.Add(Lista_Preguntas[j].Respuesta);
                        tempRespuestas.Add(Lista_Preguntas[j].cantidadRespuestas);
                        tempNombres.Add(Lista_Preguntas[j].preguntaNombre);
                        TempNumpPreg.Add(Lista_Preguntas[j].numeroPregunta);
                        TempNumRes.Add(Lista_Preguntas[j].numeroRespuesta);
                        TempRespStri.Add(Lista_Preguntas[j].Respuesta);
                        //nombrePregunta = Lista_Preguntas[j].preguntaNombre;
                        //numPregunta = Lista_Preguntas[j].numeroPregunta;
                        //numRespuesta = Lista_Preguntas[j].numeroRespuesta;
                    }
                }
                intRespuestas.Add(tempRespuestas);
                NombresPreguntas.Add(tempNombres);
                PreguntasNum.Add(TempNumpPreg);
                RespuestasNum.Add(TempNumRes);
                stringRespuestas.Add(TempRespStri);
                Datos_grafica.Add(new Datos
                {
                    preguntaNombres = NombresPreguntas,
                    Respuestas = intRespuestas,
                    numeroPregunta = PreguntasNum,
                    numeroRespuesta = RespuestasNum,
                    Respuestas_string = stringRespuestas

                });

            }

            var Objeto = Datos_grafica[0];

            for (int k = 0; k < Objeto.preguntaNombres.Count; k++)
            {
                ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add(string.Format("{0}", Objeto.preguntaNombres[k][0]));

                worksheet.PrinterSettings.Orientation = eOrientation.Landscape;
                for (int i = 1; i <= Objeto.Respuestas[k].Count; i++)
                {
                    worksheet.Cells[1, i + 1].Value = Objeto.Respuestas_string[k][i - 1];
                    worksheet.Cells[2, i + 1].Value = Objeto.Respuestas[k][i - 1];

                }

                worksheet.Cells[3, 1].Value = "Respuestas \ntotales";
                worksheet.Cells[2, 1].Style.Font.Color.SetColor(Color.White);
                //create a new piechart of type Line
                ExcelBarChart barChart = worksheet.Drawings.AddChart("lineChart", eChartType.BarClustered) as ExcelBarChart;
                barChart.Font.Size = 14;

                //set the title
                barChart.Title.Text = Objeto.preguntaNombres[k][0];
                string Columna = ((char)(65 + Objeto.Respuestas[k].Count)).ToString();

                //set the title
                barChart.Title.Text = Objeto.preguntaNombres[k][0];

                //create the ranges for the chart
                var rangeLabel = worksheet.Cells[string.Format("B1:{0}1", Columna)];//  "B1:K1"];
                var range1 = worksheet.Cells[string.Format("B2:{0}2", Columna)];// "B2:K2"];
                //var range2 = worksheet.Cells["B3:K3"];

                //add the ranges to the chart
                barChart.Series.Add(range1, rangeLabel);

                barChart.VaryColors = true;

                barChart.DataLabel.ShowValue = true;
                barChart.DataLabel.ShowPercent = true;
                barChart.DataLabel.ShowLeaderLines = true;

                //set the names of the legend
                barChart.Series[0].Header = worksheet.Cells["A3"].Value.ToString();


                //position of the legend
                barChart.Legend.Position = eLegendPosition.Right;
                barChart.XAxis.Font.Size = 14;
                barChart.YAxis.Font.Size = 14;
                //size of the chart
                barChart.SetSize(800, 670);

                //add the chart at cell B6
                barChart.SetPosition(0, 0, 0, 0);
            }
            return excelPackage.GetAsByteArray();
        }
        public byte[] VerticalBarChart(List<Preguntas_Respuestas> Lista_Preguntas, int Cant_Preguntas)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            var excelPackage = new ExcelPackage();


            List<Datos> Datos_grafica = new List<Datos>();
            List<List<string>> stringRespuestas = new List<List<string>>();
            List<List<int>> intRespuestas = new List<List<int>>();
            List<List<string>> NombresPreguntas = new List<List<string>>();
            List<List<int>> PreguntasNum = new List<List<int>>();
            List<List<int>> RespuestasNum = new List<List<int>>();
            for (int i = 1; i <= Cant_Preguntas; i++)
            {
                List<int> tempRespuestas = new List<int>();
                List<string> tempNombres = new List<string>();
                List<int> TempNumpPreg = new List<int>();
                List<int> TempNumRes = new List<int>();
                List<string> TempRespStri = new List<string>();
                for (int j = 0; j < Lista_Preguntas.Count; j++)
                {
                    if (Lista_Preguntas[j].numeroPregunta == i)
                    {

                        tempRespuestas.Add(Lista_Preguntas[j].cantidadRespuestas);
                        tempNombres.Add(Lista_Preguntas[j].preguntaNombre);
                        TempNumpPreg.Add(Lista_Preguntas[j].numeroPregunta);
                        TempNumRes.Add(Lista_Preguntas[j].numeroRespuesta);
                        TempRespStri.Add(Lista_Preguntas[j].Respuesta);

                    }
                }
                intRespuestas.Add(tempRespuestas);
                NombresPreguntas.Add(tempNombres);
                PreguntasNum.Add(TempNumpPreg);
                RespuestasNum.Add(TempNumRes);
                stringRespuestas.Add(TempRespStri);
                Datos_grafica.Add(new Datos
                {
                    preguntaNombres = NombresPreguntas,
                    Respuestas = intRespuestas,
                    numeroPregunta = PreguntasNum,
                    numeroRespuesta = RespuestasNum,
                    Respuestas_string = stringRespuestas

                });

            }

            var Objeto = Datos_grafica[0];

            for (int k = 0; k < Objeto.preguntaNombres.Count; k++)
            {
                ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add(string.Format("{0}", Objeto.preguntaNombres[k][0]));

                worksheet.PrinterSettings.Orientation = eOrientation.Landscape;
                int x = 65;
                for (int i = 1; i <= Objeto.Respuestas[k].Count; i++)
                {
                    worksheet.Cells[1, i + 1].Value = Objeto.Respuestas_string[k][i - 1] /* + "  -  Total: " + Objeto.Respuestas[k][i - 1].ToString()*/;
                    worksheet.Cells[2, i + 1].Value = Objeto.Respuestas[k][i - 1];
                    x += i;
                }

                worksheet.Cells[3, 1].Value = "Respuestas \ntotales";
                worksheet.Cells[2, 1].Style.Font.Color.SetColor(Color.White);
                //create a new piechart of type Line
                ExcelBarChart testChart = worksheet.Drawings.AddChart("PieChart", eChartType.ColumnClustered) as ExcelBarChart;
                testChart.Font.Size = 14;
                string Columna = ((char)(65 + Objeto.Respuestas[k].Count)).ToString();

                //set the title
                testChart.Title.Text = Objeto.preguntaNombres[k][0];

                //create the ranges for the chart
                var rangeLabel = worksheet.Cells[string.Format("B1:{0}1", Columna)];//  "B1:K1"];
                var range1 = worksheet.Cells[string.Format("B2:{0}2", Columna)];// "B2:K2"];
                //var range2 = worksheet.Cells["B3:K3"];

                //add the ranges to the chart
                testChart.Series.Add(range1, rangeLabel);
                //    lineChart.Series.Add(range2, rangeLabel);

                testChart.VaryColors = true;

                testChart.DataLabel.ShowValue = true;
                testChart.DataLabel.ShowPercent = true;
                testChart.DataLabel.ShowLeaderLines = true;

                //set the names of the legend
                testChart.Series[0].Header = worksheet.Cells["A3"].Value.ToString();
                //    lineChart.Series[1].Header = worksheet.Cells["A3"].Value.ToString();

                //position of the legend
                testChart.Legend.Position = eLegendPosition.Right;
                //pieChart.XAxis.Font.Size = 14;
                //pieChart.YAxis.Font.Size = 14;
                //size of the chart
                testChart.SetSize(800, 670);

                //add the chart at cell B6
                testChart.SetPosition(0, 0, 0, 0);
            }
            return excelPackage.GetAsByteArray();
        }
        public byte[] pieChart(List<Preguntas_Respuestas> Lista_Preguntas, int Cant_Preguntas)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            var excelPackage = new ExcelPackage();


            List<Datos> Datos_grafica = new List<Datos>();
            List<List<string>> stringRespuestas = new List<List<string>>();
            List<List<int>> intRespuestas = new List<List<int>>();
            List<List<string>> NombresPreguntas = new List<List<string>>();
            List<List<int>> PreguntasNum = new List<List<int>>();
            List<List<int>> RespuestasNum = new List<List<int>>();
            for (int i = 1; i <= Cant_Preguntas; i++)
            {
                List<int> tempRespuestas = new List<int>();
                List<string> tempNombres = new List<string>();
                List<int> TempNumpPreg = new List<int>();
                List<int> TempNumRes = new List<int>();
                List<string> TempRespStri = new List<string>();
                for (int j = 0; j < Lista_Preguntas.Count; j++)
                {
                    if (Lista_Preguntas[j].numeroPregunta == i)
                    {

                        tempRespuestas.Add(Lista_Preguntas[j].cantidadRespuestas);
                        tempNombres.Add(Lista_Preguntas[j].preguntaNombre);
                        TempNumpPreg.Add(Lista_Preguntas[j].numeroPregunta);
                        TempNumRes.Add(Lista_Preguntas[j].numeroRespuesta);
                        TempRespStri.Add(Lista_Preguntas[j].Respuesta);

                    }
                }
                intRespuestas.Add(tempRespuestas);
                NombresPreguntas.Add(tempNombres);
                PreguntasNum.Add(TempNumpPreg);
                RespuestasNum.Add(TempNumRes);
                stringRespuestas.Add(TempRespStri);
                Datos_grafica.Add(new Datos
                {
                    preguntaNombres = NombresPreguntas,
                    Respuestas = intRespuestas,
                    numeroPregunta = PreguntasNum,
                    numeroRespuesta = RespuestasNum,
                    Respuestas_string = stringRespuestas

                });

            }

            var Objeto = Datos_grafica[0];

            for (int k = 0; k < Objeto.preguntaNombres.Count; k++)
            {
                ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add(string.Format("{0}", Objeto.preguntaNombres[k][0]));

                worksheet.PrinterSettings.Orientation = eOrientation.Landscape;
                int x = 65;
                for (int i = 1; i <= Objeto.Respuestas[k].Count; i++)
                {
                    worksheet.Cells[1, i + 1].Value = Objeto.Respuestas_string[k][i - 1] /* + "  -  Total: " + Objeto.Respuestas[k][i - 1].ToString()*/;
                    worksheet.Cells[2, i + 1].Value = Objeto.Respuestas[k][i - 1];
                    x += i;
                }

                worksheet.Cells[3, 1].Value = "Respuestas \ntotales";
                worksheet.Cells[2, 1].Style.Font.Color.SetColor(Color.White);
                //create a new piechart of type Line
                ExcelPieChart pieChart = worksheet.Drawings.AddChart("PieChart", eChartType.Pie) as ExcelPieChart;
                pieChart.Font.Size = 14;
                string Columna = ((char)(65 + Objeto.Respuestas[k].Count)).ToString();

                //set the title
                pieChart.Title.Text = Objeto.preguntaNombres[k][0];

                //create the ranges for the chart
                var rangeLabel = worksheet.Cells[string.Format("B1:{0}1", Columna)];//  "B1:K1"];
                var range1 = worksheet.Cells[string.Format("B2:{0}2", Columna)];// "B2:K2"];
                //var range2 = worksheet.Cells["B3:K3"];

                //add the ranges to the chart
                pieChart.Series.Add(range1, rangeLabel);
                //    lineChart.Series.Add(range2, rangeLabel);

                pieChart.VaryColors = true;

                pieChart.DataLabel.ShowValue = true;
                pieChart.DataLabel.ShowPercent = true;
                pieChart.DataLabel.ShowLeaderLines = true;
                pieChart.DataLabel.ShowCategory = true;

                //set the names of the legend
                pieChart.Series[0].Header = worksheet.Cells["A3"].Value.ToString();
                //    lineChart.Series[1].Header = worksheet.Cells["A3"].Value.ToString();

                //position of the legend
                pieChart.Legend.Position = eLegendPosition.Right;
                //pieChart.XAxis.Font.Size = 14;
                //pieChart.YAxis.Font.Size = 14;
                //size of the chart
                pieChart.SetSize(800, 670);

                //add the chart at cell B6
                pieChart.SetPosition(0, 0, 0, 0);
            }
            return excelPackage.GetAsByteArray();
        }
        public byte[] doughnutChart(List<Preguntas_Respuestas> Lista_Preguntas, int Cant_Preguntas)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            var excelPackage = new ExcelPackage();


            List<Datos> Datos_grafica = new List<Datos>();
            List<List<string>> stringRespuestas = new List<List<string>>();
            List<List<int>> intRespuestas = new List<List<int>>();
            List<List<string>> NombresPreguntas = new List<List<string>>();
            List<List<int>> PreguntasNum = new List<List<int>>();
            List<List<int>> RespuestasNum = new List<List<int>>();
            for (int i = 1; i <= Cant_Preguntas; i++)
            {
                List<int> tempRespuestas = new List<int>();
                List<string> tempNombres = new List<string>();
                List<int> TempNumpPreg = new List<int>();
                List<int> TempNumRes = new List<int>();
                List<string> TempRespStri = new List<string>();
                for (int j = 0; j < Lista_Preguntas.Count; j++)
                {
                    if (Lista_Preguntas[j].numeroPregunta == i)
                    {

                        tempRespuestas.Add(Lista_Preguntas[j].cantidadRespuestas);
                        tempNombres.Add(Lista_Preguntas[j].preguntaNombre);
                        TempNumpPreg.Add(Lista_Preguntas[j].numeroPregunta);
                        TempNumRes.Add(Lista_Preguntas[j].numeroRespuesta);
                        TempRespStri.Add(Lista_Preguntas[j].Respuesta);

                    }
                }
                intRespuestas.Add(tempRespuestas);
                NombresPreguntas.Add(tempNombres);
                PreguntasNum.Add(TempNumpPreg);
                RespuestasNum.Add(TempNumRes);
                stringRespuestas.Add(TempRespStri);
                Datos_grafica.Add(new Datos
                {
                    preguntaNombres = NombresPreguntas,
                    Respuestas = intRespuestas,
                    numeroPregunta = PreguntasNum,
                    numeroRespuesta = RespuestasNum,
                    Respuestas_string = stringRespuestas

                });

            }

            var Objeto = Datos_grafica[0];

            for (int k = 0; k < Objeto.preguntaNombres.Count; k++)
            {
                ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add(string.Format("{0}", Objeto.preguntaNombres[k][0]));

                worksheet.PrinterSettings.Orientation = eOrientation.Landscape;
                int x = 65;
                for (int i = 1; i <= Objeto.Respuestas[k].Count; i++)
                {
                    worksheet.Cells[1, i + 1].Value = Objeto.Respuestas_string[k][i - 1] /* + "  -  Total: " + Objeto.Respuestas[k][i - 1].ToString()*/;
                    worksheet.Cells[2, i + 1].Value = Objeto.Respuestas[k][i - 1];
                    x += i;
                }

                worksheet.Cells[3, 1].Value = "Respuestas \ntotales";
                worksheet.Cells[2, 1].Style.Font.Color.SetColor(Color.White);
                //create a new piechart of type Line
                ExcelPieChart pieChart = worksheet.Drawings.AddChart("PieChart", eChartType.Doughnut) as ExcelPieChart;
                pieChart.Font.Size = 14;
                string Columna = ((char)(65 + Objeto.Respuestas[k].Count)).ToString();

                //set the title
                pieChart.Title.Text = Objeto.preguntaNombres[k][0];

                //create the ranges for the chart
                var rangeLabel = worksheet.Cells[string.Format("B1:{0}1", Columna)];//  "B1:K1"];
                var range1 = worksheet.Cells[string.Format("B2:{0}2", Columna)];// "B2:K2"];
                //var range2 = worksheet.Cells["B3:K3"];

                //add the ranges to the chart
                pieChart.Series.Add(range1, rangeLabel);
                //    lineChart.Series.Add(range2, rangeLabel);

                pieChart.VaryColors = true;

                pieChart.DataLabel.ShowValue = true;
                pieChart.DataLabel.ShowPercent = true;
                pieChart.DataLabel.ShowLeaderLines = true;
                pieChart.DataLabel.ShowCategory = true;

                //set the names of the legend
                pieChart.Series[0].Header = worksheet.Cells["A3"].Value.ToString();
                //    lineChart.Series[1].Header = worksheet.Cells["A3"].Value.ToString();

                //position of the legend
                pieChart.Legend.Position = eLegendPosition.Right;
                //pieChart.XAxis.Font.Size = 14;
                //pieChart.YAxis.Font.Size = 14;
                //size of the chart
                pieChart.SetSize(800, 670);

                //add the chart at cell B6
                pieChart.SetPosition(0, 0, 0, 0);
            }
            return excelPackage.GetAsByteArray();
        }
        public Datos Dashboard(List<Preguntas_Respuestas> Lista_Preguntas, int Cant_Preguntas)
        {
            List<Datos> Datos_grafica = new List<Datos>();
            List<List<string>> stringRespuestas = new List<List<string>>();
            List<List<int>> intRespuestas = new List<List<int>>();
            List<List<string>> NombresPreguntas = new List<List<string>>();
            List<List<int>> PreguntasNum = new List<List<int>>();
            List<List<int>> RespuestasNum = new List<List<int>>();
            for (int i = 1; i <= Cant_Preguntas; i++)
            {
                List<int> tempRespuestas = new List<int>();
                List<string> tempNombres = new List<string>();
                List<int> TempNumpPreg = new List<int>();
                List<int> TempNumRes = new List<int>();
                List<string> TempRespStri = new List<string>();
                for (int j = 0; j < Lista_Preguntas.Count; j++)
                {
                    if (Lista_Preguntas[j].numeroPregunta == i)
                    {
                        tempRespuestas.Add(Lista_Preguntas[j].cantidadRespuestas);
                        tempNombres.Add(Lista_Preguntas[j].preguntaNombre);
                        TempNumpPreg.Add(Lista_Preguntas[j].numeroPregunta);
                        TempNumRes.Add(Lista_Preguntas[j].numeroRespuesta);
                        TempRespStri.Add(Lista_Preguntas[j].Respuesta);
                    }
                }
                intRespuestas.Add(tempRespuestas);
                NombresPreguntas.Add(tempNombres);
                PreguntasNum.Add(TempNumpPreg);
                RespuestasNum.Add(TempNumRes);
                stringRespuestas.Add(TempRespStri);
                Datos_grafica.Add(new Datos
                {
                    preguntaNombres = NombresPreguntas,
                    Respuestas = intRespuestas,
                    numeroPregunta = PreguntasNum,
                    numeroRespuesta = RespuestasNum,
                    Respuestas_string = stringRespuestas

                });

            }
            List<Datos> Datos_Dashboard = new List<Datos>();

            for (int j = 0; j < Datos_grafica.Count; j++)
            {
                for (int k = 0; k < Datos_grafica[j].preguntaNombres.Count; k++)
                {
                    for (int i = 1; i < Datos_grafica[j].preguntaNombres[k].Count; i++)
                    {
                        Datos_grafica[j].preguntaNombres[k].RemoveAt(i);
                    }
                }
            }



            return Datos_grafica[0];

        }
    }
}