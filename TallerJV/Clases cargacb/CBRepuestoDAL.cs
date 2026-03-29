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
    public class CBRepuestoDAL
    {
        //definimos dos variables privadas que usaremos para manejar la conexion con la base de datos
        private string conexbd;
        private SqlConnection conexion;

        //mediante este constructor nosotros recibimos la conexion de la base de datos
        public CBRepuestoDAL(string cadenaConexion)
        {
            conexbd = cadenaConexion;   //guardamos el valor de la conexion
            conexion = new SqlConnection(conexbd);  //creamos un objeto usando la cadena de conexion
        }

        //creamos un metodo mediante el cual cargamos la informacion en los combobox
        public void cargarRepuestos(ComboBox cbRepuesto)
        {
            try
            {
                conexion.Open();
                string queryRepuesto = "select ID_Rep,NombreRep from Repuestos where EstadoR = 'Activo'";   //creamos el query para mostrar el nombre de los repuestos
                SqlCommand repuestos = new SqlCommand(queryRepuesto, conexion); //almacenamos el queryRepuesto en un comando
                SqlDataAdapter adaptarRep = new SqlDataAdapter(repuestos);
                DataTable dtRep = new DataTable();
                adaptarRep.Fill(dtRep);
                cbRepuesto.DataSource = dtRep;
                cbRepuesto.DisplayMember = "NombreRep";
                cbRepuesto.ValueMember = "ID_Rep";
            }
            catch (Exception ex)
            {
                conexion.Close();   //volvemos a cerrar la conexion para que no ocurra problema a la hora de llenar la base de datos
                MessageBox.Show(ex.Message);
            }
        }
    }
}
