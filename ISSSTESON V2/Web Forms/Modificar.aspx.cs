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
    public partial class Modificar : System.Web.UI.Page
    {
        List<string> preguntas = new List<string>();

        private void checarRol()
        {
            var usuario = (Usuarios)Session["User"];
            if (usuario.ID_rol == 2)
                Response.Redirect("../Error/Index");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                checarRol();

                buscarEncuestas();

                ClsEncuesta clsEncuesta = new ClsEncuesta();
                clsEncuesta.obtenerDepartamentos(cboDepto);
                cboDepto.Items.Insert(0, new ListItem("--Seleccionar Departamento--", "0"));
            }
            else
            {
                if (ViewState["preguntas"] != null)
                    preguntas = (List<string>)ViewState["preguntas"];
            }
        }

        private void buscarEncuestas()
        {
            ClsEncuesta clsEncuesta = new ClsEncuesta();
            clsEncuesta.obtenerNombreEncuestas(cboEncuestas);
            cboEncuestas.Items.Insert(0, new ListItem("--Seleccionar Encuesta--", "0"));
        }

        protected void cboEncuestas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboEncuestas.SelectedIndex != 0)
                traerEncuesta();
            else
                Response.Write("Seleccione una encuesta");

        }

        private void traerEncuesta()
        {
            preguntas.Clear();
            int noFolioBD = Convert.ToInt32(cboEncuestas.SelectedValue.ToString());
            int noFolio = noFolioBD % 10000, depto = noFolioBD / 10000;

            txtNoFolio.Text = noFolio.ToString();

            for (int x = 1; x < cboDepto.Items.Count; x++)
            {
                var aux = cboDepto.Items[x];
                if (Convert.ToInt16(aux.Value) == depto)
                {
                    cboDepto.SelectedIndex = x;
                    break;
                }
            }
            ClsEncuesta clsEncuesta = new ClsEncuesta(noFolioBD);
            ArrayList listaEncuesta = clsEncuesta.consultarEncuesta();

            llenarTabla(listaEncuesta);

            btnEliminarCabecera.Enabled = btnModificarCabecera.Enabled = true;
        }

        private void llenarTabla(ArrayList listaEncuesta)
        {
            System.Data.DataTable dataTable = new System.Data.DataTable();
            dataTable.Columns.AddRange(new System.Data.DataColumn[] { new System.Data.DataColumn("Pregunta"), new System.Data.DataColumn("Respuesta #1"),
                new System.Data.DataColumn("Respuesta #2"),new System.Data.DataColumn("Respuesta #3"),new System.Data.DataColumn("Respuesta #4")});

            foreach (ClsEncuesta.Preguntas pregunta in listaEncuesta)
            {
                string aux = string.Format("{0}\n{1}\n{2}\n", pregunta.pregunta, pregunta.r1, pregunta.r2);
                if (pregunta.r3 != null)
                {
                    aux += pregunta.r3 + "\n";
                    if (pregunta.r4 != null)
                        aux += pregunta.r4 + "\n";
                }
                preguntas.Add(aux.Remove(aux.Length - 1));
                dataTable.Rows.Add(aux.Remove(aux.Length - 1).Split('\n'));
            }

            ViewState["preguntas"] = preguntas;
            dgvPreguntas.DataSource = dataTable;
            dgvPreguntas.DataBind();
        }

        private void llenarTabla()
        {
            System.Data.DataTable dataTable = new System.Data.DataTable();
            dataTable.Columns.AddRange(new System.Data.DataColumn[] { new System.Data.DataColumn("Pregunta"), new System.Data.DataColumn("Respuesta #1"),
                new System.Data.DataColumn("Respuesta #2"),new System.Data.DataColumn("Respuesta #3"),new System.Data.DataColumn("Respuesta #4")});
            for (int x = 0; x < preguntas.Count; x++)
                dataTable.Rows.Add(preguntas[x].Split('\n'));
            dgvPreguntas.DataSource = dataTable;
            dgvPreguntas.DataBind();
        }

        protected void btnModificarCabecera_Click(object sender, EventArgs e)
        {
            int folioActual = Convert.ToInt32(cboEncuestas.SelectedValue.ToString());
            int folioNuevo = Convert.ToInt32(txtNoFolio.Text) + (Convert.ToInt16(cboDepto.SelectedValue.ToString()) * 10000);
            bool modificacion = false;

            ClsEncuesta clsEncuesta = new ClsEncuesta(folioActual);

            string aux = cboEncuestas.SelectedItem.ToString();
            if (txtNuevoNombre.Text != cboEncuestas.SelectedItem.ToString() && txtNuevoNombre.Text != "")
                modificacion = clsEncuesta.modificarNombreEncuesta(txtNuevoNombre.Text);
            if (folioActual != folioNuevo && cboDepto.SelectedIndex != 0)
                modificacion = clsEncuesta.modificarFolioEncuesta(folioNuevo);

            if (modificacion)
            {
                buscarEncuestas();
                txtNoFolio.Text = txtNuevoNombre.Text = "";
                cboDepto.SelectedIndex = 0;
                cboEncuestas.SelectedIndex = 0;
                btnEliminarCabecera.Enabled = btnModificarCabecera.Enabled = false;
                dgvPreguntas.DataSource = null;
                dgvPreguntas.DataBind();
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "error('Modificación realizada.');", true);
            }
        }

        protected void btnEliminarCabecera_Click(object sender, EventArgs e)
        {
            ClsEncuesta clsEncuesta = new ClsEncuesta(Convert.ToInt32(cboEncuestas.SelectedValue.ToString()));
            clsEncuesta.eliminarEncuesta();
            buscarEncuestas();
            dgvPreguntas.DataSource = null;
            dgvPreguntas.DataBind();
            txtNoFolio.Text = txtNuevoNombre.Text = "";
            cboDepto.SelectedIndex = 0;
            cboEncuestas.SelectedIndex = 0;
            btnEliminarCabecera.Enabled = btnModificarCabecera.Enabled = false;
            ClientScript.RegisterStartupScript(this.GetType(), "alert", "error('Eliminación realizada.');", true);
        }

        protected void lblAgregar_Click(object sender, EventArgs e)
        {
            TextBox txtp = dgvPreguntas.FooterRow.FindControl("txtNuevaP") as TextBox, txtr1 = dgvPreguntas.FooterRow.FindControl("txtNR1") as TextBox;
            TextBox txtr2 = dgvPreguntas.FooterRow.FindControl("txtNR2") as TextBox, txtr3 = dgvPreguntas.FooterRow.FindControl("txtNR3") as TextBox;
            TextBox txtr4 = dgvPreguntas.FooterRow.FindControl("txtNR4") as TextBox;

            if (txtp.Text != "")
            {
                if (txtr1.Text != "" && txtr2.Text != "")
                {
                    int noPregunta = dgvPreguntas.Rows.Count + 1;
                    ClsEncuesta clsEncuesta = new ClsEncuesta(Convert.ToInt32(cboEncuestas.SelectedValue.ToString()));
                    clsEncuesta.agregarPregunta(string.Format("0. {0}", txtp.Text), noPregunta);
                    clsEncuesta.agregarRespuesta(txtr1.Text, noPregunta, 1);
                    clsEncuesta.agregarRespuesta(txtr2.Text, noPregunta, 2);
                    if (txtr3.Text != "")
                    {
                        clsEncuesta.agregarRespuesta(txtr3.Text, noPregunta, 3);
                        if (txtr4.Text != "")
                            clsEncuesta.agregarRespuesta(txtr4.Text, noPregunta, 4);
                    }
                    traerEncuesta();
                }
                else
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "error('Deben existir mínimo dos respuestas.');", true);
                //Response.Write("Deben existir mínimo dos respuestas.<br/>");
            }
            else
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "error('Favor de agregar la pregunta.');", true);

        }

        protected void dgvPreguntas_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            dgvPreguntas.EditIndex = -1;
            llenarTabla();
        }

        protected void dgvPreguntas_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            ClsEncuesta clsEncuesta = new ClsEncuesta(Convert.ToInt32(cboEncuestas.SelectedValue.ToString()));
            List<int> idfichas = clsEncuesta.fichasEncuesta();

            if (preguntas.Count == 1 && e.RowIndex + 1 == 1)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "error('La encuesta se quedará sin preguntas. Mejor elimina la encuesta');", true);
                //Response.Write("Sería mejor eliminar toda la encuesta ya que se quedaría sin preguntas,<br/>");
                //Response.Write("o agregar otra pregunta y después eliminar esta.");
            }
            else
            {
                for (int x = e.RowIndex + 1; x < preguntas.Count; x++)
                {
                    for (int y = 0; y < idfichas.Count; y++)
                        clsEncuesta.recorrerRespuestaCapturada(idfichas[y], x + 1, x);
                    clsEncuesta.recorrerPreguntas(x + 1, x);
                }
                clsEncuesta.eliminarPregunta(preguntas.Count);
                traerEncuesta();
            }
        }

        protected void dgvPreguntas_RowEditing(object sender, GridViewEditEventArgs e)
        {
            dgvPreguntas.EditIndex = e.NewEditIndex;
            llenarTabla();
            dgvPreguntas.EditRowStyle.BackColor = System.Drawing.Color.White;
        }

        protected void dgvPreguntas_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            TextBox txtp = dgvPreguntas.Rows[e.RowIndex].FindControl("txtEditP") as TextBox, txtr1 = dgvPreguntas.Rows[e.RowIndex].FindControl("txtEditR1") as TextBox;
            TextBox txtr2 = dgvPreguntas.Rows[e.RowIndex].FindControl("txtEditR2") as TextBox, txtr3 = dgvPreguntas.Rows[e.RowIndex].FindControl("txtEditR3") as TextBox;
            TextBox txtr4 = dgvPreguntas.Rows[e.RowIndex].FindControl("txtEditR4") as TextBox;

            if (txtp.Text != "")
            {
                if (txtr1.Text != "" && txtr2.Text != "")
                {
                    int noPregunta = e.RowIndex + 1;
                    ClsEncuesta clsEncuesta = new ClsEncuesta(Convert.ToInt32(cboEncuestas.SelectedValue.ToString()));
                    clsEncuesta.eliminarPregunta(noPregunta);
                    clsEncuesta.agregarPregunta(string.Format("0. {0}", txtp.Text), noPregunta);
                    clsEncuesta.agregarRespuesta(txtr1.Text, noPregunta, 1);
                    clsEncuesta.agregarRespuesta(txtr2.Text, noPregunta, 2);
                    if (txtr3.Text != "")
                    {
                        clsEncuesta.agregarRespuesta(txtr3.Text, noPregunta, 3);
                        if (txtr4.Text != "")
                            clsEncuesta.agregarRespuesta(txtr4.Text, noPregunta, 4);
                    }
                    dgvPreguntas.EditIndex = -1;
                    traerEncuesta();
                }
                else
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "error('Deben existir mínimo dos respuestas.');", true);
                //Response.Write("Deben existir mínimo dos respuestas.<br/>");
            }
            else
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "error('Favor de agregar la pregunta.');", true);

        }
    }
}