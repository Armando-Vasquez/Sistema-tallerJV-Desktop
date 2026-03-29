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
using TallerJV.Clases_funcionamiento_Admin;

namespace TallerJV
{
    public partial class Administrador : Form
    {
        static string conexbd = "server = DESKTOP-6G2BJT1; database = TallerJV; integrated security = true";
        SqlConnection conexion = new SqlConnection(conexbd);

        public Administrador()
        {
            InitializeComponent();
            btnActualizarRep.Enabled = false;
            btnActualizarProd.Enabled = false;
        }

        private void Administrador_Load(object sender, EventArgs e)
        {
            cbTablas.DataSource = cargarBusqueda();
            cbTablas.SelectedIndex = -1;
            cargarDatos();
            dgvdeProductos();
            dgvdeRepuestos();
            tbID.ReadOnly = true;
            tbIdRep.ReadOnly = true;
        }

        public List<string> cargarBusqueda()
        {
            var listaTablas = new List<string>()
            {
                "Categoria","Servicios","Empleados","Proveedores","Vehiculo","Cliente","Repuestos","Productos","Factura"
            };
            return listaTablas;
        }

        //metodos para cargar datos a la tabla que se visualizara
        private void categoria()
        {
            AdmCategoriaDAL admCategoriaDAL = new AdmCategoriaDAL(conexbd);
            admCategoriaDAL.cargarBusquedaCate(dgvVistaAdm);
        }
        private void servicio()
        {
            AdmServicioDAL admServicioDAL = new AdmServicioDAL(conexbd);
            admServicioDAL.cargarBusquedaServicio(dgvVistaAdm);
        }
        private void empleado()
        {
            AdmEmpleadoDAL admEmpleadoDAL = new AdmEmpleadoDAL(conexbd);
            admEmpleadoDAL.cargarBusquedaEmpleado(dgvVistaAdm);
        }
        private void proveedor()
        {
            AdmProveedorDAL admProveedorDAL = new AdmProveedorDAL(conexbd);
            admProveedorDAL.cargarBusquedaProveedor(dgvVistaAdm);
        }
        private void vehiculo()
        {
            AdmVehiculoDAL admVehiculoDAL = new AdmVehiculoDAL(conexbd);
            admVehiculoDAL.cargarBusquedaVehiculo(dgvVistaAdm);
        }
        private void cliente()
        {
            AdmClienteDAL admClienteDAL = new AdmClienteDAL(conexbd);
            admClienteDAL.cargarBusquedaCliente(dgvVistaAdm);
        }
        private void repuesto()
        {
            AdmRepuestoDAL admRepuestoDAL = new AdmRepuestoDAL(conexbd);
            admRepuestoDAL.cargarBusquedaRepuesto(dgvVistaAdm);
        }
        private void producto()
        {
            AdmProductoDAL admProductoDAL = new AdmProductoDAL(conexbd);
            admProductoDAL.cargarBusquedaProducto(dgvVistaAdm);
        }
        private void factura()
        {
            AdmFacturaDAL admFacturaDAL = new AdmFacturaDAL(conexbd);
            admFacturaDAL.cargarBusquedaFactura(dgvVistaAdm);
        }

        //para recargar en los dgv a la hora de modificar de los productos y repuestos
        private void dgvdeProductos()
        {
            AdmProductoDAL admProductoDAL = new AdmProductoDAL(conexbd);
            admProductoDAL.cargarBusquedaProducto(dgvProductos);
        }
        private void dgvdeRepuestos()
        {
            AdmRepuestoDAL admRepuestoDal = new AdmRepuestoDAL(conexbd);
            admRepuestoDal.cargarBusquedaRepuesto(dgvRepuesto);
        }

        //buscamos la tabla que deseamos consultar
        private void btnBuscarCate_Click(object sender, EventArgs e)
        {
            if (cbTablas.SelectedIndex == 0)
            {
                categoria();
            }
            else if (cbTablas.SelectedIndex == 1)
            {
                servicio();
            }
            else if (cbTablas.SelectedIndex == 2)
            {
                empleado();
            }
            else if (cbTablas.SelectedIndex == 3)
            {
                proveedor();
            }
            else if (cbTablas.SelectedIndex == 4)
            {
                vehiculo();
            }
            else if (cbTablas.SelectedIndex == 5)
            {
                cliente();
            }
            else if (cbTablas.SelectedIndex == 6)
            {
                repuesto();
            }
            else if (cbTablas.SelectedIndex == 7)
            {
                producto();
            }
            else if (cbTablas.SelectedIndex == 8)
            {
                factura();
            }
        }

        private void cargarDatos()
        {
            CBCategoriaDAL cbCategoriaDAL = new CBCategoriaDAL(conexbd);
            cbCategoriaDAL.cargarCategoria(cbCategoriaProd);
            cbCategoriaDAL.cargarCategoria(cbCateRepuesto);

            CBProveedorDAL cbProveedorDAL = new CBProveedorDAL(conexbd);
            cbProveedorDAL.cargarProveedor(cbProveedorProd);
            cbProveedorDAL.cargarProveedor(cbProveRepuesto);

            CBEstadoDAL.cargarEstado(cbEstadoR);
            CBEstadoDAL.cargarEstado(cbEstadoP);
        }

        private void recargarBtn()
        {
            btnActualizarRep.Enabled = false;
            btnActualizarProd.Enabled = false;
            btnInsertarRep.Enabled = true;
            btnInsertarProd.Enabled = true;
        }

        //crud productos
        private void btnInsertarProd_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(tbPrecioProd.Text, out _))
            {
                MessageBox.Show("Por favor, ingrese un precio valido", "Advertencia", MessageBoxButtons.OK);
                return;
            }
            if (!int.TryParse(tbCantidadProd.Text, out _))
            {
                MessageBox.Show("Por favor, ingrese una cantidad valida", "Advertencia", MessageBoxButtons.OK);
                return;
            }
            if (cbCategoriaProd.SelectedIndex<0 || 
            cbProveedorProd.SelectedIndex<0 || 
            string.IsNullOrEmpty(tbNombreProd.Text) ||
            string.IsNullOrEmpty(tbDescripProd.Text) ||
            string.IsNullOrEmpty(tbPrecioProd.Text) ||
            string.IsNullOrEmpty(tbCantidadProd.Text) ||
            cbEstadoP.SelectedIndex < 0)
            {
                MessageBox.Show("Por favor, complete todos los campos antes de ingresar", "¡Advertencia!", MessageBoxButtons.OK);
                return;
            }
            insertarProducto insertarProducto = new insertarProducto(0, cbCategoriaProd.SelectedIndex+1, cbProveedorProd.SelectedIndex + 1, tbNombreProd.Text, tbDescripProd.Text, Convert.ToDecimal(tbPrecioProd.Text), Convert.ToInt32(tbCantidadProd.Text), cbEstadoP.Text);
            insertarProductoDAL prodDAL = new insertarProductoDAL("server = DESKTOP-6G2BJT1; database = TallerJV; integrated security = true");
            int filasAfectadasProd = prodDAL.insertarProductos(insertarProducto);
            MessageBox.Show("Producto ingresados con éxito", "Éxito",MessageBoxButtons.OK);
            dgvdeProductos();
            Limpiar.limpiarRegistro(this);
        }
        private void btnActualizarProd_Click(object sender, EventArgs e)
        {
            insertarProducto actualizarProd = new insertarProducto(Convert.ToInt32(tbID.Text), cbCategoriaProd.SelectedIndex + 1, cbProveedorProd.SelectedIndex + 1, tbNombreProd.Text, tbDescripProd.Text, Convert.ToDecimal(tbPrecioProd.Text), Convert.ToInt32(tbCantidadProd.Text), cbEstadoP.Text);
            actualizarProductoDAL actProdDAL = new actualizarProductoDAL("server = DESKTOP-6G2BJT1; database = TallerJV; integrated security = true");
            int filasAfectadasProd = actProdDAL.actualizarProductos(actualizarProd);
            MessageBox.Show("Producto actualizado con éxito", "Éxito", MessageBoxButtons.OK);
            dgvdeProductos();
            Limpiar.limpiarRegistro(this);
            recargarBtn();
        }

        //crud repuestos
        private void btnInsertarRep_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(tbPrecioRep.Text,out _))
            {
                MessageBox.Show("Por favor, ingrese un precio valido", "Advertencia", MessageBoxButtons.OK);
                return;
            }
            if (!int.TryParse(tbCantRepuesto.Text, out _))
            {
                MessageBox.Show("Por favor, ingrese una cantidad valida", "Advertencia", MessageBoxButtons.OK);
                return;
            }
            if (cbCateRepuesto.SelectedIndex < 0 ||
            cbProveRepuesto.SelectedIndex < 0 ||
            string.IsNullOrEmpty(tbNombreRep.Text) ||
            string.IsNullOrEmpty(tbDescRep.Text) ||
            string.IsNullOrEmpty(tbPrecioRep.Text) ||
            string.IsNullOrEmpty(tbCantRepuesto.Text) ||
            cbEstadoR.SelectedIndex < 0)
            {
                MessageBox.Show("Por favor, complete todos los campos antes de ingresar", "Advertencia", MessageBoxButtons.OK);
                return;
            }
            insertarRepuesto insertarRepuesto = new insertarRepuesto(0, cbCateRepuesto.SelectedIndex + 1, cbProveRepuesto.SelectedIndex + 1, tbNombreRep.Text, tbDescRep.Text, Convert.ToInt32(tbCantRepuesto.Text), Convert.ToDecimal(tbPrecioRep.Text), cbEstadoR.Text);
            insertarRepuestoDAL repDAL = new insertarRepuestoDAL("server = DESKTOP-6G2BJT1; database = TallerJV; integrated security = true");
            int filasAfectadasRep = repDAL.insertarRepuestos(insertarRepuesto);
            MessageBox.Show("Repuesto ingresados con éxito", "Éxito", MessageBoxButtons.OK);
            dgvdeRepuestos();
            Limpiar.limpiarRegistro(this);
        }
        private void btnActualizarRep_Click(object sender, EventArgs e)
        {
            insertarRepuesto actualizarRep = new insertarRepuesto(Convert.ToInt32(tbIdRep.Text), cbCateRepuesto.SelectedIndex + 1, cbProveRepuesto.SelectedIndex + 1, tbNombreRep.Text, tbDescRep.Text, Convert.ToInt32(tbCantRepuesto.Text), Convert.ToDecimal(tbPrecioRep.Text),cbEstadoR.Text);
            actualizarRepuestoDAL actRepDAL = new actualizarRepuestoDAL("server = DESKTOP-6G2BJT1; database = TallerJV; integrated security = true");
            int filasAfectadasRep = actRepDAL.actualizarRepuesto(actualizarRep);
            MessageBox.Show("Repuesto actualizado con éxito", "Éxito", MessageBoxButtons.OK);
            dgvdeRepuestos();
            Limpiar.limpiarRegistro(this);
            recargarBtn();
        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //verificamos que la selección esté en una fila válida
            if (e.RowIndex >= 0)
            {
                //accedemos a la fila seleccionada
                DataGridViewRow row = dgvProductos.Rows[e.RowIndex];

                //asignamos los valores de las celdas de la fila a los TextBox
                tbID.ReadOnly = true;
                tbID.Text = row.Cells["ID_Producto"].Value.ToString();
                tbNombreProd.Text = row.Cells["NombreProd"].Value.ToString();
                tbCantidadProd.Text = row.Cells["Cantidad"].Value.ToString();
                tbPrecioProd.Text = row.Cells["PrecioProd"].Value.ToString();
                tbDescripProd.Text = row.Cells["Descripcion"].Value.ToString();
                int categoria = Convert.ToInt32(row.Cells["ID_Categ"].Value.ToString());
                cbCategoriaProd.SelectedIndex = categoria - 1;
                int proveedor = Convert.ToInt32(row.Cells["ID_Proveedor"].Value.ToString());
                cbProveedorProd.SelectedIndex = proveedor - 1;
                string estado = row.Cells["EstadoP"].Value.ToString();
                cbEstadoP.SelectedItem = estado;
                btnActualizarProd.Enabled = true;
                btnInsertarProd.Enabled = false;
            }
        }

        private void dgvRepuesto_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                //accedemos a la fila seleccionada
                DataGridViewRow row = dgvRepuesto.Rows[e.RowIndex];

                //asignamos los valores de las celdas de la fila a los TextBox
                tbIdRep.ReadOnly = true;
                tbIdRep.Text = row.Cells["ID_Rep"].Value.ToString();
                tbNombreRep.Text = row.Cells["NombreRep"].Value.ToString();
                tbCantRepuesto.Text = row.Cells["UnidadDispo"].Value.ToString();
                tbPrecioRep.Text = row.Cells["PrecioUnitario"].Value.ToString();
                tbDescRep.Text = row.Cells["Descripcion"].Value.ToString();
                int categoria = Convert.ToInt32(row.Cells["ID_Categoria"].Value.ToString());
                cbCateRepuesto.SelectedIndex = categoria - 1;
                int proveedor = Convert.ToInt32(row.Cells["ID_Proveedor"].Value.ToString());
                cbProveRepuesto.SelectedIndex = proveedor - 1;
                string estado = row.Cells["EstadoR"].Value.ToString();
                cbEstadoR.SelectedItem = estado;
                btnActualizarRep.Enabled = true;
                btnInsertarRep.Enabled = false;
            }
        }
        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Owner.Show();
            this.Close();
        }
    }
}