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
    public class actualizarRepuestoDAL
    {
        //definimos dos variables privadas que usaremos para manejar la conexion con la base de datos
        private string conexbd;
        private SqlConnection conexion;

        //mediante este constructor nosotros recibimos la conexion de la base de datos
        public actualizarRepuestoDAL(string cadenaConexion)
        {
            conexbd = cadenaConexion;   //guardamos el valor de la conexion
            conexion = new SqlConnection(conexbd);  //creamos un objeto usando la cadena de conexion
        }
        public int actualizarRepuesto(insertarRepuesto repuesto)
        {
            try
            {
                conexion.Open();
                string queryActualizarRepuesto = "sp_actualizarRepuesto"; //el query a utilizar es un sp
                SqlCommand comandoActualizarRepuesto = new SqlCommand(queryActualizarRepuesto, conexion); //almacenamos el query del repuesto
                //establecemos de que tipo sera el SqlCommand en este caso de tipo StoredProcedure
                comandoActualizarRepuesto.CommandType = CommandType.StoredProcedure;
                //colocamos el nombre del parametro y el tipo de dato que almacena
                //luego almacenamos en el parametro la informacion tomada de los contructores correspondientes
                comandoActualizarRepuesto.Parameters.Add("@idrep", SqlDbType.Int);
                comandoActualizarRepuesto.Parameters["@idrep"].Value = repuesto.IdRepuesto;
                comandoActualizarRepuesto.Parameters.Add("@idcate", SqlDbType.Int);
                comandoActualizarRepuesto.Parameters["@idcate"].Value = repuesto.IdCategoria;
                comandoActualizarRepuesto.Parameters.Add("@idprove", SqlDbType.Int);
                comandoActualizarRepuesto.Parameters["@idprove"].Value = repuesto.IdProveedor;
                comandoActualizarRepuesto.Parameters.Add("@nombrerep", SqlDbType.NVarChar);
                comandoActualizarRepuesto.Parameters["@nombrerep"].Value = repuesto.NombreRep;
                comandoActualizarRepuesto.Parameters.Add("@descrip", SqlDbType.NVarChar);
                comandoActualizarRepuesto.Parameters["@descrip"].Value = repuesto.Descripcion;
                comandoActualizarRepuesto.Parameters.Add("@cantidad", SqlDbType.Int);
                comandoActualizarRepuesto.Parameters["@cantidad"].Value = repuesto.UnidDispo;
                comandoActualizarRepuesto.Parameters.Add("@preciounit", SqlDbType.Money);
                comandoActualizarRepuesto.Parameters["@preciounit"].Value = repuesto.PrecioRep;
                comandoActualizarRepuesto.Parameters.Add("@estadoR", SqlDbType.NVarChar);
                comandoActualizarRepuesto.Parameters["@estadoR"].Value = repuesto.EstadoR;
                int FilasAfectadas = comandoActualizarRepuesto.ExecuteNonQuery();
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
