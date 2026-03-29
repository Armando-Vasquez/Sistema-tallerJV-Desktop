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
    public class AdmServicioDAL
    {
        //definimos dos variables privadas que usaremos para manejar la conexion con la base de datos
        private string conexbd;
        private SqlConnection conexion;

        //mediante este constructor nosotros recibimos la conexion de la base de datos
        public AdmServicioDAL(string cadenaConexion)
        {
            conexbd = cadenaConexion;   //guardamos el valor de la conexion
            conexion = new SqlConnection(conexbd);  //creamos un objeto usando la cadena de conexion
        }

        public void cargarBusquedaServicio(DataGridView dgvGenServ) //Buscador de servicio
        {
            try
            {
                conexion.Open();
                string queryBuscarTodoServ = "select * from Servicios";
                SqlDataAdapter buscarTodoServ = new SqlDataAdapter(queryBuscarTodoServ, conexion);
                DataTable dtServ = new DataTable();
                buscarTodoServ.Fill(dtServ);
                dgvGenServ.DataSource = dtServ;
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
