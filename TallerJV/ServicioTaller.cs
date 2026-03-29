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
using TallerJV.Clases_cargacb;

namespace TallerJV
{
    public partial class ServicioTaller : Form
    {
        public ServicioTaller()
        {
            InitializeComponent();
            cargarDatos();  //cargamos los datos de los combobox
            configurarFecha();  //configuramos la fecha en el maskedtextbox para que se le coloce la fecha y hora actual
            mtbFechaEntrada.ReadOnly = true;    //deshabilitamos para que no se pueda modificar la fecha y hora actual
            tbPrecioServicio.ReadOnly = true;   //deshabilitamos para que no se el precio del servicio
            tbPrecioUni.ReadOnly = true;    //deshabilitamos para que no se pueda modificar el precio unitario de repuesto
            tbPrecioTotal.ReadOnly = true;  //deshabilitamos para que no se pueda modificar el precio total de repuesto
            tbPrecioUniProd.ReadOnly = true;    //deshabilitamos para que no se pueda modificar el precio unitario de producto
            tbPrecioTotalProd.ReadOnly = true;  //deshabilitamos para que no se pueda modificar el precio total de producto
            cbProductos.SelectedIndex = -1;
            cbRepuestos.SelectedIndex = -1;
            tbNIT.MaxLength = 17;
        }

        //abrimos la conexion con la base de datos
        static string conexbd = "server = DESKTOP-6G2BJT1; database = TallerJV; integrated security = true";
        SqlConnection conexion = new SqlConnection(conexbd);

        //configurando la fecha de entrada
        private void configurarFecha()
        {
            mtbFechaEntrada.Mask = "00/00/0000 00:00";  //establece el formato de la máscara
            mtbFechaEntrada.Text = DateTime.Now.ToString("MM/dd/yyyy HH:mm");   //asignamos la hora y fecha actual
            mtbFechaEntrada.ValidatingType = typeof(DateTime);  //validamos que el dato esperado sea de tipo fecha
        }

        //cargamos los datos de los combobox
        private void cargarDatos()
        {
            /*se crea una instancia de clase para pasarle como parametro la conexion de la base de datos
            llamamos al metodo de su respectiva instancia y cargamos la informacion al combobox*/
            //cargar los servicios
            CBServicioDAL servicioDAL = new CBServicioDAL(conexbd);
            servicioDAL.cargarServicio(cbServicio);
            //cargar los repuestos
            CBRepuestoDAL repuestoDAL = new CBRepuestoDAL(conexbd);
            repuestoDAL.cargarRepuestos(cbRepuestos);
            //cargar los productos
            CBProductoDAL productoDAL = new CBProductoDAL(conexbd);
            productoDAL.cargarProducto(cbProductos);
            //cargar los vendedores
            CBVendedorDAL vendedorDAL = new CBVendedorDAL(conexbd);
            vendedorDAL.cargarVendedor(cbVendedor);

            /*llamamos el metodo de la clase que corresponde y le pasamos como parametro para almacenar 
            en el combobox correspondiente*/
            //cargar las condiciones de pago
            CBCondpagoDAL.cargarCondPago(cbCondPago);
            //carga las marcas
            CBMarcaDAL.cargarMarca(cbMarca);
        }

        //creamos un evento a los servicios para que se le coloque el precio automaticamente dependiendo del servicio seleccionado
        private void cbServicio_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbServicio.SelectedItem != null)   //verificamos que un elemento este seleccionado
            {
                string nombreServicio = cbServicio.SelectedItem.ToString(); //obtenemos el nombre del servicio
                try
                {
                    conexion.Open();
                    string queryPrecioServ = "select PrecioServ from Servicios where NombreServ = @NombreServ";//realizamos la consulta por medio del nombre del servicio
                    SqlCommand precioServ = new SqlCommand(queryPrecioServ, conexion);  //almacenamos el queryPrecioServ en un comando
                    precioServ.Parameters.AddWithValue("@NombreServ", nombreServicio);   //le asignamos un valor al parametro con el cual realiza la consulta
                    var precioUni = precioServ.ExecuteScalar(); //almacenamos el precio del servicio en una variable y ejecutamos el comando
                    if (precioUni != null)  //verificamos que el precio no este vacio
                    {
                        decimal precioUnitario = Convert.ToDecimal(precioUni); //almacenamos y convertimos el precio en una variable de tipo decimal
                        tbPrecioServicio.Text = precioUnitario.ToString("C2"); //mostrar el precio en el TextBox con el signo de dolar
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

        //creamos un evento a los repuestos para que se le coloque el precio automaticamente dependiendo del repuesto seleccionado
        private void cbRepuestos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbRepuestos.SelectedItem != null)   // Verificamos que un elemento esté seleccionado
            {
                // Intentamos obtener el ID del producto de manera segura
                int idRepuesto = 0;
                bool esValido = int.TryParse(cbRepuestos.SelectedValue.ToString(), out idRepuesto);
                try
                {
                    conexion.Open();

                    // Modificamos la consulta para que busque el precio con el ID_Producto
                    string queryPrecioRepuesto = "select PrecioUnitario from Repuestos where ID_Rep = @idRepuesto ";
                    SqlCommand precioRepuesto = new SqlCommand(queryPrecioRepuesto, conexion);
                    precioRepuesto.Parameters.AddWithValue("@idRepuesto", idRepuesto);   // Usamos el ID_Producto como parámetro

                    var precioUni = precioRepuesto.ExecuteScalar(); // Ejecutamos la consulta y obtenemos el precio

                    if (precioUni != null)  // Verificamos que el precio no esté vacío
                    {
                        decimal precioUnitario = Convert.ToDecimal(precioUni); // Convertimos el precio en tipo decimal
                        tbPrecioUni.Text = precioUnitario.ToString("C2"); // Mostramos el precio en el TextBox con el formato de moneda
                        calcularTotalProd(); // Calculamos el total del producto
                    }

                    conexion.Close(); // Cerramos la conexión
                }
                catch (Exception ex)
                {
                    conexion.Close();   // Volvemos a cerrar la conexión si ocurre un error
                    MessageBox.Show(ex.Message); // Mostramos el mensaje de error
                }
            }
        }

        //creamos un evento a los productos para que se le coloque el precio automaticamente dependiendo del producto seleccionado
        private void cbProductos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbProductos.SelectedItem != null)   // Verificamos que un elemento esté seleccionado
            {
                // Intentamos obtener el ID del producto de manera segura
                int idProducto = 0;
                bool esValido = int.TryParse(cbProductos.SelectedValue.ToString(), out idProducto);
                try
                {
                    conexion.Open();

                    // Modificamos la consulta para que busque el precio con el ID_Producto
                    string queryPrecioProducto = "SELECT PrecioProd FROM Productos WHERE ID_Producto = @ID_Producto";
                    SqlCommand precioProducto = new SqlCommand(queryPrecioProducto, conexion);
                    precioProducto.Parameters.AddWithValue("@ID_Producto", idProducto);   // Usamos el ID_Producto como parámetro

                    var precioUni = precioProducto.ExecuteScalar(); // Ejecutamos la consulta y obtenemos el precio

                    if (precioUni != null)  // Verificamos que el precio no esté vacío
                    {
                        decimal precioUnitario = Convert.ToDecimal(precioUni); // Convertimos el precio en tipo decimal
                        tbPrecioUniProd.Text = precioUnitario.ToString("C2"); // Mostramos el precio en el TextBox con el formato de moneda
                        calcularTotalProd(); // Calculamos el total del producto
                    }

                    conexion.Close(); // Cerramos la conexión
                }
                catch (Exception ex)
                {
                    conexion.Close();   // Volvemos a cerrar la conexión si ocurre un error
                    MessageBox.Show(ex.Message); // Mostramos el mensaje de error
                }
            }
        }

        /*creacion de metodos para calcular el total de los
         repuestos y productos*/
        private void calcularTotalRep()
        {
            if (!string.IsNullOrEmpty(tbCantidadRep.Text) && !string.IsNullOrEmpty(tbPrecioUni.Text)) //verifica que ambos textbox no esten vacios
            {
                try
                {
                    //definimos una variable
                    int cantidad = int.Parse(tbCantidadRep.Text);
                    //declaramos una variable con precio unitario y permite que los número en formato de moneda sean interpretados correctamente
                    decimal precioUni = decimal.Parse(tbPrecioUni.Text, System.Globalization.NumberStyles.Currency);
                    //declaramos una variable con precio total y multiplicamos la cantidad por el precio unitario
                    decimal precioTotal = cantidad * precioUni;
                    //el parametro C indica que el numero sera en formato de moneda y el 2 que tendra dos decimales 
                    tbPrecioTotal.Text = precioTotal.ToString("C2");
                }
                catch
                {
                    MessageBox.Show("Inserte una cantidad correcta", "¡Advertencia!", MessageBoxButtons.OK);
                }
            }
            else
            {
                tbPrecioTotal.Text = "$0.00";
            }
        }

        private void calcularTotalProd()
        {
            if (!string.IsNullOrEmpty(tbCantidadProducto.Text) && !string.IsNullOrEmpty(tbPrecioUniProd.Text))  //verifica que ambos textbox no esten vacios
            {
                try
                { 
                    //definimos una variable
                    int cantidad = int.Parse(tbCantidadProducto.Text);
                    //declaramos una variable con precio unitario y permite que los número en formato de moneda sean interpretados correctamente
                    decimal precioUni = decimal.Parse(tbPrecioUniProd.Text, System.Globalization.NumberStyles.Currency);
                    //declaramos una variable con precio total y multiplicamos la cantidad por el precio unitario
                    decimal precioTotal = cantidad * precioUni;
                    //el parametro C indica que el numero sera en formato de moneda y el 2 que tendra dos decimales 
                    tbPrecioTotalProd.Text = precioTotal.ToString("C2");
                }
                catch
                {
                    MessageBox.Show("Inserte una cantidad correcta", "¡Advertencia!", MessageBoxButtons.OK);
                }
            }
            else
            {
                tbPrecioTotalProd.Text = "$0.00";
            }
        }


        /*asignamos un evento TextChanged a cada textbox, para que el total se actualice
         automaticamente cada que el usuario modifique la cantidad*/
        private void tbCantidad_TextChanged(object sender, EventArgs e)
        {
            calcularTotalRep();
        }

        private void tbPrecioUni_TextChanged(object sender, EventArgs e)
        {
            calcularTotalRep();
        }

        private void tbCantidadProducto_TextChanged(object sender, EventArgs e)
        {
            calcularTotalProd();
        }

        private void tbPrecioUniProd_TextChanged(object sender, EventArgs e)
        {
            calcularTotalProd();
        }

        //boton para ingresar los datos a la base de datos
        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try 
            {
                if(cbServicio.SelectedIndex<0 ||
                string.IsNullOrEmpty(tbPrecioServicio.Text) ||
                string.IsNullOrEmpty(tbPlaca.Text) ||
                cbMarca.SelectedIndex<0 ||
                string.IsNullOrEmpty(tbModelo.Text) ||
                cbRepuestos.SelectedIndex<0 ||
                string.IsNullOrEmpty(tbCantidadRep.Text) ||
                cbProductos.SelectedIndex<0 ||
                string.IsNullOrEmpty(tbCantidadProducto.Text) ||
                string.IsNullOrEmpty(tbNombreApeC.Text) ||
                string.IsNullOrEmpty(tbDireccionC.Text) ||
                string.IsNullOrEmpty(tbTelefonoC.Text) ||
                cbVendedor.SelectedIndex<0 ||
                string.IsNullOrEmpty(tbNIT.Text) ||
                string.IsNullOrEmpty(tbGiro.Text) ||
                cbCondPago.SelectedIndex < 0
                )
                {
                    MessageBox.Show("Por favor, rellene todos los campos", "¡Advertencia!", MessageBoxButtons.OK);
                    return;
                }
                /*para ingresar datos en general, siempre declaramos una variable con la cual mandamos a llamar la clase que almacena 
                el constructor y la clase mediante la cual insertamos informacion a la base de datos, luego creamos una variable de tipo int
                mediante el cual la variable declarada en los DAL carga el metodo con el sp e inserta los datos mediante el constructor
                de la variable de la clase que contiene este*/

                Cliente cliente = new Cliente(0, tbNombreApeC.Text, tbDireccionC.Text, tbTelefonoC.Text, tbPlaca.Text);
                ClienteDAL clienteDAL = new ClienteDAL("server = DESKTOP-6G2BJT1; database = TallerJV; integrated security = true;");
                int idCliente = clienteDAL.insertarCliente(cliente);

                DateTime fechaEntrada = DateTime.ParseExact(mtbFechaEntrada.Text, "MM/dd/yyyy HH:mm", null);
                Vehiculo vehiculo = new Vehiculo(tbPlaca.Text, cbMarca.Text, tbModelo.Text, fechaEntrada, idCliente);
                VehiculoDAL vehiculoDAL = new VehiculoDAL("server = DESKTOP-6G2BJT1; database = TallerJV; integrated security = true;");
                int filasAfectadasVehiculo = vehiculoDAL.insertarVehiculo(vehiculo);

                int cantidadRep = int.Parse(tbCantidadRep.Text);
                int cantidadProd = int.Parse(tbCantidadProducto.Text);
                int idProducto = (int)cbProductos.SelectedValue;
                int idRepuesto = (int)cbRepuestos.SelectedValue;
                GenerarFactura factura = new GenerarFactura(cbVendedor.SelectedIndex + 1, idCliente, tbNIT.Text, idProducto,
                                                cbServicio.SelectedIndex + 1, idRepuesto, tbGiro.Text,
                                                fechaEntrada, cbCondPago.Text, cantidadRep, cantidadProd);
                FacturaDAL facturaDAL = new FacturaDAL("server = DESKTOP-6G2BJT1; database = TallerJV; integrated security = true;");
                int filasAfectadasFactura = facturaDAL.insertarFactura(factura);

                //si todo sale bien nos muestra el mesaje de datos ingresados con exito
                MessageBox.Show("Datos ingresados con éxito","Éxito",MessageBoxButtons.OK);
                //limpiamos los campos mediante una clase llamada Limpiar mandando a llamar el metodo que se encarga de esto
                Limpiar.limpiarRegistro(this);
                CBProductoDAL productoDAL = new CBProductoDAL(conexbd);
                productoDAL.cargarProducto(cbProductos);
                CBRepuestoDAL repuestoDAL = new CBRepuestoDAL(conexbd);
                repuestoDAL.cargarRepuestos(cbRepuestos);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //boton para regresar a la pantalla de servicios
        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Owner.Show();
            this.Close();
        }

        private void btnFactura_Click(object sender, EventArgs e)
        {
            GenerarFacturas generarFacturas = new GenerarFacturas();
            generarFacturas.Show();
        }
    }
}
