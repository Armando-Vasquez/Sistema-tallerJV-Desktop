using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TallerJV.Clases_cargacb
{
    public class CBVendedorDAL
    {
        //definimos dos variables privadas que usaremos para manejar la conexion con la base de datos
        private string conexbd;
        private SqlConnection conexion;

        //mediante este constructor nosotros recibimos la conexion de la base de datos
        public CBVendedorDAL(string cadenaConexion)
        {
            conexbd = cadenaConexion;   //guardamos el valor de la conexion
            conexion = new SqlConnection(conexbd);  //creamos un objeto usando la cadena de conexion
        }

        //creamos un metodo mediante el cual cargamos la informacion en los combobox
        public void cargarVendedor(ComboBox cbVendedor)
        {
            try
            {
                conexion.Open();
                string queryVendedor = "select NombreE from Empleados"; //creamos el query para mostrar el nombre de los empleados
                SqlCommand vendedor = new SqlCommand(queryVendedor, conexion);  //almacenamos el queryVendedor en un comando
                SqlDataReader lectorVendedor = vendedor.ExecuteReader();    //ejecutamos el comando para leer los vendedores
                while (lectorVendedor.Read())
                {
                    cbVendedor.Items.Add(lectorVendedor.GetString(0));  //rellenamos los campos con cada uno de los vendedores correspondientes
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
