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
    public class ClienteDAL
    {
        //definimos dos variables privadas que usaremos para manejar la conexion con la base de datos
        private string conexbd;
        private SqlConnection conexion;

        //mediante este constructor nosotros recibimos la conexion de la base de datos
        public ClienteDAL(string cadenaConexion)
        {
            conexbd = cadenaConexion;   //guardamos el valor de la conexion
            conexion = new SqlConnection(conexbd);  //creamos un objeto usando la cadena de conexion
        }

        //metodo de tipo int para devolver el numero de filas afectadas durante la ejecucion
        public int insertarCliente(Cliente cliente)
        {
            try
            {
                conexion.Open();
                string queryInsertarCliente = "sp_insertarClientes"; //el query a utilizar es un sp
                SqlCommand comandoCliente = new SqlCommand(queryInsertarCliente, conexion); //almacenamos el query del cliente
                //establecemos de que tipo sera el SqlCommand en este caso de tipo StoredProcedure
                comandoCliente.CommandType = CommandType.StoredProcedure;
                //colocamos el nombre del parametro y el tipo de dato que almacena
                //luego almacenamos en el parametro la informacion tomada de los contructores correspondientes
                comandoCliente.Parameters.Add("@nombreapec", SqlDbType.NVarChar);
                comandoCliente.Parameters["@nombreapec"].Value = cliente.NombreCliente;
                comandoCliente.Parameters.Add("@direccionc", SqlDbType.NVarChar);
                comandoCliente.Parameters["@direccionc"].Value = cliente.DireccionCliente;
                comandoCliente.Parameters.Add("@telefono", SqlDbType.NVarChar);
                comandoCliente.Parameters["@telefono"].Value = cliente.TelefonoCliente;
                comandoCliente.Parameters.Add("@placa", SqlDbType.NVarChar);
                comandoCliente.Parameters["@placa"].Value = cliente.PlacaVehiculo;
                //ejecutamos el comando para almacenar en la tabla clientes y recuperar su id mediante la base de datos por la propiedad Escope_identity()
                int idCliente = Convert.ToInt32(comandoCliente.ExecuteScalar());
                return idCliente;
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
