using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TallerJV
{
    public static class Limpiar
    { 
        //creamos un metodo para limpiar los registros de los datos ingresados
        public static void limpiarRegistro(Control limpiar) 
        {
            //mediante un foreach a la clase le recorremos todos los controles dentro del contenedor
            foreach (Control control in limpiar.Controls)
            {
                //cada control se limpiara de distinta forma para que luego de ingresar datos, estos campos se limpien
                if (control is TextBox textBox)
                {
                    textBox.Clear();
                }
                else if (control is ComboBox comboBox) 
                {
                    comboBox.SelectedIndex = -1;
                }
                else if (control is TabControl tabControl)
                {
                    foreach(TabPage tabPage in tabControl.TabPages)
                    {
                        limpiarRegistro(tabPage);
                    }
                }
            }
        }

    }
}
