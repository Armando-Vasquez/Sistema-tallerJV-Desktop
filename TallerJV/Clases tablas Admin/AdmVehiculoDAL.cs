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
    public class AdmVehiculoDAL
    {
        //definimos dos variables privadas que usaremos para manejar la conexion con la base de datos
        private string conexbd;
        private SqlConnection conexion;

        //mediante este constructor nosotros recibimos la conexion de la base de datos
        public AdmVehiculoDAL(string cadenaConexion)
        {
            conexbd = cadenaConexion;   //guardamos el valor de la conexion
            conexion = new SqlConnection(conexbd);  //creamos un objeto usando la cadena de conexion
        }

        public void cargarBusquedaVehiculo(DataGridView dgvGenVehi) //Buscador de servicio
        {
            try
            {
                conexion.Open();
                string queryBuscarTodoVehi = "select * from Vehiculo";
                SqlDataAdapter buscarTodoVehi = new SqlDataAdapter(queryBuscarTodoVehi, conexion);
                DataTable dtServ = new DataTable();
                buscarTodoVehi.Fill(dtServ);
                dgvGenVehi.DataSource = dtServ;
                conexion.Close();
            }
            catch (Exception ex)
            {
                conexion.Close();
                MessageBox.Show(ex.Message);
            }
        }
    }
}
