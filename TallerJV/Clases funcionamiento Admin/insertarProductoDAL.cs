using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TallerJV.Clases_funcionamiento_Admin
{
    public class insertarProductoDAL
    {
        //definimos dos variables privadas que usaremos para manejar la conexion con la base de datos
        private string conexbd;
        private SqlConnection conexion;

        //mediante este constructor nosotros recibimos la conexion de la base de datos
        public insertarProductoDAL(string cadenaConexion)
        {
            conexbd = cadenaConexion;   //guardamos el valor de la conexion
            conexion = new SqlConnection(conexbd);  //creamos un objeto usando la cadena de conexion
        }

        public int insertarProductos(insertarProducto producto)
        {
            try
            {
                conexion.Open();
                string queryInsertarProducto = "sp_insertarProducto"; //el query a utilizar es un sp
                SqlCommand comandoInsercionProducto = new SqlCommand(queryInsertarProducto, conexion); //almacenamos el query del producto
                //establecemos de que tipo sera el SqlCommand en este caso de tipo StoredProcedure
                comandoInsercionProducto.CommandType = CommandType.StoredProcedure;
                //colocamos el nombre del parametro y el tipo de dato que almacena
                //luego almacenamos en el parametro la informacion tomada de los contructores correspondientes
                comandoInsercionProducto.Parameters.Add("@idcate", SqlDbType.Int);
                comandoInsercionProducto.Parameters["@idcate"].Value = producto.IdCategoria;
                comandoInsercionProducto.Parameters.Add("@idprove", SqlDbType.Int);
                comandoInsercionProducto.Parameters["@idprove"].Value = producto.IdProveedor;
                comandoInsercionProducto.Parameters.Add("@nombreprod", SqlDbType.NVarChar);
                comandoInsercionProducto.Parameters["@nombreprod"].Value = producto.NombreProd;
                comandoInsercionProducto.Parameters.Add("@descrip", SqlDbType.NVarChar);
                comandoInsercionProducto.Parameters["@descrip"].Value = producto.Descripcion;
                comandoInsercionProducto.Parameters.Add("@precioprod", SqlDbType.Money);
                comandoInsercionProducto.Parameters["@precioprod"].Value = producto.PrecioProd;
                comandoInsercionProducto.Parameters.Add("@cantidad", SqlDbType.Int);
                comandoInsercionProducto.Parameters["@cantidad"].Value = producto.Cantidad;
                comandoInsercionProducto.Parameters.Add("@estadoP", SqlDbType.NVarChar);
                comandoInsercionProducto.Parameters["@estadoP"].Value = producto.EstadoP;
                int FilasAfectadas = comandoInsercionProducto.ExecuteNonQuery();
                return FilasAfectadas;
            }
            catch (Exception ex)
            {
                conexion.Close();
                MessageBox.Show(ex.Message);
                return -1;  //si ocurre un error cierra la conexion y retornar -1
            }

        }
    }
}
