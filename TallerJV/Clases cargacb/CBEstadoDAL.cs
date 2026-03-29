using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TallerJV.Clases_cargacb
{
    public class CBEstadoDAL
    {
        public static void cargarEstado(ComboBox cbEstado)
        {
            //declaramos una variable la cual contiene una lista con la informacion requerida
            var estados = new List<string>
            {
                "Activo","Inactivo"
            };

            //llenamos el combobox mediante un foreach
            foreach (var estado in estados)
            {
                cbEstado.Items.Add(estado);
            }
        }
    }
}
