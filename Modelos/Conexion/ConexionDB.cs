using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelos.Conexion
{
    public class ConexionDB
    {
        private static string servidor = "Lenovo\\SQLEXPRESS";
        private static string baseDeDatos = "DBmetodoBuscar";

        public static SqlConnection Conectar()
        {
            string cadena = $"Data Source={servidor}; Initial Catalog = {baseDeDatos}; Integrated Security= true;";

            SqlConnection con = new SqlConnection(cadena);
            con.Open();
            return con;
        }

    }
}
