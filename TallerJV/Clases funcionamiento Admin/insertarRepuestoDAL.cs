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
    public class insertarRepuestoDAL
    {
        //definimos dos variables privadas que usaremos para manejar la conexion con la base de datos
        private string conexbd;
        private SqlConnection conexion;

        //mediante este constructor nosotros recibimos la conexion de la base de datos
        public insertarRepuestoDAL(string cadenaConexion)
        {
            conexbd = cadenaConexion;   //guardamos el valor de la conexion
            conexion = new SqlConnection(conexbd);  //creamos un objeto usando la cadena de conexion
        }
        public int insertarRepuestos(insertarRepuesto repuesto)
        {
            try
            {
                conexion.Open();
                string queryInsertarRepuesto = "sp_insertarRepuesto"; //el query a utilizar es un sp
                SqlCommand comandoInsercionRepuesto = new SqlCommand(queryInsertarRepuesto, conexion); //almacenamos el query del cliente
                //establecemos de que tipo sera el SqlCommand en este caso de tipo StoredProcedure
                comandoInsercionRepuesto.CommandType = CommandType.StoredProcedure;
                //colocamos el nombre del parametro y el tipo de dato que almacena
                //luego almacenamos en el parametro la informacion tomada de los contructores correspondientes
                comandoInsercionRepuesto.Parameters.Add("@idcate", SqlDbType.Int);
                comandoInsercionRepuesto.Parameters["@idcate"].Value = repuesto.IdCategoria;
                comandoInsercionRepuesto.Parameters.Add("@idprove", SqlDbType.Int);
                comandoInsercionRepuesto.Parameters["@idprove"].Value = repuesto.IdProveedor;
                comandoInsercionRepuesto.Parameters.Add("@nombrerep", SqlDbType.NVarChar);
                comandoInsercionRepuesto.Parameters["@nombrerep"].Value = repuesto.NombreRep;
                comandoInsercionRepuesto.Parameters.Add("@descrip", SqlDbType.NVarChar);
                comandoInsercionRepuesto.Parameters["@descrip"].Value = repuesto.Descripcion;
                comandoInsercionRepuesto.Parameters.Add("@cantidad", SqlDbType.Int);
                comandoInsercionRepuesto.Parameters["@cantidad"].Value = repuesto.UnidDispo;
                comandoInsercionRepuesto.Parameters.Add("@preciounit", SqlDbType.Money);
                comandoInsercionRepuesto.Parameters["@preciounit"].Value = repuesto.PrecioRep;
                comandoInsercionRepuesto.Parameters.Add("@estadoR", SqlDbType.NVarChar);
                comandoInsercionRepuesto.Parameters["@estadoR"].Value = repuesto.EstadoR;
                int FilasAfectadas = comandoInsercionRepuesto.ExecuteNonQuery();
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
