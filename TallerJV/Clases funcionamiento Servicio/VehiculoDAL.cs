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
    public class VehiculoDAL
    {
        //definimos dos variables privadas que usaremos para manejar la conexion con la base de datos
        private string conexbd;
        private SqlConnection conexion;

        //mediante este constructor nosotros recibimos la conexion de la base de datos
        public VehiculoDAL(string cadenaConexion)
        {
            conexbd = cadenaConexion;   //guardamos el valor de la conexion
            conexion = new SqlConnection(conexbd);  //creamos un objeto usando la cadena de conexion
        }

        //metodo de tipo int para devolver el numero de filas afectadas durante la ejecucion
        public int insertarVehiculo(Vehiculo vehiculo)
        {
            try
            {
                conexion.Open();
                string queryInsertarVehiculo = "sp_insertarVehiculo"; //el query a utilizar es un sp
                SqlCommand comandoVehiculo = new SqlCommand(queryInsertarVehiculo, conexion);  //almacenamos el query del vehiculo
                //establecemos de que tipo sera el SqlCommand en este caso de tipo StoredProcedure
                comandoVehiculo.CommandType = CommandType.StoredProcedure;
                //colocamos el nombre del parametro y el tipo de dato que almacena
                //luego almacenamos en el parametro la informacion tomada de los contructores correspondientes
                comandoVehiculo.Parameters.Add("@placa", SqlDbType.NVarChar);
                comandoVehiculo.Parameters["@placa"].Value = vehiculo.PlacaVehiculo;
                comandoVehiculo.Parameters.Add("@modelo", SqlDbType.NVarChar);
                comandoVehiculo.Parameters["@modelo"].Value = vehiculo.ModeloVehiculo;
                comandoVehiculo.Parameters.Add("@marca", SqlDbType.NVarChar);
                comandoVehiculo.Parameters["@marca"].Value = vehiculo.MarcaVehiculo;
                comandoVehiculo.Parameters.Add("@fechaEntrada", SqlDbType.SmallDateTime);
                comandoVehiculo.Parameters["@fechaEntrada"].Value = vehiculo.FechaEntrada;
                comandoVehiculo.Parameters.Add("@idCliente", SqlDbType.Int);
                comandoVehiculo.Parameters["@idCliente"].Value = vehiculo.IdCliente;
                //ejecutamos el comando para almacenar en la tabla vehiculos
                int filasAfectadas = comandoVehiculo.ExecuteNonQuery();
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
