using Modelos.Conexion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelos.Entidades
{
    public class Producto
    {
        private int id;
        private int categoriaId;
        private string nombre;
        private int cantidad;

        public int Id { get => id; set => id = value; }
        public int CategoriaId { get => categoriaId; set => categoriaId = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public int Cantidad { get => cantidad; set => cantidad = value; }


        //Metodo para cargar lo productos 
        public static DataTable CargarProductos()
        {
            SqlConnection con = ConexionDB.Conectar();
            string comando = "Select *from vistaProductos;";
            SqlDataAdapter ad = new SqlDataAdapter(comando, con);
            DataTable dt = new DataTable();
            ad.Fill(dt);
            return dt;
        }

        //Metodo para insertar 
        public bool InsertarProductos()
        {
            SqlConnection con = ConexionDB.Conectar();
            string comando = "Insert into Productos(nombre, cantidad, categoriaId)" + "values (@nombre, @cantidad, @categoriaId);";
            SqlCommand cmd = new SqlCommand(comando, con);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@cantidad", cantidad);
            cmd.Parameters.AddWithValue("@categoriaId", categoriaId);
            
            if (cmd.ExecuteNonQuery() > 0)
            {
                return true;
            }
            else
            {
                return false; 
            }
        }

        //Metodo para buscar
        public static DataTable Buscar(string termino)
        {
            SqlConnection con = ConexionDB.Conectar();
            string comando = $"select Productos.id as [N° de Registro], Productos.nombre as Nombre, C.nombre as Categoria, Productos.cantidad as Cantidad from Productos " +
                $"INNER JOIN Categorias C on Productos.categoriaId = C.Id " +
                $"where Productos.nombre like '%{termino}%';";

            SqlDataAdapter ad = new SqlDataAdapter(comando, con);
            DataTable dt = new DataTable();
            ad.Fill(dt);
            return dt;
        }

        //Metodo para actualizar
        public bool ActualizarProductos()
        {
            SqlConnection con = ConexionDB.Conectar();
            string comando = "UPDATE Productos set nombre=@nombre, cantidad=@cantidad, categoriaId=@categoriaId where id =@id";
            SqlCommand cmd = new SqlCommand(comando, con);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@cantidad", cantidad);
            cmd.Parameters.AddWithValue("@categoriaId", categoriaId);
            cmd.Parameters.AddWithValue("@id", id);

            if (cmd.ExecuteNonQuery() > 0)
            {

                return true;
            }
            else
            {
                return false;
            }

        }

        //Metodo para eliminar 
        public bool EliminarProductos(int id)
        {
            SqlConnection con = ConexionDB.Conectar();
            string comando = "delete from Productos where id= @id";
            SqlCommand cmd = new SqlCommand(comando, con);
            cmd.Parameters.AddWithValue("@id", id);
            if (cmd.ExecuteNonQuery() > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
    }
}
