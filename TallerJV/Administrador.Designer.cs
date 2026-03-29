namespace TallerJV
{
    partial class Administrador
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
            this.tabBusqueda = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.cbTablas = new System.Windows.Forms.ComboBox();
            this.btnBuscarCate = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvVistaAdm = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label17 = new System.Windows.Forms.Label();
            this.cbEstadoP = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.tbID = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.tbPrecioProd = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cbProveedorProd = new System.Windows.Forms.ComboBox();
            this.btnActualizarProd = new System.Windows.Forms.Button();
            this.btnInsertarProd = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.tbDescripProd = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cbCategoriaProd = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbCantidadProd = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tbNombreProd = new System.Windows.Forms.TextBox();
            this.dgvProductos = new System.Windows.Forms.DataGridView();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.label16 = new System.Windows.Forms.Label();
            this.cbEstadoR = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.tbIdRep = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.tbPrecioRep = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cbProveRepuesto = new System.Windows.Forms.ComboBox();
            this.btnActualizarRep = new System.Windows.Forms.Button();
            this.btnInsertarRep = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.tbDescRep = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.cbCateRepuesto = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.tbCantRepuesto = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.tbNombreRep = new System.Windows.Forms.TextBox();
            this.dgvRepuesto = new System.Windows.Forms.DataGridView();
            this.tabBusqueda.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVistaAdm)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRepuesto)).BeginInit();
            this.SuspendLayout();
            // 
            // btnRegresar
            // 
            this.btnRegresar.Location = new System.Drawing.Point(28, 458);
            this.btnRegresar.Margin = new System.Windows.Forms.Padding(2);
            this.btnRegresar.Name = "btnRegresar";
            this.btnRegresar.Size = new System.Drawing.Size(75, 23);
            this.btnRegresar.TabIndex = 4;
            this.btnRegresar.Text = "Regresar";
            this.btnRegresar.UseVisualStyleBackColor = true;
            this.btnRegresar.Click += new System.EventHandler(this.btnRegresar_Click);
            // 
            // tabBusqueda
            // 
            this.tabBusqueda.Controls.Add(this.tabPage1);
            this.tabBusqueda.Controls.Add(this.tabPage2);
            this.tabBusqueda.Controls.Add(this.tabPage3);
            this.tabBusqueda.Location = new System.Drawing.Point(28, 25);
            this.tabBusqueda.Margin = new System.Windows.Forms.Padding(2);
            this.tabBusqueda.Name = "tabBusqueda";
            this.tabBusqueda.SelectedIndex = 0;
            this.tabBusqueda.Size = new System.Drawing.Size(863, 411);
            this.tabBusqueda.TabIndex = 3;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.cbTablas);
            this.tabPage1.Controls.Add(this.btnBuscarCate);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.dgvVistaAdm);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage1.Size = new System.Drawing.Size(855, 385);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Buscador";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // cbTablas
            // 
            this.cbTablas.FormattingEnabled = true;
            this.cbTablas.Location = new System.Drawing.Point(15, 47);
            this.cbTablas.Margin = new System.Windows.Forms.Padding(2);
            this.cbTablas.Name = "cbTablas";
            this.cbTablas.Size = new System.Drawing.Size(140, 21);
            this.cbTablas.TabIndex = 6;
            // 
            // btnBuscarCate
            // 
            this.btnBuscarCate.Location = new System.Drawing.Point(44, 109);
            this.btnBuscarCate.Margin = new System.Windows.Forms.Padding(2);
            this.btnBuscarCate.Name = "btnBuscarCate";
            this.btnBuscarCate.Size = new System.Drawing.Size(80, 25);
            this.btnBuscarCate.TabIndex = 5;
            this.btnBuscarCate.Text = "Buscar";
            this.btnBuscarCate.UseVisualStyleBackColor = true;
            this.btnBuscarCate.Click += new System.EventHandler(this.btnBuscarCate_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 32);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Categorías";
            // 
            // dgvVistaAdm
            // 
            this.dgvVistaAdm.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVistaAdm.Location = new System.Drawing.Point(182, 32);
            this.dgvVistaAdm.Margin = new System.Windows.Forms.Padding(2);
            this.dgvVistaAdm.Name = "dgvVistaAdm";
            this.dgvVistaAdm.RowHeadersVisible = false;
            this.dgvVistaAdm.RowHeadersWidth = 51;
            this.dgvVistaAdm.RowTemplate.Height = 24;
            this.dgvVistaAdm.Size = new System.Drawing.Size(649, 329);
            this.dgvVistaAdm.TabIndex = 2;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.label17);
            this.tabPage2.Controls.Add(this.cbEstadoP);
            this.tabPage2.Controls.Add(this.label14);
            this.tabPage2.Controls.Add(this.tbID);
            this.tabPage2.Controls.Add(this.label7);
            this.tabPage2.Controls.Add(this.tbPrecioProd);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.cbProveedorProd);
            this.tabPage2.Controls.Add(this.btnActualizarProd);
            this.tabPage2.Controls.Add(this.btnInsertarProd);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.tbDescripProd);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.cbCategoriaProd);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Controls.Add(this.tbCantidadProd);
            this.tabPage2.Controls.Add(this.label1);
            this.tabPage2.Controls.Add(this.tbNombreProd);
            this.tabPage2.Controls.Add(this.dgvProductos);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage2.Size = new System.Drawing.Size(855, 385);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Agregar Producto";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(3, 304);
            this.label17.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(40, 13);
            this.label17.TabIndex = 37;
            this.label17.Text = "Estado";
            // 
            // cbEstadoP
            // 
            this.cbEstadoP.FormattingEnabled = true;
            this.cbEstadoP.Location = new System.Drawing.Point(6, 319);
            this.cbEstadoP.Margin = new System.Windows.Forms.Padding(2);
            this.cbEstadoP.Name = "cbEstadoP";
            this.cbEstadoP.Size = new System.Drawing.Size(115, 21);
            this.cbEstadoP.TabIndex = 36;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(3, 15);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(18, 13);
            this.label14.TabIndex = 17;
            this.label14.Text = "ID";
            // 
            // tbID
            // 
            this.tbID.Location = new System.Drawing.Point(6, 30);
            this.tbID.Margin = new System.Windows.Forms.Padding(2);
            this.tbID.Name = "tbID";
            this.tbID.Size = new System.Drawing.Size(185, 20);
            this.tbID.TabIndex = 16;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(3, 222);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(37, 13);
            this.label7.TabIndex = 15;
            this.label7.Text = "Precio";
            // 
            // tbPrecioProd
            // 
            this.tbPrecioProd.Location = new System.Drawing.Point(6, 238);
            this.tbPrecioProd.Margin = new System.Windows.Forms.Padding(2);
            this.tbPrecioProd.Name = "tbPrecioProd";
            this.tbPrecioProd.Size = new System.Drawing.Size(115, 20);
            this.tbPrecioProd.TabIndex = 14;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(3, 93);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 13);
            this.label6.TabIndex = 13;
            this.label6.Text = "Proveedor";
            // 
            // cbProveedorProd
            // 
            this.cbProveedorProd.FormattingEnabled = true;
            this.cbProveedorProd.Location = new System.Drawing.Point(6, 109);
            this.cbProveedorProd.Margin = new System.Windows.Forms.Padding(2);
            this.cbProveedorProd.Name = "cbProveedorProd";
            this.cbProveedorProd.Size = new System.Drawing.Size(115, 21);
            this.cbProveedorProd.TabIndex = 12;
            // 
            // btnActualizarProd
            // 
            this.btnActualizarProd.Location = new System.Drawing.Point(130, 353);
            this.btnActualizarProd.Margin = new System.Windows.Forms.Padding(2);
            this.btnActualizarProd.Name = "btnActualizarProd";
            this.btnActualizarProd.Size = new System.Drawing.Size(98, 19);
            this.btnActualizarProd.TabIndex = 10;
            this.btnActualizarProd.Text = "Actualizar";
            this.btnActualizarProd.UseVisualStyleBackColor = true;
            this.btnActualizarProd.Click += new System.EventHandler(this.btnActualizarProd_Click);
            // 
            // btnInsertarProd
            // 
            this.btnInsertarProd.Location = new System.Drawing.Point(5, 353);
            this.btnInsertarProd.Margin = new System.Windows.Forms.Padding(2);
            this.btnInsertarProd.Name = "btnInsertarProd";
            this.btnInsertarProd.Size = new System.Drawing.Size(98, 19);
            this.btnInsertarProd.TabIndex = 9;
            this.btnInsertarProd.Text = "Insertar";
            this.btnInsertarProd.UseVisualStyleBackColor = true;
            this.btnInsertarProd.Click += new System.EventHandler(this.btnInsertarProd_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(3, 265);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Descripción";
            // 
            // tbDescripProd
            // 
            this.tbDescripProd.Location = new System.Drawing.Point(6, 281);
            this.tbDescripProd.Margin = new System.Windows.Forms.Padding(2);
            this.tbDescripProd.Name = "tbDescripProd";
            this.tbDescripProd.Size = new System.Drawing.Size(185, 20);
            this.tbDescripProd.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(3, 138);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Categorias";
            // 
            // cbCategoriaProd
            // 
            this.cbCategoriaProd.FormattingEnabled = true;
            this.cbCategoriaProd.Location = new System.Drawing.Point(6, 153);
            this.cbCategoriaProd.Margin = new System.Windows.Forms.Padding(2);
            this.cbCategoriaProd.Name = "cbCategoriaProd";
            this.cbCategoriaProd.Size = new System.Drawing.Size(115, 21);
            this.cbCategoriaProd.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 182);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Cantidad";
            // 
            // tbCantidadProd
            // 
            this.tbCantidadProd.Location = new System.Drawing.Point(6, 197);
            this.tbCantidadProd.Margin = new System.Windows.Forms.Padding(2);
            this.tbCantidadProd.Name = "tbCantidadProd";
            this.tbCantidadProd.Size = new System.Drawing.Size(115, 20);
            this.tbCantidadProd.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 52);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Nombre de Producto";
            // 
            // tbNombreProd
            // 
            this.tbNombreProd.Location = new System.Drawing.Point(6, 67);
            this.tbNombreProd.Margin = new System.Windows.Forms.Padding(2);
            this.tbNombreProd.Name = "tbNombreProd";
            this.tbNombreProd.Size = new System.Drawing.Size(185, 20);
            this.tbNombreProd.TabIndex = 1;
            // 
            // dgvProductos
            // 
            this.dgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProductos.Location = new System.Drawing.Point(300, 5);
            this.dgvProductos.Margin = new System.Windows.Forms.Padding(2);
            this.dgvProductos.Name = "dgvProductos";
            this.dgvProductos.RowHeadersVisible = false;
            this.dgvProductos.RowHeadersWidth = 51;
            this.dgvProductos.RowTemplate.Height = 24;
            this.dgvProductos.Size = new System.Drawing.Size(553, 378);
            this.dgvProductos.TabIndex = 0;
            this.dgvProductos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProductos_CellContentClick);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.label16);
            this.tabPage3.Controls.Add(this.cbEstadoR);
            this.tabPage3.Controls.Add(this.label15);
            this.tabPage3.Controls.Add(this.tbIdRep);
            this.tabPage3.Controls.Add(this.label8);
            this.tabPage3.Controls.Add(this.tbPrecioRep);
            this.tabPage3.Controls.Add(this.label9);
            this.tabPage3.Controls.Add(this.cbProveRepuesto);
            this.tabPage3.Controls.Add(this.btnActualizarRep);
            this.tabPage3.Controls.Add(this.btnInsertarRep);
            this.tabPage3.Controls.Add(this.label10);
            this.tabPage3.Controls.Add(this.tbDescRep);
            this.tabPage3.Controls.Add(this.label11);
            this.tabPage3.Controls.Add(this.cbCateRepuesto);
            this.tabPage3.Controls.Add(this.label12);
            this.tabPage3.Controls.Add(this.tbCantRepuesto);
            this.tabPage3.Controls.Add(this.label13);
            this.tabPage3.Controls.Add(this.tbNombreRep);
            this.tabPage3.Controls.Add(this.dgvRepuesto);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage3.Size = new System.Drawing.Size(855, 385);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Agregar Repuesto";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(3, 303);
            this.label16.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(40, 13);
            this.label16.TabIndex = 35;
            this.label16.Text = "Estado";
            // 
            // cbEstadoR
            // 
            this.cbEstadoR.FormattingEnabled = true;
            this.cbEstadoR.Location = new System.Drawing.Point(6, 318);
            this.cbEstadoR.Margin = new System.Windows.Forms.Padding(2);
            this.cbEstadoR.Name = "cbEstadoR";
            this.cbEstadoR.Size = new System.Drawing.Size(115, 21);
            this.cbEstadoR.TabIndex = 34;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(3, 13);
            this.label15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(18, 13);
            this.label15.TabIndex = 33;
            this.label15.Text = "ID";
            // 
            // tbIdRep
            // 
            this.tbIdRep.Location = new System.Drawing.Point(6, 28);
            this.tbIdRep.Margin = new System.Windows.Forms.Padding(2);
            this.tbIdRep.Name = "tbIdRep";
            this.tbIdRep.Size = new System.Drawing.Size(185, 20);
            this.tbIdRep.TabIndex = 32;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(3, 220);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(37, 13);
            this.label8.TabIndex = 31;
            this.label8.Text = "Precio";
            // 
            // tbPrecioRep
            // 
            this.tbPrecioRep.Location = new System.Drawing.Point(6, 236);
            this.tbPrecioRep.Margin = new System.Windows.Forms.Padding(2);
            this.tbPrecioRep.Name = "tbPrecioRep";
            this.tbPrecioRep.Size = new System.Drawing.Size(115, 20);
            this.tbPrecioRep.TabIndex = 30;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(3, 91);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(56, 13);
            this.label9.TabIndex = 29;
            this.label9.Text = "Proveedor";
            // 
            // cbProveRepuesto
            // 
            this.cbProveRepuesto.FormattingEnabled = true;
            this.cbProveRepuesto.Location = new System.Drawing.Point(6, 107);
            this.cbProveRepuesto.Margin = new System.Windows.Forms.Padding(2);
            this.cbProveRepuesto.Name = "cbProveRepuesto";
            this.cbProveRepuesto.Size = new System.Drawing.Size(115, 21);
            this.cbProveRepuesto.TabIndex = 28;
            // 
            // btnActualizarRep
            // 
            this.btnActualizarRep.Location = new System.Drawing.Point(130, 353);
            this.btnActualizarRep.Margin = new System.Windows.Forms.Padding(2);
            this.btnActualizarRep.Name = "btnActualizarRep";
            this.btnActualizarRep.Size = new System.Drawing.Size(98, 19);
            this.btnActualizarRep.TabIndex = 26;
            this.btnActualizarRep.Text = "Actualizar";
            this.btnActualizarRep.UseVisualStyleBackColor = true;
            this.btnActualizarRep.Click += new System.EventHandler(this.btnActualizarRep_Click);
            // 
            // btnInsertarRep
            // 
            this.btnInsertarRep.Location = new System.Drawing.Point(5, 353);
            this.btnInsertarRep.Margin = new System.Windows.Forms.Padding(2);
            this.btnInsertarRep.Name = "btnInsertarRep";
            this.btnInsertarRep.Size = new System.Drawing.Size(98, 19);
            this.btnInsertarRep.TabIndex = 25;
            this.btnInsertarRep.Text = "Insertar";
            this.btnInsertarRep.UseVisualStyleBackColor = true;
            this.btnInsertarRep.Click += new System.EventHandler(this.btnInsertarRep_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(3, 263);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(63, 13);
            this.label10.TabIndex = 24;
            this.label10.Text = "Descripción";
            // 
            // tbDescRep
            // 
            this.tbDescRep.Location = new System.Drawing.Point(6, 279);
            this.tbDescRep.Margin = new System.Windows.Forms.Padding(2);
            this.tbDescRep.Name = "tbDescRep";
            this.tbDescRep.Size = new System.Drawing.Size(185, 20);
            this.tbDescRep.TabIndex = 23;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(3, 136);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(57, 13);
            this.label11.TabIndex = 22;
            this.label11.Text = "Categorias";
            // 
            // cbCateRepuesto
            // 
            this.cbCateRepuesto.FormattingEnabled = true;
            this.cbCateRepuesto.Location = new System.Drawing.Point(6, 151);
            this.cbCateRepuesto.Margin = new System.Windows.Forms.Padding(2);
            this.cbCateRepuesto.Name = "cbCateRepuesto";
            this.cbCateRepuesto.Size = new System.Drawing.Size(115, 21);
            this.cbCateRepuesto.TabIndex = 21;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(3, 180);
            this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(49, 13);
            this.label12.TabIndex = 20;
            this.label12.Text = "Cantidad";
            // 
            // tbCantRepuesto
            // 
            this.tbCantRepuesto.Location = new System.Drawing.Point(6, 195);
            this.tbCantRepuesto.Margin = new System.Windows.Forms.Padding(2);
            this.tbCantRepuesto.Name = "tbCantRepuesto";
            this.tbCantRepuesto.Size = new System.Drawing.Size(115, 20);
            this.tbCantRepuesto.TabIndex = 19;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(3, 50);
            this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(108, 13);
            this.label13.TabIndex = 18;
            this.label13.Text = "Nombre de Repuesto";
            // 
            // tbNombreRep
            // 
            this.tbNombreRep.Location = new System.Drawing.Point(6, 65);
            this.tbNombreRep.Margin = new System.Windows.Forms.Padding(2);
            this.tbNombreRep.Name = "tbNombreRep";
            this.tbNombreRep.Size = new System.Drawing.Size(185, 20);
            this.tbNombreRep.TabIndex = 17;
            // 
            // dgvRepuesto
            // 
            this.dgvRepuesto.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRepuesto.Location = new System.Drawing.Point(300, 5);
            this.dgvRepuesto.Margin = new System.Windows.Forms.Padding(2);
            this.dgvRepuesto.Name = "dgvRepuesto";
            this.dgvRepuesto.RowHeadersVisible = false;
            this.dgvRepuesto.RowHeadersWidth = 51;
            this.dgvRepuesto.RowTemplate.Height = 24;
            this.dgvRepuesto.Size = new System.Drawing.Size(553, 378);
            this.dgvRepuesto.TabIndex = 16;
            this.dgvRepuesto.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRepuesto_CellContentClick);
            // 
            // Administrador
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(919, 502);
            this.Controls.Add(this.btnRegresar);
            this.Controls.Add(this.tabBusqueda);
            this.Name = "Administrador";
            this.Text = "Administrador";
            this.Load += new System.EventHandler(this.Administrador_Load);
            this.tabBusqueda.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVistaAdm)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRepuesto)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnRegresar;
        private System.Windows.Forms.TabControl tabBusqueda;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.ComboBox cbTablas;
        private System.Windows.Forms.Button btnBuscarCate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvVistaAdm;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tbPrecioProd;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cbProveedorProd;
        private System.Windows.Forms.Button btnActualizarProd;
        private System.Windows.Forms.Button btnInsertarProd;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbDescripProd;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbCategoriaProd;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbCantidadProd;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbNombreProd;
        private System.Windows.Forms.DataGridView dgvProductos;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox tbPrecioRep;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cbProveRepuesto;
        private System.Windows.Forms.Button btnActualizarRep;
        private System.Windows.Forms.Button btnInsertarRep;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox tbDescRep;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cbCateRepuesto;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox tbCantRepuesto;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox tbNombreRep;
        private System.Windows.Forms.DataGridView dgvRepuesto;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox tbID;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox tbIdRep;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.ComboBox cbEstadoR;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.ComboBox cbEstadoP;
    }
}