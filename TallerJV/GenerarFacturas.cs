using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Printing;
using TallerJV.Clases_funciones_generales;

namespace TallerJV
{
    public partial class GenerarFacturas : Form
    {
        //creamos la conexion a la base de datos
        static string conexbd = "server = DESKTOP-6G2BJT1; database = TallerJV; integrated security = true"; 
        SqlConnection conexion = new SqlConnection(conexbd);

        public GenerarFacturas()
        {
            InitializeComponent();
            cargarFacturas();
            DeshabilitarTB.deshabilitarTextBox(this);
            btnGenerarFactura.Enabled = false;
        }

        //creamos un metodo para cargar las facturas
        private void cargarFacturas()
        {
            string queryFactura = "select * from VistaFacturaCompleta";
            SqlDataAdapter facturas = new SqlDataAdapter(queryFactura, conexion);
            DataTable listFacturas = new DataTable();
            facturas.Fill(listFacturas);
            dgvFacturaCompleta.DataSource = listFacturas;
        }

        //creamos un evento para poder rellenar los textbox con la informacion mostrada en el datagridview
        private void dgvFacturaCompleta_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvFacturaCompleta.Rows[e.RowIndex];

                tbNumeroRegistro.Text = fila.Cells["NumeroRegistro"].Value.ToString();
                tbNombreVendedor.Text = fila.Cells["NombreVendedor"].Value.ToString();
                tbNombreCliente.Text = fila.Cells["NombreCliente"].Value.ToString();
                tbPlaca.Text = fila.Cells["PlacaCarro"].Value.ToString();
                tbNIT.Text = fila.Cells["NIT"].Value.ToString();
                tbNombreServ.Text = fila.Cells["NombreServicio"].Value.ToString();
                tbPrecioServ.Text = Convert.ToDecimal(fila.Cells["PrecioServicio"].Value).ToString("C2");
                tbNombreProd.Text = fila.Cells["NombreProducto"].Value.ToString();
                tbPrecioProd.Text = Convert.ToDecimal(fila.Cells["PrecioProducto"].Value).ToString("C2");
                tbCantidadProd.Text = fila.Cells["CantidadProducto"].Value.ToString();
                tbNombreRep.Text = fila.Cells["NombreRepuesto"].Value.ToString();
                tbPrecioRep.Text = Convert.ToDecimal(fila.Cells["PrecioRepuesto"].Value).ToString("C2");
                tbCantidadRep.Text = fila.Cells["CantidadRepuesto"].Value.ToString();
                tbCondPago.Text = fila.Cells["TipoPago"].Value.ToString();
                tbTotal.Text = Convert.ToDecimal(fila.Cells["Total"].Value).ToString("C2");
                tbImpuesto.Text = Convert.ToDecimal(fila.Cells["Impuesto"].Value).ToString("C2");
                tbTotalPagar.Text = Convert.ToDecimal(fila.Cells["TotalNeto"].Value).ToString("C2");
                tbFecha.Text = fila.Cells["Fecha"].Value.ToString();
                DeshabilitarTB.deshabilitarTextBox(this);
                btnGenerarFactura.Enabled = true;
            }
        }

        //con el boton de generar factura utilizamos la clase printDocument para generar facturas mediante pdf
        private void btnGenerarFactura_Click(object sender, EventArgs e)
        {
            printDocument = new PrintDocument(); //cremos una nueva instancia de la clase
            //creamos un objeto PrinterSettings y configuramos el nombre de la impresora
            PrinterSettings ps = new PrinterSettings() 
            {
                PrinterName = "Microsoft Print to PDF"
            };
            printDocument.PrinterSettings = ps; //asignamos la configuracion de la impresora al PrintDocument
            printDocument.PrintPage += Imprimir; //le asociamos el evento PrintPage al metodo imprimir (se ejecuta cada vez que se imprime)
            printDocument.Print(); //inicia el proceso de impresion
        }

        //creamos un metodo mediante el cual generamos la factura
        private void Imprimir(object sender, PrintPageEventArgs e)
        {
            Font font = new Font("Arial", 12); //utilizamos una instancia de la clase Font para definir la config de la letra
            int ancho = 500; //definimos un ancho maximo
            int y = 20; //colocamos un valor en el eje y

            //mediante la clase Graphics dibujamos en la pagina y el DrawString dibuja la cadena en el rectangulo especificado
            e.Graphics.DrawString("----- TallerJV -----", font, Brushes.Black, new RectangleF(0,y+20,ancho,20));
            e.Graphics.DrawString("Factura# " + tbNumeroRegistro.Text, font, Brushes.Black, new RectangleF(0, y + 40, ancho, 20));
            e.Graphics.DrawString("Fecha: " + tbFecha.Text, font, Brushes.Black, new RectangleF(0, y + 60, ancho, 20));
            e.Graphics.DrawString("Vendedor: " + tbNombreVendedor.Text, font, Brushes.Black, new RectangleF(0, y + 80, ancho, 20));
            e.Graphics.DrawString("Cliente: " + tbNombreCliente.Text, font, Brushes.Black, new RectangleF(0, y + 100, ancho, 20));
            e.Graphics.DrawString("NIT: " + tbNIT.Text, font, Brushes.Black, new RectangleF(0, y + 120, ancho, 20));
            e.Graphics.DrawString("Placa: " + tbPlaca.Text, font, Brushes.Black, new RectangleF(0, y + 140, ancho, 20));
            e.Graphics.DrawString("Condición de pago: " + tbCondPago.Text, font, Brushes.Black, new RectangleF(0, y + 160, ancho, 20));

            e.Graphics.DrawString("----- Servicio realizados -----", font, Brushes.Black, new RectangleF(0, y + 200, ancho, 20));
            e.Graphics.DrawString("|Nombre|", font, Brushes.Black, new RectangleF(0, y + 220, ancho, 20));
            e.Graphics.DrawString("|Precio|", font, Brushes.Black, new RectangleF(260, y + 220, ancho, 20));
            e.Graphics.DrawString(tbNombreServ.Text, font, Brushes.Black, new RectangleF(0, y + 240, ancho, 20));
            e.Graphics.DrawString(tbPrecioServ.Text, font, Brushes.Black, new RectangleF(260, y + 240, ancho, 20));

            e.Graphics.DrawString("----- Repuestos -----", font, Brushes.Black, new RectangleF(0, y + 280, ancho, 20));
            e.Graphics.DrawString("|Nombre|", font, Brushes.Black, new RectangleF(80, y + 300, ancho, 20));
            e.Graphics.DrawString("|Cantidad|", font, Brushes.Black, new RectangleF(0, y + 300, ancho, 20));
            e.Graphics.DrawString("|Precio|", font, Brushes.Black, new RectangleF(260, y + 300, ancho, 20));
            e.Graphics.DrawString(tbNombreRep.Text, font, Brushes.Black, new RectangleF(80, y + 320, ancho, 20));
            e.Graphics.DrawString(tbCantidadRep.Text, font, Brushes.Black, new RectangleF(0, y + 320, ancho, 20));
            e.Graphics.DrawString(tbPrecioRep.Text, font, Brushes.Black, new RectangleF(260, y + 320, ancho, 20));

            e.Graphics.DrawString("----- Productos -----", font, Brushes.Black, new RectangleF(0, y + 360, ancho, 20));
            e.Graphics.DrawString("|Nombre|", font, Brushes.Black, new RectangleF(80, y + 380, ancho, 20));
            e.Graphics.DrawString("|Cantidad|", font, Brushes.Black, new RectangleF(0, y + 380, ancho, 20));
            e.Graphics.DrawString("|Precio|", font, Brushes.Black, new RectangleF(260, y + 380, ancho, 20));
            e.Graphics.DrawString(tbNombreProd.Text, font, Brushes.Black, new RectangleF(80, y + 400, ancho, 20));
            e.Graphics.DrawString(tbCantidadProd.Text, font, Brushes.Black, new RectangleF(0, y + 400, ancho, 20));
            e.Graphics.DrawString(tbPrecioProd.Text, font, Brushes.Black, new RectangleF(260, y + 400, ancho, 20));

            e.Graphics.DrawString("-----------------", font, Brushes.Black, new RectangleF(0, y + 440, ancho, 20));
            e.Graphics.DrawString("SubTotal: ", font, Brushes.Black, new RectangleF(0, y + 460, ancho, 20));
            e.Graphics.DrawString(tbTotal.Text, font, Brushes.Black, new RectangleF(260, y + 460, ancho, 20));
            e.Graphics.DrawString("IVA 13%: ", font, Brushes.Black, new RectangleF(0, y + 480, ancho, 20));
            e.Graphics.DrawString(tbImpuesto.Text, font, Brushes.Black, new RectangleF(260, y + 480, ancho, 20));
            e.Graphics.DrawString("Total: ", font, Brushes.Black, new RectangleF(0, y + 500, ancho, 20));
            e.Graphics.DrawString(tbTotalPagar.Text, font, Brushes.Black, new RectangleF(260, y + 500, ancho, 20));

            e.Graphics.DrawString("----- TallerJV agradece su visita -----", font, Brushes.Black, new RectangleF(0, y + 520, ancho, 20));

            //limpiamos los registros para poder ingresar otra factura si se desea imprimir
            Limpiar.limpiarRegistro(this);
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
