using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TallerJV.Clases_cargacb
{
    public class CBCondpagoDAL
    {
        //creamos un metodo para cargar la informaciond el combobox
        public static void cargarCondPago(ComboBox cbCondPago)
        {
            //declaramos una variable la cual contiene una lista con la informacion requerida
            var condPago = new List<string>
            {
                "Credito","Transferencia","Contado"
            };

            //llenamos el combobox mediante un foreach
            foreach (var condpago in condPago)
            {
                cbCondPago.Items.Add(condpago);
            }
        }
    }
}
