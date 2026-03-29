namespace TallerJV
{
    partial class ServicioTaller
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnRegresar = new System.Windows.Forms.Button();
            this.lblVehiculo = new System.Windows.Forms.Label();
            this.lblServicio = new System.Windows.Forms.Label();
            this.cbServicio = new System.Windows.Forms.ComboBox();
            this.lblPlaca = new System.Windows.Forms.Label();
            this.tbPlaca = new System.Windows.Forms.TextBox();
            this.tbModelo = new System.Windows.Forms.TextBox();
            this.lblModelo = new System.Windows.Forms.Label();
            this.cbMarca = new System.Windows.Forms.ComboBox();
            this.lblMarca = new System.Windows.Forms.Label();
            this.lblFechaEntrada = new System.Windows.Forms.Label();
            this.mtbFechaEntrada = new System.Windows.Forms.MaskedTextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.tbNombreApeC = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.tbTelefonoC = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.tbDireccionC = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.cbVendedor = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.btnIngresar = new System.Windows.Forms.Button();
            this.btnFactura = new System.Windows.Forms.Button();
            this.tbGiro = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.tbNIT = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.cbCondPago = new System.Windows.Forms.ComboBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.cbRepuestos = new System.Windows.Forms.ComboBox();
            this.lblRepuestos = new System.Windows.Forms.Label();
            this.tbCantidadRep = new System.Windows.Forms.TextBox();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.tbPrecioUni = new System.Windows.Forms.TextBox();
            this.lblPrecioUni = new System.Windows.Forms.Label();
            this.tbPrecioTotal = new System.Windows.Forms.TextBox();
            this.lblPrecioTotal = new System.Windows.Forms.Label();
            this.tbPrecioServicio = new System.Windows.Forms.TextBox();
            this.lblPrecioServicio = new System.Windows.Forms.Label();
            this.tctrlSerProd = new System.Windows.Forms.TabControl();
            this.tPagSerProd = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.cbProductos = new System.Windows.Forms.ComboBox();
            this.tbPrecioTotalProd = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tbPrecioUniProd = new System.Windows.Forms.TextBox();
            this.tbCantidadProducto = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tctrlSerProd.SuspendLayout();
            this.tPagSerProd.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnRegresar
            // 
            this.btnRegresar.Location = new System.Drawing.Point(15, 490);
            this.btnRegresar.Name = "btnRegresar";
            this.btnRegresar.Size = new System.Drawing.Size(75, 23);
            this.btnRegresar.TabIndex = 0;
            this.btnRegresar.Text = "Regresar";
            this.btnRegresar.UseVisualStyleBackColor = true;
            this.btnRegresar.Click += new System.EventHandler(this.btnRegresar_Click);
            // 
            // lblVehiculo
            // 
            this.lblVehiculo.AutoSize = true;
            this.lblVehiculo.Location = new System.Drawing.Point(14, 11);
            this.lblVehiculo.Name = "lblVehiculo";
            this.lblVehiculo.Size = new System.Drawing.Size(50, 13);
            this.lblVehiculo.TabIndex = 1;
            this.lblVehiculo.Text = "Vehículo";
            // 
            // lblServicio
            // 
            this.lblServicio.AutoSize = true;
            this.lblServicio.Location = new System.Drawing.Point(14, 41);
            this.lblServicio.Name = "lblServicio";
            this.lblServicio.Size = new System.Drawing.Size(89, 13);
            this.lblServicio.TabIndex = 2;
            this.lblServicio.Text = "Indicar el servicio";
            // 
            // cbServicio
            // 
            this.cbServicio.FormattingEnabled = true;
            this.cbServicio.Location = new System.Drawing.Point(17, 58);
            this.cbServicio.Name = "cbServicio";
            this.cbServicio.Size = new System.Drawing.Size(165, 21);
            this.cbServicio.TabIndex = 3;
            this.cbServicio.SelectedIndexChanged += new System.EventHandler(this.cbServicio_SelectedIndexChanged);
            // 
            // lblPlaca
            // 
            this.lblPlaca.AutoSize = true;
            this.lblPlaca.Location = new System.Drawing.Point(14, 143);
            this.lblPlaca.Name = "lblPlaca";
            this.lblPlaca.Size = new System.Drawing.Size(34, 13);
            this.lblPlaca.TabIndex = 4;
            this.lblPlaca.Text = "Placa";
            // 
            // tbPlaca
            // 
            this.tbPlaca.Location = new System.Drawing.Point(17, 160);
            this.tbPlaca.Name = "tbPlaca";
            this.tbPlaca.Size = new System.Drawing.Size(165, 20);
            this.tbPlaca.TabIndex = 5;
            // 
            // tbModelo
            // 
            this.tbModelo.Location = new System.Drawing.Point(17, 262);
            this.tbModelo.Name = "tbModelo";
            this.tbModelo.Size = new System.Drawing.Size(165, 20);
            this.tbModelo.TabIndex = 7;
            // 
            // lblModelo
            // 
            this.lblModelo.AutoSize = true;
            this.lblModelo.Location = new System.Drawing.Point(14, 245);
            this.lblModelo.Name = "lblModelo";
            this.lblModelo.Size = new System.Drawing.Size(42, 13);
            this.lblModelo.TabIndex = 6;
            this.lblModelo.Text = "Modelo";
            // 
            // cbMarca
            // 
            this.cbMarca.FormattingEnabled = true;
            this.cbMarca.Location = new System.Drawing.Point(17, 212);
            this.cbMarca.Name = "cbMarca";
            this.cbMarca.Size = new System.Drawing.Size(165, 21);
            this.cbMarca.TabIndex = 9;
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.Location = new System.Drawing.Point(14, 195);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblMarca.Size = new System.Drawing.Size(37, 13);
            this.lblMarca.TabIndex = 8;
            this.lblMarca.Text = "Marca";
            // 
            // lblFechaEntrada
            // 
            this.lblFechaEntrada.AutoSize = true;
            this.lblFechaEntrada.Location = new System.Drawing.Point(460, 257);
            this.lblFechaEntrada.Name = "lblFechaEntrada";
            this.lblFechaEntrada.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblFechaEntrada.Size = new System.Drawing.Size(77, 13);
            this.lblFechaEntrada.TabIndex = 10;
            this.lblFechaEntrada.Text = "Fecha Entrada";
            // 
            // mtbFechaEntrada
            // 
            this.mtbFechaEntrada.Location = new System.Drawing.Point(463, 274);
            this.mtbFechaEntrada.Mask = "00/00/0000 90:00";
            this.mtbFechaEntrada.Name = "mtbFechaEntrada";
            this.mtbFechaEntrada.Size = new System.Drawing.Size(165, 20);
            this.mtbFechaEntrada.TabIndex = 11;
            this.mtbFechaEntrada.ValidatingType = typeof(System.DateTime);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(460, 78);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(39, 13);
            this.label7.TabIndex = 12;
            this.label7.Text = "Cliente";
            // 
            // tbNombreApeC
            // 
            this.tbNombreApeC.Location = new System.Drawing.Point(463, 125);
            this.tbNombreApeC.Name = "tbNombreApeC";
            this.tbNombreApeC.Size = new System.Drawing.Size(165, 20);
            this.tbNombreApeC.TabIndex = 14;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(460, 108);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(92, 13);
            this.label9.TabIndex = 13;
            this.label9.Text = "Nombre y Apellido";
            // 
            // tbTelefonoC
            // 
            this.tbTelefonoC.Location = new System.Drawing.Point(463, 225);
            this.tbTelefonoC.Name = "tbTelefonoC";
            this.tbTelefonoC.Size = new System.Drawing.Size(165, 20);
            this.tbTelefonoC.TabIndex = 20;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(460, 208);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(49, 13);
            this.label10.TabIndex = 19;
            this.label10.Text = "Teléfono";
            // 
            // tbDireccionC
            // 
            this.tbDireccionC.Location = new System.Drawing.Point(463, 175);
            this.tbDireccionC.Name = "tbDireccionC";
            this.tbDireccionC.Size = new System.Drawing.Size(165, 20);
            this.tbDireccionC.TabIndex = 18;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(460, 158);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(52, 13);
            this.label11.TabIndex = 17;
            this.label11.Text = "Dirección";
            // 
            // cbVendedor
            // 
            this.cbVendedor.FormattingEnabled = true;
            this.cbVendedor.Location = new System.Drawing.Point(656, 124);
            this.cbVendedor.Name = "cbVendedor";
            this.cbVendedor.Size = new System.Drawing.Size(165, 21);
            this.cbVendedor.TabIndex = 22;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(653, 107);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(44, 13);
            this.label12.TabIndex = 21;
            this.label12.Text = "Nombre";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(653, 78);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(53, 13);
            this.label13.TabIndex = 23;
            this.label13.Text = "Vendedor";
            // 
            // btnIngresar
            // 
            this.btnIngresar.Location = new System.Drawing.Point(96, 490);
            this.btnIngresar.Name = "btnIngresar";
            this.btnIngresar.Size = new System.Drawing.Size(75, 23);
            this.btnIngresar.TabIndex = 24;
            this.btnIngresar.Text = "Ingresar";
            this.btnIngresar.UseVisualStyleBackColor = true;
            this.btnIngresar.Click += new System.EventHandler(this.btnIngresar_Click);
            // 
            // btnFactura
            // 
            this.btnFactura.Location = new System.Drawing.Point(177, 490);
            this.btnFactura.Name = "btnFactura";
            this.btnFactura.Size = new System.Drawing.Size(75, 23);
            this.btnFactura.TabIndex = 25;
            this.btnFactura.Text = "Factura";
            this.btnFactura.UseVisualStyleBackColor = true;
            this.btnFactura.Click += new System.EventHandler(this.btnFactura_Click);
            // 
            // tbGiro
            // 
            this.tbGiro.Location = new System.Drawing.Point(657, 257);
            this.tbGiro.Name = "tbGiro";
            this.tbGiro.Size = new System.Drawing.Size(165, 20);
            this.tbGiro.TabIndex = 30;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(654, 240);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(26, 13);
            this.label8.TabIndex = 29;
            this.label8.Text = "Giro";
            // 
            // tbNIT
            // 
            this.tbNIT.Location = new System.Drawing.Point(656, 207);
            this.tbNIT.Name = "tbNIT";
            this.tbNIT.Size = new System.Drawing.Size(165, 20);
            this.tbNIT.TabIndex = 28;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(654, 190);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(25, 13);
            this.label14.TabIndex = 27;
            this.label14.Text = "NIT";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(654, 160);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(43, 13);
            this.label15.TabIndex = 26;
            this.label15.Text = "Factura";
            // 
            // cbCondPago
            // 
            this.cbCondPago.FormattingEnabled = true;
            this.cbCondPago.Location = new System.Drawing.Point(657, 304);
            this.cbCondPago.Name = "cbCondPago";
            this.cbCondPago.Size = new System.Drawing.Size(165, 21);
            this.cbCondPago.TabIndex = 32;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(654, 287);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(96, 13);
            this.label16.TabIndex = 31;
            this.label16.Text = "Condicion de pago";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(16, 26);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(163, 13);
            this.label17.TabIndex = 34;
            this.label17.Text = "Bienvenido, seleccione la acción";
            // 
            // cbRepuestos
            // 
            this.cbRepuestos.FormattingEnabled = true;
            this.cbRepuestos.Location = new System.Drawing.Point(223, 58);
            this.cbRepuestos.Name = "cbRepuestos";
            this.cbRepuestos.Size = new System.Drawing.Size(165, 21);
            this.cbRepuestos.TabIndex = 37;
            this.cbRepuestos.SelectedIndexChanged += new System.EventHandler(this.cbRepuestos_SelectedIndexChanged);
            // 
            // lblRepuestos
            // 
            this.lblRepuestos.AutoSize = true;
            this.lblRepuestos.Location = new System.Drawing.Point(220, 41);
            this.lblRepuestos.Name = "lblRepuestos";
            this.lblRepuestos.Size = new System.Drawing.Size(58, 13);
            this.lblRepuestos.TabIndex = 36;
            this.lblRepuestos.Text = "Repuestos";
            // 
            // tbCantidadRep
            // 
            this.tbCantidadRep.Location = new System.Drawing.Point(223, 110);
            this.tbCantidadRep.Name = "tbCantidadRep";
            this.tbCantidadRep.Size = new System.Drawing.Size(165, 20);
            this.tbCantidadRep.TabIndex = 39;
            this.tbCantidadRep.TextChanged += new System.EventHandler(this.tbCantidad_TextChanged);
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(220, 93);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(49, 13);
            this.lblCantidad.TabIndex = 38;
            this.lblCantidad.Text = "Cantidad";
            // 
            // tbPrecioUni
            // 
            this.tbPrecioUni.Location = new System.Drawing.Point(223, 162);
            this.tbPrecioUni.Name = "tbPrecioUni";
            this.tbPrecioUni.Size = new System.Drawing.Size(165, 20);
            this.tbPrecioUni.TabIndex = 41;
            this.tbPrecioUni.TextChanged += new System.EventHandler(this.tbPrecioUni_TextChanged);
            // 
            // lblPrecioUni
            // 
            this.lblPrecioUni.AutoSize = true;
            this.lblPrecioUni.Location = new System.Drawing.Point(220, 145);
            this.lblPrecioUni.Name = "lblPrecioUni";
            this.lblPrecioUni.Size = new System.Drawing.Size(76, 13);
            this.lblPrecioUni.TabIndex = 40;
            this.lblPrecioUni.Text = "Precio Unitario";
            // 
            // tbPrecioTotal
            // 
            this.tbPrecioTotal.Location = new System.Drawing.Point(223, 212);
            this.tbPrecioTotal.Name = "tbPrecioTotal";
            this.tbPrecioTotal.Size = new System.Drawing.Size(165, 20);
            this.tbPrecioTotal.TabIndex = 43;
            // 
            // lblPrecioTotal
            // 
            this.lblPrecioTotal.AutoSize = true;
            this.lblPrecioTotal.Location = new System.Drawing.Point(220, 195);
            this.lblPrecioTotal.Name = "lblPrecioTotal";
            this.lblPrecioTotal.Size = new System.Drawing.Size(64, 13);
            this.lblPrecioTotal.TabIndex = 42;
            this.lblPrecioTotal.Text = "Precio Total";
            // 
            // tbPrecioServicio
            // 
            this.tbPrecioServicio.Location = new System.Drawing.Point(17, 111);
            this.tbPrecioServicio.Name = "tbPrecioServicio";
            this.tbPrecioServicio.Size = new System.Drawing.Size(165, 20);
            this.tbPrecioServicio.TabIndex = 45;
            // 
            // lblPrecioServicio
            // 
            this.lblPrecioServicio.AutoSize = true;
            this.lblPrecioServicio.Location = new System.Drawing.Point(14, 94);
            this.lblPrecioServicio.Name = "lblPrecioServicio";
            this.lblPrecioServicio.Size = new System.Drawing.Size(78, 13);
            this.lblPrecioServicio.TabIndex = 44;
            this.lblPrecioServicio.Text = "Precio Servicio";
            // 
            // tctrlSerProd
            // 
            this.tctrlSerProd.Controls.Add(this.tPagSerProd);
            this.tctrlSerProd.Controls.Add(this.tabPage2);
            this.tctrlSerProd.Location = new System.Drawing.Point(16, 57);
            this.tctrlSerProd.Name = "tctrlSerProd";
            this.tctrlSerProd.SelectedIndex = 0;
            this.tctrlSerProd.Size = new System.Drawing.Size(413, 403);
            this.tctrlSerProd.TabIndex = 46;
            // 
            // tPagSerProd
            // 
            this.tPagSerProd.Controls.Add(this.cbRepuestos);
            this.tPagSerProd.Controls.Add(this.tbPrecioServicio);
            this.tPagSerProd.Controls.Add(this.lblVehiculo);
            this.tPagSerProd.Controls.Add(this.lblPrecioServicio);
            this.tPagSerProd.Controls.Add(this.lblServicio);
            this.tPagSerProd.Controls.Add(this.tbPrecioTotal);
            this.tPagSerProd.Controls.Add(this.cbServicio);
            this.tPagSerProd.Controls.Add(this.lblPrecioTotal);
            this.tPagSerProd.Controls.Add(this.lblPlaca);
            this.tPagSerProd.Controls.Add(this.tbPrecioUni);
            this.tPagSerProd.Controls.Add(this.tbPlaca);
            this.tPagSerProd.Controls.Add(this.lblPrecioUni);
            this.tPagSerProd.Controls.Add(this.lblModelo);
            this.tPagSerProd.Controls.Add(this.tbCantidadRep);
            this.tPagSerProd.Controls.Add(this.tbModelo);
            this.tPagSerProd.Controls.Add(this.lblCantidad);
            this.tPagSerProd.Controls.Add(this.lblMarca);
            this.tPagSerProd.Controls.Add(this.cbMarca);
            this.tPagSerProd.Controls.Add(this.lblRepuestos);
            this.tPagSerProd.Location = new System.Drawing.Point(4, 22);
            this.tPagSerProd.Name = "tPagSerProd";
            this.tPagSerProd.Padding = new System.Windows.Forms.Padding(3);
            this.tPagSerProd.Size = new System.Drawing.Size(405, 377);
            this.tPagSerProd.TabIndex = 0;
            this.tPagSerProd.Text = "Servicios";
            this.tPagSerProd.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.cbProductos);
            this.tabPage2.Controls.Add(this.tbPrecioTotalProd);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.tbPrecioUniProd);
            this.tabPage2.Controls.Add(this.tbCantidadProducto);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(405, 377);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Productos";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // cbProductos
            // 
            this.cbProductos.FormattingEnabled = true;
            this.cbProductos.Location = new System.Drawing.Point(17, 29);
            this.cbProductos.Name = "cbProductos";
            this.cbProductos.Size = new System.Drawing.Size(165, 21);
            this.cbProductos.TabIndex = 48;
            this.cbProductos.SelectedIndexChanged += new System.EventHandler(this.cbProductos_SelectedIndexChanged);
            // 
            // tbPrecioTotalProd
            // 
            this.tbPrecioTotalProd.Location = new System.Drawing.Point(17, 183);
            this.tbPrecioTotalProd.Name = "tbPrecioTotalProd";
            this.tbPrecioTotalProd.Size = new System.Drawing.Size(165, 20);
            this.tbPrecioTotalProd.TabIndex = 54;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(14, 12);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(55, 13);
            this.label6.TabIndex = 47;
            this.label6.Text = "Productos";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 166);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 13);
            this.label3.TabIndex = 53;
            this.label3.Text = "Precio Total";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(14, 64);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(49, 13);
            this.label5.TabIndex = 49;
            this.label5.Text = "Cantidad";
            // 
            // tbPrecioUniProd
            // 
            this.tbPrecioUniProd.Location = new System.Drawing.Point(17, 133);
            this.tbPrecioUniProd.Name = "tbPrecioUniProd";
            this.tbPrecioUniProd.Size = new System.Drawing.Size(165, 20);
            this.tbPrecioUniProd.TabIndex = 52;
            this.tbPrecioUniProd.TextChanged += new System.EventHandler(this.tbPrecioUniProd_TextChanged);
            // 
            // tbCantidadProducto
            // 
            this.tbCantidadProducto.Location = new System.Drawing.Point(17, 81);
            this.tbCantidadProducto.Name = "tbCantidadProducto";
            this.tbCantidadProducto.Size = new System.Drawing.Size(165, 20);
            this.tbCantidadProducto.TabIndex = 50;
            this.tbCantidadProducto.TextChanged += new System.EventHandler(this.tbCantidadProducto_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(14, 116);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 13);
            this.label4.TabIndex = 51;
            this.label4.Text = "Precio Unitario";
            // 
            // ServicioTaller
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(855, 565);
            this.Controls.Add(this.tctrlSerProd);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.cbCondPago);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.tbGiro);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.tbNIT);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.btnFactura);
            this.Controls.Add(this.btnIngresar);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.cbVendedor);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.tbTelefonoC);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.tbDireccionC);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.tbNombreApeC);
            this.Controls.Add(this.lblFechaEntrada);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.mtbFechaEntrada);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnRegresar);
            this.Name = "ServicioTaller";
            this.Text = "ServicioTaller";
            this.tctrlSerProd.ResumeLayout(false);
            this.tPagSerProd.ResumeLayout(false);
            this.tPagSerProd.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnRegresar;
        private System.Windows.Forms.Label lblVehiculo;
        private System.Windows.Forms.Label lblServicio;
        private System.Windows.Forms.ComboBox cbServicio;
        private System.Windows.Forms.Label lblPlaca;
        private System.Windows.Forms.TextBox tbPlaca;
        private System.Windows.Forms.TextBox tbModelo;
        private System.Windows.Forms.Label lblModelo;
        private System.Windows.Forms.ComboBox cbMarca;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblFechaEntrada;
        private System.Windows.Forms.MaskedTextBox mtbFechaEntrada;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tbNombreApeC;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox tbTelefonoC;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox tbDireccionC;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cbVendedor;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnIngresar;
        private System.Windows.Forms.Button btnFactura;
        private System.Windows.Forms.TextBox tbGiro;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox tbNIT;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.ComboBox cbCondPago;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.ComboBox cbRepuestos;
        private System.Windows.Forms.Label lblRepuestos;
        private System.Windows.Forms.TextBox tbCantidadRep;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.TextBox tbPrecioUni;
        private System.Windows.Forms.Label lblPrecioUni;
        private System.Windows.Forms.TextBox tbPrecioTotal;
        private System.Windows.Forms.Label lblPrecioTotal;
        private System.Windows.Forms.TextBox tbPrecioServicio;
        private System.Windows.Forms.Label lblPrecioServicio;
        private System.Windows.Forms.TabControl tctrlSerProd;
        private System.Windows.Forms.TabPage tPagSerProd;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.ComboBox cbProductos;
        private System.Windows.Forms.TextBox tbPrecioTotalProd;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbPrecioUniProd;
        private System.Windows.Forms.TextBox tbCantidadProducto;
        private System.Windows.Forms.Label label4;
    }
}