using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TallerJV.Clases_cargacb
{
    public class CBServicioDAL
    {
        //definimos dos variables privadas que usaremos para manejar la conexion con la base de datos
        private string conexbd;
        private SqlConnection conexion;

        //mediante este constructor nosotros recibimos la conexion de la base de datos
        public CBServicioDAL(string cadenaConexion)
        {
            conexbd = cadenaConexion;   //guardamos el valor de la conexion
            conexion = new SqlConnection(conexbd);  //creamos un objeto usando la cadena de conexion
        }

        //creamos un metodo mediante el cual cargamos la informacion en los combobox
        public void cargarServicio(ComboBox cbServicio)
        {
            try
            {
                conexion.Open();
                string queryServicio = "select NombreServ from Servicios";  //creamos el query para mostrar el nombre de los servicios
                SqlCommand servicio = new SqlCommand(queryServicio, conexion);  //almacenamos el queryServicio en un comando
                SqlDataReader lectorServicio = servicio.ExecuteReader();    //ejecutamos el comando para leer los servicios
                while (lectorServicio.Read())
                {
                    cbServicio.Items.Add(lectorServicio.GetString(0));  //rellenamos los campos con cada uno de los servicios correspondientes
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
