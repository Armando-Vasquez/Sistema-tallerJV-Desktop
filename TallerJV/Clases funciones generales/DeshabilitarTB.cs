using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TallerJV.Clases_funciones_generales
{
    public class DeshabilitarTB
    {
        //creamos un metodo para poder deshabilitar los textbox de la factura
        public static void deshabilitarTextBox(Control deshabilitar)
        {
            //mediante un foreach a la clase le recorremos todos los controles dentro del contenedor
            foreach (Control control in deshabilitar.Controls)
            {
                //si el control es un textbox le colocamos una propiedad para que solo puedan leer
                if (control is TextBox textBox)
                {
                    textBox.ReadOnly = true;
                }
            }
        }
    }
}
