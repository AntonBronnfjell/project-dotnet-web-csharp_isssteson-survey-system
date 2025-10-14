using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;

namespace ISSSTESON_V2.Models
{
    public class ClsConexion
    {
        protected SqlConnection ObjConec;
        protected SqlCommand ObjComan;
        protected SqlDataReader ObjReader;
        protected SqlDataAdapter ObjAdapter;
        protected void AbrirConexion()
        {
            string path = @"server=KJÆRESTE\SQLEXPRESS; database=BD_Encuestas; Integrated Security = True";
            ObjConec = new SqlConnection(path);
            ObjConec.Open();
            ObjComan = ObjConec.CreateCommand();
        }
    }
}