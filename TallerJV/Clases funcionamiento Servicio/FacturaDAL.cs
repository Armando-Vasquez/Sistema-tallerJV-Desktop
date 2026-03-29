using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TallerJV
{
    public class FacturaDAL
    {
        //definimos dos variables privadas que usaremos para manejar la conexion con la base de datos
        private string conexbd;
        private SqlConnection conexion;

        //mediante este constructor nosotros recibimos la conexion de la base de datos
        public FacturaDAL(string cadenaConexion)
        {
            conexbd = cadenaConexion;   //guardamos el valor de la conexion
            conexion = new SqlConnection(conexbd);  //creamos un objeto usando la cadena de conexion
        }

        //metodo de tipo int para devolver el numero de filas afectadas durante la ejecucion
        public int insertarFactura(GenerarFactura factura)
        {
            try
            {
                conexion.Open();
                string queryInsertarFactura = "sp_insertarFactura"; //el query a utilizar es un sp
                SqlCommand comandoFactura = new SqlCommand(queryInsertarFactura, conexion);  //almacenamos el query de la factura
                //establecemos de que tipo sera el SqlCommand en este caso de tipo StoredProcedure
                comandoFactura.CommandType = CommandType.StoredProcedure;
                //colocamos el nombre del parametro y el tipo de dato que almacena
                //luego almacenamos en el parametro la informacion tomada de los contructores correspondientes
                comandoFactura.Parameters.Add("@nroRegistro", SqlDbType.NVarChar);
                comandoFactura.Parameters["@nroRegistro"].Value = Guid.NewGuid().ToString().Substring(0, 6); //Guid genera un identificador unico universal, lo convertimos a string y obtenemos los primeros seis caracteres
                comandoFactura.Parameters.Add("@idEmp", SqlDbType.Int);
                comandoFactura.Parameters["@idEmp"].Value = factura.IdVendedor;
                comandoFactura.Parameters.Add("@idCliente", SqlDbType.Int);
                comandoFactura.Parameters["@idCliente"].Value = factura.IdCliente;
                comandoFactura.Parameters.Add("@nit", SqlDbType.NVarChar);
                comandoFactura.Parameters["@nit"].Value = factura.NIT;
                comandoFactura.Parameters.Add("@idProducto", SqlDbType.Int);
                comandoFactura.Parameters["@idProducto"].Value = factura.IdProducto;
                comandoFactura.Parameters.Add("@idServicio", SqlDbType.Int);
                comandoFactura.Parameters["@idServicio"].Value = factura.IdServicio;
                comandoFactura.Parameters.Add("@idRepuesto", SqlDbType.Int);
                comandoFactura.Parameters["@idRepuesto"].Value = factura.IdRepuesto;
                comandoFactura.Parameters.Add("@giro", SqlDbType.NVarChar);
                comandoFactura.Parameters["@giro"].Value = factura.Giro;
                comandoFactura.Parameters.Add("@fecha", SqlDbType.SmallDateTime);
                comandoFactura.Parameters["@fecha"].Value = factura.FechaEntrada;
                comandoFactura.Parameters.Add("@condPago", SqlDbType.NVarChar);
                comandoFactura.Parameters["@condPago"].Value = factura.CondicionPago;
                comandoFactura.Parameters.Add("@cantidadRepuesto", SqlDbType.Int);
                comandoFactura.Parameters["@cantidadRepuesto"].Value = factura.CantidadRepuesto;
                comandoFactura.Parameters.Add("@cantidadProducto", SqlDbType.Int);
                comandoFactura.Parameters["@cantidadProducto"].Value = factura.CantidadProducto;
                //ejecutamos el comando para almacenar en la tabla facturas
                int filasAfectadas = comandoFactura.ExecuteNonQuery();
                return filasAfectadas;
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
