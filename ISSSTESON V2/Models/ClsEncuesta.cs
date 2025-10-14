using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Collections;

namespace ISSSTESON_V2.Models
{
    public class ClsEncuesta : ClsConexion
    {
        public struct Preguntas
        {
            public string pregunta, r1, r2, r3, r4;
        }

        Preguntas preguntas;

        public string Pregunta
        {
            get { return preguntas.pregunta; }
            set { preguntas.pregunta = value; }
        }
        public string R1
        {
            get { return preguntas.r1; }
            set { preguntas.r1 = value; }
        }
        public string R2
        {
            get { return preguntas.r2; }
            set { preguntas.r2 = value; }
        }
        public string R3
        {
            get { return preguntas.r3; }
            set { preguntas.r3 = value; }
        }
        public string R4
        {
            get { return preguntas.r4; }
            set { preguntas.r4 = value; }
        }

        int noFolio;

        public ClsEncuesta(int noFolio)
        {
            this.noFolio = noFolio;
        }

        public ClsEncuesta() { }

        #region Crear_Encuesta

        public bool crearEncuesta(string nombreEncuesta)
        {
            bool agregada = false;
            AbrirConexion();
            try
            {
                using (ObjComan = new System.Data.SqlClient.SqlCommand("nuevaEncuesta", ObjConec))
                {
                    ObjComan.CommandType = System.Data.CommandType.StoredProcedure;
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noFolio", noFolio));
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@nombre", nombreEncuesta));
                    ObjComan.ExecuteNonQuery();
                    agregada = true;
                }
            }
            catch { }
            if (ObjConec.State == System.Data.ConnectionState.Open)
                ObjConec.Close();
            return agregada;
        }

        public bool agregarPregunta(string preguntaX, int noPreg)
        {
            bool agregada = false;
            AbrirConexion();
            try
            {
                string aux = depurarPregunta(preguntaX);
                using (ObjComan = new System.Data.SqlClient.SqlCommand("agregarPreguntas", ObjConec))
                {
                    ObjComan.CommandType = System.Data.CommandType.StoredProcedure;
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@folioEncuesta", noFolio));
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noPregunta", noPreg));
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@pregunta", aux));
                    ObjComan.ExecuteNonQuery();
                    agregada = true;
                }
            }
            catch { }
            if (ObjConec.State == System.Data.ConnectionState.Open)
                ObjConec.Close();
            return agregada;
        }

        private string depurarPregunta(string frase)
        {
            string[] aux = frase.Split(' ');
            string preg = "";
            for (int x = 1; x < aux.Length; x++)
                preg += aux[x] + " ";
            return preg.Remove(preg.Length - 1);
        }

        public bool agregarRespuesta(string respuesta, int noPreg, int noResp)
        {
            bool agregada = false;
            AbrirConexion();
            try
            {
                using (ObjComan = new System.Data.SqlClient.SqlCommand("agregarRespuestas", ObjConec))
                {
                    ObjComan.CommandType = System.Data.CommandType.StoredProcedure;
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@folioEncuesta", noFolio));
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noPregunta", noPreg));
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noRespuesta", noResp));
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@respuesta", respuesta));
                    ObjComan.ExecuteNonQuery();
                    agregada = true;
                }
            }
            catch (Exception ex) { }
            if (ObjConec.State == System.Data.ConnectionState.Open)
                ObjConec.Close();
            return agregada;
        }

        public int crearFicha(int idUsuario)
        {
            int noFicha = 0;
            AbrirConexion();
            try
            {
                using (ObjComan = new System.Data.SqlClient.SqlCommand("nuevaFicha", ObjConec))
                {
                    ObjComan.CommandType = System.Data.CommandType.StoredProcedure;
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@idUsuario", idUsuario));
                    ObjComan.ExecuteNonQuery();
                    noFicha = obtenerFicha();
                }
            }
            catch { }
            if (ObjConec.State == System.Data.ConnectionState.Open)
                ObjConec.Close();
            return noFicha;
        }

        private int obtenerFicha()
        {
            int aux = 0;
            AbrirConexion();
            try
            {
                ObjComan.CommandText = "Select dbo.idFicha() As 'ID'";
                using (ObjReader = ObjComan.ExecuteReader())
                {
                    if (ObjReader.Read())
                        aux = Convert.ToInt32(ObjReader["ID"].ToString());
                }
            }
            catch { }
            if (ObjConec.State == System.Data.ConnectionState.Open)
                ObjConec.Close();
            return aux;
        }

        public bool capturarRespuesta(int idFicha, int noPregunta, int noRespuesta)
        {
            bool guardado = false;
            AbrirConexion();
            try
            {
                using (ObjComan = new System.Data.SqlClient.SqlCommand("capturarRespuesta", ObjConec))
                {
                    ObjComan.CommandType = System.Data.CommandType.StoredProcedure;
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@idFicha", idFicha));
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noFolio", noFolio));
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noPregunta", noPregunta));
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noRespuesta", noRespuesta));
                    ObjComan.ExecuteNonQuery();
                    guardado = true;
                }
            }
            catch { }
            if (ObjConec.State == System.Data.ConnectionState.Open)
                ObjConec.Close();
            return guardado;
        }

        #endregion

        #region Consultar_Encuesta

        public void obtenerDepartamentos(System.Web.UI.WebControls.DropDownList cboDeptos)
        {
            AbrirConexion();
            try
            {
                ObjComan.CommandText = "Select * From VW_Deptos";
                using (ObjReader = ObjComan.ExecuteReader())
                {
                    cboDeptos.DataSource = ObjReader;
                    cboDeptos.DataValueField = "ID_Depto";
                    cboDeptos.DataTextField = "Descripcion";
                    cboDeptos.DataBind();
                }
            }
            catch { }
            if (ObjConec.State == System.Data.ConnectionState.Open)
                ObjConec.Close();
        }

        public void obtenerNombreEncuestas(System.Web.UI.WebControls.DropDownList cboEncuesta)
        {
            AbrirConexion();
            try
            {
                ObjComan.CommandText = "Select * From VW_Encuesta";
                using (ObjReader = ObjComan.ExecuteReader())
                {
                    cboEncuesta.DataSource = ObjReader;
                    cboEncuesta.DataValueField = "Folio";
                    cboEncuesta.DataTextField = "Nombre";
                    cboEncuesta.DataBind();
                }
            }
            catch { }
            if (ObjConec.State == System.Data.ConnectionState.Open)
                ObjConec.Close();
        }

        public ArrayList consultarEncuesta()
        {
            ArrayList listaPreguntas = new ArrayList();
            AbrirConexion();
            try
            {
                int noPreguntas = PreguntasEncuesta();
                for (int x = 0; x < noPreguntas; x++)
                {
                    string[] aux = consultarPregunta(x + 1).Split(';');
                    preguntas = new Preguntas();
                    NoSe(aux);
                    listaPreguntas.Add(preguntas);
                }
            }
            catch { }
            if (ObjConec.State == System.Data.ConnectionState.Open)
                ObjConec.Close();
            return listaPreguntas;
        }

        public void consultarEncuestaTabla()
        {
            System.Data.DataTable table = new System.Data.DataTable();
        }

        public void traerEncuesta()
        {

        }

        private int PreguntasEncuesta()
        {
            int aux = 0;
            AbrirConexion();
            try
            {
                ObjComan.CommandText = string.Format("Select dbo.noPreguntasTotales({0})", noFolio);
                ObjReader = ObjComan.ExecuteReader();
                if (ObjReader.Read())
                    aux = Convert.ToInt16(ObjReader[0].ToString());
            }
            catch { }
            if (ObjConec.State == System.Data.ConnectionState.Open)
                ObjConec.Close();
            return aux;
        }

        private string consultarPregunta(int noPregunta)
        {
            string PRs = "";
            AbrirConexion();
            try
            {
                ObjComan.CommandText = string.Format("Select dbo.Pregunta_Respuestas({0},{1})", noFolio, noPregunta);
                ObjReader = ObjComan.ExecuteReader();
                if (ObjReader.Read())
                    PRs = ObjReader[0].ToString();
            }
            catch { }
            if (ObjConec.State == System.Data.ConnectionState.Open)
                ObjConec.Close();
            return PRs;
        }

        private void NoSe(string[] tampoco)
        {
            preguntas.pregunta = tampoco[0];
            preguntas.r1 = tampoco[1];
            preguntas.r2 = tampoco[2];
            switch (tampoco.Length)
            {
                case 4:
                    preguntas.r3 = tampoco[3];
                    break;
                case 5:
                    preguntas.r3 = tampoco[3];
                    preguntas.r4 = tampoco[4];
                    break;
            }

        }

        public List<int> fichasEncuesta()
        {
            List<int> fichas = new List<int>();
            AbrirConexion();
            try
            {
                ObjComan.CommandText = string.Format("Select * From fichasEncuesta({0})", noFolio);
                ObjReader = ObjComan.ExecuteReader();
                while (ObjReader.Read())
                    fichas.Add(Convert.ToInt32(ObjReader[0].ToString()));
            }
            catch { }
            if (ObjConec.State == System.Data.ConnectionState.Open)
                ObjConec.Close();
            return fichas;
        }

        #endregion

        #region Actualizar_Encuesta

        public bool modificarPregunta(int noPregunta, string nuevaPregunta)
        {
            bool modificado = false;
            AbrirConexion();
            try
            {
                using (ObjComan = new System.Data.SqlClient.SqlCommand("modificarPregunta", ObjConec))
                {
                    ObjComan.CommandType = System.Data.CommandType.StoredProcedure;
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noFolio", noFolio));
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noPregunta", noPregunta));
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@nuevaPregunta", nuevaPregunta));
                    ObjComan.ExecuteNonQuery();
                    modificado = true;
                }
            }
            catch { }
            if (ObjConec.State == System.Data.ConnectionState.Open)
                ObjConec.Close();
            return modificado;
        }

        public bool modificarRespuesta(int noPregunta, int noRespuesta, string nuevaRespuesta)
        {
            bool modificado = false;
            AbrirConexion();
            try
            {
                using (ObjComan = new System.Data.SqlClient.SqlCommand("modificarRespuesta", ObjConec))
                {
                    ObjComan.CommandType = System.Data.CommandType.StoredProcedure;
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noFolio", noFolio));
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noPregunta", noPregunta));
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noRespuesta", noRespuesta));
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@nuevaRespuesta", nuevaRespuesta));
                    ObjComan.ExecuteNonQuery();
                    modificado = true;
                }
            }
            catch { }
            if (ObjConec.State == System.Data.ConnectionState.Open)
                ObjConec.Close();
            return modificado;
        }

        public void recorrerRespuestaCapturada(int idFicha, int noPreguntaDestino, int noPreguntaBorrada)
        {
            AbrirConexion();
            try
            {
                using (ObjComan = new System.Data.SqlClient.SqlCommand("recorrerRespuestaCapturada", ObjConec))
                {
                    ObjComan.CommandType = System.Data.CommandType.StoredProcedure;
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@idFicha", idFicha));
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noFolio", noFolio));
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noPreguntaDestino", noPreguntaDestino));
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noPreguntaBorrada", noPreguntaBorrada));
                    ObjComan.ExecuteNonQuery();
                }
            }
            catch { }
            if (ObjConec.State == System.Data.ConnectionState.Open)
                ObjConec.Close();
        }

        public bool modificarNombreEncuesta(string nombre)
        {
            bool modificado = false;
            AbrirConexion();
            try
            {
                using (ObjComan = new System.Data.SqlClient.SqlCommand("modificarNombreEncuesta", ObjConec))
                {
                    ObjComan.CommandType = System.Data.CommandType.StoredProcedure;
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noFolio", noFolio));
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@nombre", nombre));
                    ObjComan.ExecuteNonQuery();
                    modificado = true;
                }
            }
            catch { }
            if (ObjConec.State == System.Data.ConnectionState.Open)
                ObjConec.Close();
            return modificado;
        }

        public bool modificarFolioEncuesta(int noFolioNuevo)
        {
            bool modificado = false;
            AbrirConexion();
            try
            {
                using (ObjComan = new System.Data.SqlClient.SqlCommand("modificarFolioEncuesta", ObjConec))
                {
                    ObjComan.CommandType = System.Data.CommandType.StoredProcedure;
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noFolio", noFolio));
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noFolioNuevo", noFolioNuevo));
                    ObjComan.ExecuteNonQuery();
                    modificado = true;
                }
            }
            catch { }
            if (ObjConec.State == System.Data.ConnectionState.Open)
                ObjConec.Close();
            return modificado;
        }

        #endregion

        #region Eliminar_Encuesta

        public bool eliminarRespuesta(int noPregunta, int noRespuesta)
        {
            bool eliminada = false;
            AbrirConexion();
            try
            {
                using (ObjComan = new System.Data.SqlClient.SqlCommand("eliminarRespuesta", ObjConec))
                {
                    ObjComan.CommandType = System.Data.CommandType.StoredProcedure;
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noFolio", noFolio));
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noPregunta", noPregunta));
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noRespuesta", noRespuesta));
                    ObjComan.ExecuteNonQuery();
                    eliminada = true;
                }
            }
            catch { }
            if (ObjConec.State == System.Data.ConnectionState.Open)
                ObjConec.Close();
            return eliminada;
        }

        public bool eliminarPregunta(int noPregunta)
        {
            bool eliminada = false;
            AbrirConexion();
            try
            {
                using (ObjComan = new System.Data.SqlClient.SqlCommand("eliminarPregunta", ObjConec))
                {
                    ObjComan.CommandType = System.Data.CommandType.StoredProcedure;
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noFolio", noFolio));
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noPregunta", noPregunta));
                    ObjComan.ExecuteNonQuery();
                    eliminada = true;
                }
            }
            catch { }
            if (ObjConec.State == System.Data.ConnectionState.Open)
                ObjConec.Close();
            return eliminada;
        }

        public bool recorrerPreguntas(int noPreguntaSiguiente, int noPreguntaBorrada)
        {
            bool recorrida = false;
            AbrirConexion();
            try
            {
                using (ObjComan = new System.Data.SqlClient.SqlCommand("recorrerPreguntas", ObjConec))
                {
                    ObjComan.CommandType = System.Data.CommandType.StoredProcedure;
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noFolio", noFolio));
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noPreguntaSiguiente", noPreguntaSiguiente));
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noPreguntaBorrada", noPreguntaBorrada));
                    ObjComan.ExecuteNonQuery();
                    recorrida = true;
                }
            }
            catch { }
            if (ObjConec.State == System.Data.ConnectionState.Open)
                ObjConec.Close();
            return recorrida;
        }

        public bool eliminarEncuesta()
        {
            bool eliminada = false;
            AbrirConexion();
            try
            {
                using (ObjComan = new System.Data.SqlClient.SqlCommand("eliminarEncuesta", ObjConec))
                {
                    ObjComan.CommandType = System.Data.CommandType.StoredProcedure;
                    ObjComan.Parameters.Add(new System.Data.SqlClient.SqlParameter("@noFolio", noFolio));
                    ObjComan.ExecuteNonQuery();
                    eliminada = true;
                }
            }
            catch (Exception ex) { }
            if (ObjConec.State == System.Data.ConnectionState.Open)
                ObjConec.Close();
            return eliminada;
        }
        #endregion
    }
}