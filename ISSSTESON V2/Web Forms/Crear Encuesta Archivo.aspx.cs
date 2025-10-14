using ISSSTESON_V2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ISSSTESON_V2.Web_Forms
{
    public partial class Crear_Encuesta_Archivo : System.Web.UI.Page
    {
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

                ClsEncuesta clsEncuesta = new ClsEncuesta();
                clsEncuesta.obtenerDepartamentos(cboDepto);
                cboDepto.Items.Insert(0, new ListItem("--Seleccionar Departamento--", "0"));
            }
            else
            {
                if (ViewState["nombreArchivo"] != null)
                    txtNombre.Text = (string)ViewState["nombreArchivo"];
            }
            subirArchivo();
        }

        private void subirArchivo()
        {
            if (FileUpload1.HasFile)
            {
                string texto = " ";
                string nombreArchivo = FileUpload1.FileName;
                string extension = System.IO.Path.GetExtension(nombreArchivo).ToLower();
                string rutaServidor = Server.MapPath("~/Archivos/" + nombreArchivo);
                if (extension == ".docx" || extension == ".txt")
                {
                    FileUpload1.SaveAs(rutaServidor);
                    switch (extension)
                    {
                        case ".docx":
                            Microsoft.Office.Interop.Word.Document encuesta = new Microsoft.Office.Interop.Word.Document();
                            Microsoft.Office.Interop.Word.Application wordApp = new Microsoft.Office.Interop.Word.Application();
                            var nada = System.Reflection.Missing.Value;
                            encuesta = wordApp.Documents.Open(rutaServidor, nada, nada, nada, nada, nada, nada, nada, nada, nada, nada, nada, nada, nada, nada, nada);
                            encuesta.ActiveWindow.Selection.WholeStory();
                            texto = encuesta.ActiveWindow.Selection.Text;
                            encuesta.Close(false);
                            wordApp.Quit(false);
                            llenarTabla(texto);
                            break;
                        case ".txt":
                            System.IO.StreamReader streamReader = new System.IO.StreamReader(rutaServidor);
                            texto = streamReader.ReadToEnd() + "=";
                            streamReader.Close();
                            llenarTabla(texto.Replace("\n", ""));
                            break;
                    }
                    System.IO.File.Delete(rutaServidor);
                    btnGuardar.Enabled = true;

                    ViewState["nombreArchivo"] = nombreArchivo;
                    ViewState["textoArchivo"] = texto;

                    //lblEncuesta.Text = string.Format("Nombre: '{0}'.", nombreArchivo);
                    txtNombre.Text = nombreArchivo;
                }
                else
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "error('Tipo de archivo no admitido. Intente subir solo archivos .txt o .docx.');", true);
            }
        }

        private void llenarTabla(string texto)
        {
            ClsFormato formato = new ClsFormato();
            string preguntas = formato.Texto(texto);
            string[] aux = preguntas.Remove(preguntas.Length - 1).Split('$');
            System.Data.DataTable dataTable = new System.Data.DataTable();
            dataTable.Columns.AddRange(new System.Data.DataColumn[] { new System.Data.DataColumn("Pregunta"), new System.Data.DataColumn("Respuesta #1"),
            new System.Data.DataColumn("Respuesta #2"),new System.Data.DataColumn("Respuesta #3"),new System.Data.DataColumn("Respuesta #4")});
            for (int x = 0; x < aux.Length; x++)
                if (aux[x] != "")
                    dataTable.Rows.Add(aux[x].Remove(aux[x].Length - 1).Split('\n'));
            dgvPreguntas.DataSource = dataTable;
            dgvPreguntas.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cboDepto.SelectedIndex != 0)
            {
                string nombre = (string)ViewState["nombreArchivo"];
                string texto = (string)ViewState["textoArchivo"];
                string[] vs = nombre.Split('-');

                ClsFormato formato = new ClsFormato();
                texto = formato.Texto(texto);

                formato.PrepararPreguntas(formato.Texto(texto), Convert.ToInt32(vs[1].Split('.').First()) + (Convert.ToInt16(cboDepto.SelectedValue.ToString()) * 10000), vs[0]);

                btnGuardar.Enabled = false;
                dgvPreguntas.DataSource = null;
                ViewState["nombreArchivo"] = null;
                dgvPreguntas.DataBind();
                cboDepto.SelectedIndex = 0;
                txtNombre.Text = "";
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "error('Encuesta guardada.');", true);
                //Response.Write("Encuesta guadada");
            }
            else
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "error('Seleccione a que departamento pertenecerá la encuesta.');", true);

        }
    }
}