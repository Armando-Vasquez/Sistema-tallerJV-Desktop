using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TallerJV.Clases_funcionamiento_Admin
{
    public class actualizarProductoDAL
    {
        //definimos dos variables privadas que usaremos para manejar la conexion con la base de datos
        private string conexbd;
        private SqlConnection conexion;

        //mediante este constructor nosotros recibimos la conexion de la base de datos
        public actualizarProductoDAL(string cadenaConexion)
        {
            conexbd = cadenaConexion;   //guardamos el valor de la conexion
            conexion = new SqlConnection(conexbd);  //creamos un objeto usando la cadena de conexion
        }
        public int actualizarProductos(insertarProducto producto)
        {
            try
            {
                conexion.Open();
                string queryActualizarProducto = "sp_actualizarProducto"; //el query a utilizar es un sp
                SqlCommand comandoActualizarProducto = new SqlCommand(queryActualizarProducto, conexion); //almacenamos el query del producto
                //establecemos de que tipo sera el SqlCommand en este caso de tipo StoredProcedure
                comandoActualizarProducto.CommandType = CommandType.StoredProcedure;
                //colocamos el nombre del parametro y el tipo de dato que almacena
                //luego almacenamos en el parametro la informacion tomada de los contructores correspondientes
                comandoActualizarProducto.Parameters.Add("@idprod", SqlDbType.Int);
                comandoActualizarProducto.Parameters["@idprod"].Value = producto.IdProd;
                comandoActualizarProducto.Parameters.Add("@idcate", SqlDbType.Int);
                comandoActualizarProducto.Parameters["@idcate"].Value = producto.IdCategoria;
                comandoActualizarProducto.Parameters.Add("@idprove", SqlDbType.Int);
                comandoActualizarProducto.Parameters["@idprove"].Value = producto.IdProveedor;
                comandoActualizarProducto.Parameters.Add("@nombreprod", SqlDbType.NVarChar);
                comandoActualizarProducto.Parameters["@nombreprod"].Value = producto.NombreProd;
                comandoActualizarProducto.Parameters.Add("@descrip", SqlDbType.NVarChar);
                comandoActualizarProducto.Parameters["@descrip"].Value = producto.Descripcion;
                comandoActualizarProducto.Parameters.Add("@precioprod", SqlDbType.Money);
                comandoActualizarProducto.Parameters["@precioprod"].Value = producto.PrecioProd;
                comandoActualizarProducto.Parameters.Add("@cantidad", SqlDbType.Int);
                comandoActualizarProducto.Parameters["@cantidad"].Value = producto.Cantidad;
                comandoActualizarProducto.Parameters.Add("@estadoP", SqlDbType.NVarChar);
                comandoActualizarProducto.Parameters["@estadoP"].Value = producto.EstadoP;
                int FilasAfectadas = comandoActualizarProducto.ExecuteNonQuery();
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
