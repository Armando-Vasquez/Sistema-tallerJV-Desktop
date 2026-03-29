using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TallerJV.Clases_cargacb
{
    public class CBCategoriaDAL
    {
        //definimos dos variables privadas que usaremos para manejar la conexion con la base de datos
        private string conexbd;
        private SqlConnection conexion;

        //mediante este constructor nosotros recibimos la conexion de la base de datos
        public CBCategoriaDAL(string cadenaConexion)
        {
            conexbd = cadenaConexion;   //guardamos el valor de la conexion
            conexion = new SqlConnection(conexbd);  //creamos un objeto usando la cadena de conexion
        }

        //creamos un metodo mediante el cual cargamos la informacion en los combobox
        public void cargarCategoria(ComboBox cbCategoria)
        {
            try
            {
                conexion.Open();
                string queryCategoria = "select NombreCat from Categoria"; //creamos el query para mostrar el nombre de las categorias
                SqlCommand categoria = new SqlCommand(queryCategoria, conexion);  //almacenamos el queryCategoria en un comando
                SqlDataReader lectorCategoria = categoria.ExecuteReader();    //ejecutamos el comando para leer las categorias
                while (lectorCategoria.Read())
                {
                    cbCategoria.Items.Add(lectorCategoria.GetString(0));  //rellenamos los campos con cada uno de las categorias correspondientes
                }
                conexion.Close();
            }
            catch (Exception ex)
            {
                conexion.Close();   //volvemos a cerrar la conexion para que no ocurra problema a la hora de llenar la base de datos
                MessageBox.Show(ex.Message);
            }

        }
    }
}
