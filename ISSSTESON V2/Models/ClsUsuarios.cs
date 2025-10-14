using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ISSSTESON_V2.Models
{
    public class ClsUsuarios : ClsConexion
    {
        public struct Usuario
        {
            public int id, rol, depto;
            public string nombre, contraseña;
        }

        public Usuario usuario;

        public int ID
        {
            get { return usuario.id; }
            set { usuario.id = value; }
        }
        public int Rol
        {
            get { return usuario.rol; }
            set { usuario.rol = value; }
        }
        public int Depto
        {
            get { return usuario.depto; }
            set { usuario.depto = value; }
        }
        public string Nombre
        {
            get { return usuario.nombre; }
            set { usuario.nombre = value; }
        }
        public string Contraseña
        {
            get { return usuario.contraseña; }
            set { usuario.contraseña = value; }
        }

        public bool buscarUsuario(string Usuario)
        {
            bool encontrado = false;
            AbrirConexion();
            try
            {
                ObjComan.CommandText = string.Format("Select ID_Usuario, ID_rol, ID_depto, Contraseña From VW_Usuarios Where Nombre = '{0}'", Usuario);
                ObjReader = ObjComan.ExecuteReader();
                if (ObjReader.Read())
                {
                    Nombre = Usuario;
                    ID = Convert.ToInt32(ObjReader["ID_Usuario"].ToString());
                    Rol = Convert.ToInt16(ObjReader["ID_rol"].ToString());
                    Depto = Convert.ToInt16(ObjReader["ID_depto"].ToString());
                    Contraseña = ObjReader["Contraseña"].ToString();
                    encontrado = true;
                }
            }
            catch (Exception ex) { }
            if (ObjConec.State == System.Data.ConnectionState.Open)
                ObjConec.Close();
            return encontrado;
        }

        public string traerPermisos()
        {
            string permisos = "";
            AbrirConexion();
            try
            {
                ObjComan.CommandText = string.Format("Select dbo.permisosUsuario ({0})", ID);
                ObjReader = ObjComan.ExecuteReader();
                if (ObjReader.Read())
                    permisos = ObjReader[0].ToString();
            }
            catch { }
            if (ObjConec.State == System.Data.ConnectionState.Open)
                ObjConec.Close();
            return permisos;
        }
    }
}