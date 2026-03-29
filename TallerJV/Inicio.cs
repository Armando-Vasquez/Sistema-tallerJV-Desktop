using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TallerJV
{
    public partial class Inicio : Form
    {
        public Inicio()
        {
            InitializeComponent();
        }

        private void btnInicioSesion_Click(object sender, EventArgs e)
        {
            if (tbUsuario.Text.Equals("mecanico01") && tbContrasena.Text.Equals("generic")) //LogIn de usuario común
            {
                ServicioTaller servicioTaller = new ServicioTaller();
                servicioTaller.Show();//conexión que lleva a los Servicios del taller al ingresar como usuario común
                this.Hide();
                servicioTaller.Owner = this;

            }
            else if (tbUsuario.Text.Equals("sa") && tbContrasena.Text.Equals("5up3r")) //LogIn de super administrador
            {
                Administrador administrador = new Administrador();
                administrador.Show();//conexión que lleva a la pestaña Administrador al ingresar como SA
                this.Hide();
                administrador.Owner = this;
            }
            else if (!string.IsNullOrEmpty(tbUsuario.Text) || !string.IsNullOrEmpty(tbContrasena.Text)) //Condición que exige que se ingrese un usuario válido
            {
                MessageBox.Show("Ingrese un usuario y contraseña válidos");
            }
            else if (string.IsNullOrEmpty(tbUsuario.Text) && string.IsNullOrEmpty(tbContrasena.Text)) //Condición que exige que se ingresen datos
            {
                MessageBox.Show("Rellene los campos requeridos");
            }
        }

        private void btnAyuda_Click(object sender, EventArgs e)
        {
            MessageBox.Show("¿Tiene problemas con el sistema? contacte con nuestros administradores: \nBases de Datos: Rodrigo Alejandro Rivera Díaz\n" +
                "Carnet: 25-4775-2023 " +
                "\nContacto:2547752023@mail.utec.edu.sv\n" +
                "\nFuncionamiento del programa: Daniel Armando Vásquez Chávez " +
                "\nCarnet: 25-4737-2023 " +
                "\nContacto:2547372023@mail.utec.edu.sv");
        }
    }
}
