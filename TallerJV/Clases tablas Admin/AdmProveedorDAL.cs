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
    public class AdmProveedorDAL
    {
        //definimos dos variables privadas que usaremos para manejar la conexion con la base de datos
        private string conexbd;
        private SqlConnection conexion;

        //mediante este constructor nosotros recibimos la conexion de la base de datos
        public AdmProveedorDAL(string cadenaConexion)
        {
            conexbd = cadenaConexion;   //guardamos el valor de la conexion
            conexion = new SqlConnection(conexbd);  //creamos un objeto usando la cadena de conexion
        }

        public void cargarBusquedaProveedor(DataGridView dgvGenProve) //Buscador de proveedor
        {
            try
            {
                conexion.Open();
                string queryBuscarTodoProve = "select * from Proveedores";
                SqlDataAdapter buscarTodoProv = new SqlDataAdapter(queryBuscarTodoProve, conexion);
                DataTable dtProve = new DataTable();
                buscarTodoProv.Fill(dtProve);
                dgvGenProve.DataSource = dtProve;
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
