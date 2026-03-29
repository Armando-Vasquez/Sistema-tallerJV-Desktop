using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TallerJV.Clases_cargacb
{
    public class CBProductoDAL
    {
        //definimos dos variables privadas que usaremos para manejar la conexion con la base de datos
        private string conexbd;
        private SqlConnection conexion;

        //mediante este constructor nosotros recibimos la conexion de la base de datos
        public CBProductoDAL(string cadenaConexion)
        {
            conexbd = cadenaConexion;   //guardamos el valor de la conexion
            conexion = new SqlConnection(conexbd);  //creamos un objeto usando la cadena de conexion
        }

        //creamos un metodo mediante el cual cargamos la informacion en los combobox
        public void cargarProducto(ComboBox cbProducto)
        {
            try 
            {
                conexion.Open();
                string queryProducto = "select ID_Producto,NombreProd from Productos where EstadoP = 'Activo'"; //creamos el query para mostrar el nombre de los productos
                SqlCommand producto = new SqlCommand(queryProducto, conexion);  //almacenamos el queryProducto en un comando
                SqlDataAdapter adaptarProd = new SqlDataAdapter(producto);
                DataTable dtProd = new DataTable();
                adaptarProd.Fill(dtProd);

                cbProducto.DataSource = dtProd;
                cbProducto.DisplayMember = "NombreProd";
                cbProducto.ValueMember = "ID_Producto";
            }
            catch (Exception ex)
            {
                conexion.Close();   //volvemos a cerrar la conexion para que no ocurra problema a la hora de llenar la base de datos
                MessageBox.Show(ex.Message);
            }
            
        }

    }
}
