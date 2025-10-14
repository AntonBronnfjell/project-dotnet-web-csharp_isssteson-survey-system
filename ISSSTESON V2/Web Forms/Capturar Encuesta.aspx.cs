using ISSSTESON_V2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;

namespace ISSSTESON_V2.Web_Forms
{
    public partial class Capturar_Encuesta : System.Web.UI.Page
    {
        int contPregunta = 0;
        int[] respuestasNumero = new int[1];
        string[] cuestionamientos, respuestas = new string[1];

        private bool checarRol()
        {
            bool rol = false;
            var usuario = (Usuarios)Session["User"];
            if (usuario.ID_rol == 1)
            {
                rol = true;
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "error('Debido a su rol de administrador, no puede capturar encuestas.');", true);
                cboEncuestas.Enabled = radResp1.Enabled = radResp2.Enabled = radResp3.Enabled = radResp4.Enabled = false;
                btnAnterior.Enabled = btnCapturar.Enabled = btnSiguiente.Enabled = false;
            }
            return rol;
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!checarRol())
                {
                    ClsEncuesta clsEncuesta = new ClsEncuesta();
                    clsEncuesta.obtenerNombreEncuestas(cboEncuestas);
                }
                cboEncuestas.Items.Insert(0, new ListItem("--Seleccionar Encuesta--", "0"));
            }
            else
            {
                if (ViewState["cont"] != null)
                    contPregunta = (int)ViewState["cont"];
                if (ViewState["preguntas"] != null)
                    cuestionamientos = (string[])ViewState["preguntas"];
                if (ViewState["respuestas"] != null)
                    respuestas = (string[])ViewState["respuestas"];
                if (ViewState["respuestasNo"] != null)
                    respuestasNumero = (int[])ViewState["respuestasNo"];
            }
        }

        private void traerEncuesta()
        {
            ClsEncuesta clsEncuesta = new ClsEncuesta(Convert.ToInt32(cboEncuestas.SelectedValue.ToString()));
            ArrayList listaEncuesta = clsEncuesta.consultarEncuesta();
            mostrarEncuesta(listaEncuesta);

            cuestionamientos = (string[])ViewState["preguntas"];
            respuestas = new string[cuestionamientos.Length];
            respuestasNumero = new int[cuestionamientos.Length];
            mostrarPregunta();

            cboEncuestas.Enabled = false;
        }

        protected void cboEncuestas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboEncuestas.SelectedIndex != 0)
            {
                traerEncuesta();
            }
            else
            {

            }
        }

        private void mostrarEncuesta(ArrayList listaEncuesta)
        {
            string encuestaCompleta = "";
            foreach (ClsEncuesta.Preguntas pregunta in listaEncuesta)
            {
                encuestaCompleta += string.Format("{0}\n{1}\n{2}\n", pregunta.pregunta.ToString(), pregunta.r1.ToString(), pregunta.r2.ToString());
                if (pregunta.r3 != null)
                {
                    encuestaCompleta += pregunta.r3.ToString() + "\n";
                    if (pregunta.r4 != null)
                        encuestaCompleta += pregunta.r4.ToString() + "\n";
                }
                encuestaCompleta += "\n";
            }
            encuestaCompleta = encuestaCompleta.Remove(encuestaCompleta.Length - 2);

            ClsFormato clsFormato = new ClsFormato();
            string aux = clsFormato.Texto(encuestaCompleta.Replace("\n", "\r"));

            ViewState["preguntas"] = aux.Split('$');
        }

        private void mostrarPregunta()
        {
            ViewState["respuestasNo"] = respuestasNumero;
            ViewState["respuestas"] = respuestas;
            ViewState["cont"] = contPregunta;
            lblPregTot.Text = string.Format("PREGUNTA {0} DE {1}", contPregunta + 1, cuestionamientos.Length);
            lblPregAct.Text = radResp1.Text = radResp1.Text = radResp1.Text = radResp1.Text = "";
            string[] preg = cuestionamientos[contPregunta].Split('\n');

            lblPregAct.Text = preg[0];
            radResp1.Text = preg[1];
            radResp2.Text = preg[2];
            if (preg.Length >= 3 && preg[3] != "")
            {
                radResp3.Text = preg[3];
                radResp3.Visible = true;
                if (preg.Length >= 4 && preg[4] != "")
                {
                    radResp4.Text = preg[4];
                    radResp4.Visible = true;
                }
                else
                    radResp4.Visible = false;
            }
            else
                radResp3.Visible = radResp4.Visible = false;
        }

        protected void btnCapturar_Click(object sender, EventArgs e)
        {
            var usuario = (Usuarios)Session["User"];
            ClsEncuesta clsEncuesta = new ClsEncuesta(Convert.ToInt32(cboEncuestas.SelectedValue.ToString()));
            int noFicha = clsEncuesta.crearFicha(usuario.ID_Usuario);
            for (int x = 0; x < respuestasNumero.Length; x++)
                clsEncuesta.capturarRespuesta(noFicha, x + 1, respuestasNumero[x]);
            ClientScript.RegisterStartupScript(this.GetType(), "alert", "error('Encuesta capturada.');", true);
            reiniciar();
        }

        protected void btnAnterior_Click(object sender, EventArgs e)
        {
            if (contPregunta > 0)
            {
                contPregunta--;
                mostrarPregunta();
                activarAnterior();
            }
            if (contPregunta == 0)
                btnAnterior.Enabled = false;
        }

        protected void btnSiguiente_Click(object sender, EventArgs e)
        {
            if (contPregunta < cuestionamientos.Length)
            {
                contPregunta++;
                mostrarPregunta();

                btnSiguiente.Enabled = radResp1.Checked = radResp2.Checked = radResp3.Checked = radResp4.Checked = false;
                activarAnterior();
            }
            if (contPregunta > 0)
                btnAnterior.Enabled = true;
        }

       protected void radResp1_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton respuesta = sender as RadioButton;
            if (respuesta.Checked == true)
            {
                respuestas[contPregunta] = respuesta.Text;
                respuestasNumero[contPregunta] = Convert.ToInt16(respuesta.ID.Last().ToString());
                if (contPregunta < cuestionamientos.Length - 1)
                    btnSiguiente.Enabled = true;
                if (contPregunta == cuestionamientos.Length - 1)
                    btnCapturar.Enabled = true;
            }
        }

        private void activarAnterior()
        {
            if (radResp1.Text == respuestas[contPregunta])
                btnSiguiente.Enabled = radResp1.Checked = true;
            else if (radResp2.Text == respuestas[contPregunta])
                btnSiguiente.Enabled = radResp2.Checked = true;
            else if (radResp3.Text == respuestas[contPregunta])
                btnSiguiente.Enabled = radResp3.Checked = true;
            else if (radResp4.Text == respuestas[contPregunta])
                btnSiguiente.Enabled = radResp4.Checked = true;
        }

        private void reiniciar()
        {
            respuestas = new string[respuestas.Length];
            respuestasNumero = new int[respuestasNumero.Length];
            contPregunta = 0;

            ViewState["respuestasNo"] = null;
            ViewState["respuestas"] = null;
            ViewState["cont"] = null;

            cboEncuestas.Enabled = true;

            //mostrarPregunta();

            radResp1.Text = "Respuesta #1";
            radResp2.Text = "Respuesta #2";
            radResp3.Text = "Respuesta #3";
            radResp4.Text = "Respuesta #4";

            cboEncuestas.SelectedIndex = 0;

            radResp1.Visible = radResp2.Visible = radResp3.Visible = radResp4.Visible = true;

            lblPregAct.Text = "Pregunta Actual";
            lblPregTot.Text = "Preguntas Totales";

            btnAnterior.Enabled = btnCapturar.Enabled = btnSiguiente.Enabled = radResp1.Checked = radResp2.Checked = radResp3.Checked = radResp4.Checked = false;
        }
    }
}