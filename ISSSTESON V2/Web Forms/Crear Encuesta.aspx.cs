using ISSSTESON_V2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ISSSTESON_V2.Web_Forms
{
    public partial class Crear_Encuesta : System.Web.UI.Page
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
            if (IsPostBack)
            {
                if (ViewState["preguntas"] != null)
                    preguntas = (List<string>)ViewState["preguntas"];
            }
            else
            {
                checarRol();

                ClsEncuesta clsEncuesta = new ClsEncuesta();
                clsEncuesta.obtenerDepartamentos(cboDepto);
                cboDepto.Items.Insert(0, new ListItem("--Seleccionar Departamento--", "0"));

                preguntas.Add("\n\n\n\n");
                ViewState["preguntas"] = preguntas;
                MostrarPreguntas();
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNoFolio.Text != "" && txtNombre.Text != "" && cboDepto.SelectedIndex != 0)
            {
                if (preguntas.Count > 1 || (preguntas.Count == 1 && preguntas[0] != "\n\n\n\n"))
                {
                    int noFOlio = Convert.ToInt16(txtNoFolio.Text) + (Convert.ToInt16(cboDepto.SelectedValue.ToString()) * 10000);
                    ClsEncuesta clsEncuesta = new ClsEncuesta(Convert.ToInt16(txtNoFolio.Text) + (Convert.ToInt16(cboDepto.SelectedValue.ToString()) * 10000));
                    if (clsEncuesta.crearEncuesta(txtNombre.Text))
                    {
                        for (int x = 0; x < preguntas.Count; x++)
                        {
                            string pregunta = preguntas[x];
                            if (pregunta != "" && pregunta != "\n")
                            {
                                string[] Seccion = pregunta.Split('\n');
                                clsEncuesta.agregarPregunta(string.Format(". {0}", Seccion[0]), x + 1); //Agregar pregunta de la encuesta
                                for (int z = 1; z < Seccion.Length; z++)
                                {
                                    clsEncuesta.agregarRespuesta(Seccion[z], x + 1, z); //Agregar respuesta de la pregunta
                                }
                            }
                        }
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", "error('Encuesta guardada correctamente.');", true);
                        reiniciar();
                    }
                    else
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", "error('Error al crear encuesta. Verifique que el departamento es el correcto o intente con otro folio.');", true);
                }
                else
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "error('La encuesta aun no tiene preguntas.');", true);
            }
            else
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "error('Debe agregar un número de folio, un nombre válido y a qué departamento pertenece la encuesta.');", true);

        }

        private void reiniciar()
        {
            txtNombre.Text = txtNoFolio.Text = "";
            cboDepto.SelectedIndex = 0;
            preguntas.Clear();
            preguntas.Add("\n\n\n\n");
            MostrarPreguntas();
        }

        private void MostrarPreguntas()
        {
            System.Data.DataTable dataTable = new System.Data.DataTable();
            dataTable.Columns.AddRange(new System.Data.DataColumn[] { new System.Data.DataColumn("Pregunta"), new System.Data.DataColumn("Respuesta #1"),
                new System.Data.DataColumn("Respuesta #2"),new System.Data.DataColumn("Respuesta #3"),new System.Data.DataColumn("Respuesta #4")});
            for (int x = 0; x < preguntas.Count; x++)
                dataTable.Rows.Add(preguntas[x].Split('\n'));
            dgvPreguntas.DataSource = dataTable;
            dgvPreguntas.DataBind();
        }

        protected void dgvPreguntas_RowEditing(object sender, GridViewEditEventArgs e)
        {
            dgvPreguntas.EditIndex = e.NewEditIndex;
            MostrarPreguntas();
            dgvPreguntas.EditRowStyle.BackColor = System.Drawing.Color.White;
        }

        protected void dgvPreguntas_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            dgvPreguntas.EditIndex = -1;
            MostrarPreguntas();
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
                    string pregunta = string.Format("{0}\n{1}\n{2}\n", txtp.Text, txtr1.Text, txtr2.Text);
                    if (txtr3.Text != "")
                    {
                        pregunta += txtr3.Text + "\n";
                        if (txtr4.Text != "")
                            pregunta += txtr4.Text + "\n";
                    }
                    preguntas[e.RowIndex] = pregunta.Remove(pregunta.Length - 1);
                    ViewState["preguntas"] = preguntas;
                    dgvPreguntas.EditIndex = -1;
                    MostrarPreguntas();
                }
                else
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "error('Deben existir mínimo dos respuestas.');", true);
            }
            else
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "error('Favor de agregar la pregunta.');", true);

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
                    string pregunta = string.Format("{0}\n{1}\n{2}\n", txtp.Text, txtr1.Text, txtr2.Text);
                    if (txtr3.Text != "")
                    {
                        pregunta += txtr3.Text + "\n";
                        if (txtr4.Text != "")
                            pregunta += txtr4.Text + "\n";
                    }
                    if (preguntas.Count > 1 || (preguntas.Count == 1 && preguntas[0] != "\n\n\n\n"))
                        preguntas.Add(pregunta.Remove(pregunta.Length - 1));
                    else
                        preguntas[0] = pregunta.Remove(pregunta.Length - 1);

                    ViewState["preguntas"] = preguntas;
                    MostrarPreguntas();
                }
                else
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "error('Deben existir mínimo dos respuestas.');", true);
            }
            else
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "error('Favor de agregar la pregunta.');", true);

        }

        protected void dgvPreguntas_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (preguntas.Count == 1)
                preguntas[0] = "\n\n\n\n";
            else
                preguntas.RemoveAt(e.RowIndex);
            MostrarPreguntas();
        }
    }
}