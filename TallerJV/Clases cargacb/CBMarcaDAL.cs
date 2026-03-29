using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TallerJV.Clases_cargacb
{
    public class CBMarcaDAL
    {
        //creamos un metodo para cargar la informaciond el combobox
        public static void cargarMarca(ComboBox cbMarca)
        {
            //declaramos una variable la cual contiene una lista con la informacion requerida
            var marcas = new List<string>
            {
                "Chevrolet", "Ford", "Hyundai", "Honda", "Isuzu", "Kia", "Mazda", "Mitsubishi", "Nissan", "Toyota"
            };

            //llenamos el combobox mediante un foreach
            foreach (var marca in marcas)
            {
                cbMarca.Items.Add(marca);
            }
        }
    }
}
