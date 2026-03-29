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
    public class AdmClienteDAL
    {
        //definimos dos variables privadas que usaremos para manejar la conexion con la base de datos
        private string conexbd;
        private SqlConnection conexion;

        //mediante este constructor nosotros recibimos la conexion de la base de datos
        public AdmClienteDAL(string cadenaConexion)
        {
            conexbd = cadenaConexion;   //guardamos el valor de la conexion
            conexion = new SqlConnection(conexbd);  //creamos un objeto usando la cadena de conexion
        }

        public void cargarBusquedaCliente(DataGridView dgvGenClie) //Buscador de Cliente
        {
            try
            {
                conexion.Open();
                string queryBuscarTodoClien = "select * from Cliente";
                SqlDataAdapter buscarTodoClien = new SqlDataAdapter(queryBuscarTodoClien, conexion);
                DataTable dtCliente = new DataTable();
                buscarTodoClien.Fill(dtCliente);
                dgvGenClie.DataSource = dtCliente;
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
