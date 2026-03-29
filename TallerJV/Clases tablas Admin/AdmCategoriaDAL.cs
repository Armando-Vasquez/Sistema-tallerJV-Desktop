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
    public class AdmCategoriaDAL
    {
        //definimos dos variables privadas que usaremos para manejar la conexion con la base de datos
        private string conexbd;
        private SqlConnection conexion;

        //mediante este constructor nosotros recibimos la conexion de la base de datos
        public AdmCategoriaDAL(string cadenaConexion)
        {
            conexbd = cadenaConexion;   //guardamos el valor de la conexion
            conexion = new SqlConnection(conexbd);  //creamos un objeto usando la cadena de conexion
        }

        public void cargarBusquedaCate(DataGridView dgvGenCat) //Buscador de categorias
        {
            try
            {
                conexion.Open();
                string queryBuscarTodoCate = "select * from Categoria";
                SqlDataAdapter buscarTodoCat = new SqlDataAdapter(queryBuscarTodoCate, conexion);
                DataTable dtCategoria = new DataTable();
                buscarTodoCat.Fill(dtCategoria);
                dgvGenCat.DataSource = dtCategoria;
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
