namespace TallerJV
{
    partial class GenerarFacturas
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
            this.dgvFacturaCompleta = new System.Windows.Forms.DataGridView();
            this.btnRegresar = new System.Windows.Forms.Button();
            this.btnGenerarFactura = new System.Windows.Forms.Button();
            this.printDocument = new System.Drawing.Printing.PrintDocument();
            this.tbNumeroRegistro = new System.Windows.Forms.TextBox();
            this.tbNombreVendedor = new System.Windows.Forms.TextBox();
            this.tbPlaca = new System.Windows.Forms.TextBox();
            this.tbNombreCliente = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tbNIT = new System.Windows.Forms.TextBox();
            this.tbCondPago = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbPrecioServ = new System.Windows.Forms.TextBox();
            this.tbNombreServ = new System.Windows.Forms.TextBox();
            this.tbCantidadProd = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tbPrecioProd = new System.Windows.Forms.TextBox();
            this.tbNombreProd = new System.Windows.Forms.TextBox();
            this.tbCantidadRep = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.tbPrecioRep = new System.Windows.Forms.TextBox();
            this.tbNombreRep = new System.Windows.Forms.TextBox();
            this.tbTotalPagar = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.tbImpuesto = new System.Windows.Forms.TextBox();
            this.tbTotal = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.tbFecha = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFacturaCompleta)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvFacturaCompleta
            // 
            this.dgvFacturaCompleta.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFacturaCompleta.Location = new System.Drawing.Point(12, 12);
            this.dgvFacturaCompleta.Name = "dgvFacturaCompleta";
            this.dgvFacturaCompleta.Size = new System.Drawing.Size(777, 176);
            this.dgvFacturaCompleta.TabIndex = 0;
            this.dgvFacturaCompleta.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFacturaCompleta_CellContentClick);
            // 
            // btnRegresar
            // 
            this.btnRegresar.Location = new System.Drawing.Point(599, 455);
            this.btnRegresar.Name = "btnRegresar";
            this.btnRegresar.Size = new System.Drawing.Size(75, 23);
            this.btnRegresar.TabIndex = 1;
            this.btnRegresar.Text = "Regresar";
            this.btnRegresar.UseVisualStyleBackColor = true;
            this.btnRegresar.Click += new System.EventHandler(this.btnRegresar_Click);
            // 
            // btnGenerarFactura
            // 
            this.btnGenerarFactura.Location = new System.Drawing.Point(680, 455);
            this.btnGenerarFactura.Name = "btnGenerarFactura";
            this.btnGenerarFactura.Size = new System.Drawing.Size(109, 23);
            this.btnGenerarFactura.TabIndex = 2;
            this.btnGenerarFactura.Text = "Generar Factura";
            this.btnGenerarFactura.UseVisualStyleBackColor = true;
            this.btnGenerarFactura.Click += new System.EventHandler(this.btnGenerarFactura_Click);
            // 
            // printDocument
            // 
            this.printDocument.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.Imprimir);
            // 
            // tbNumeroRegistro
            // 
            this.tbNumeroRegistro.Location = new System.Drawing.Point(98, 232);
            this.tbNumeroRegistro.Name = "tbNumeroRegistro";
            this.tbNumeroRegistro.Size = new System.Drawing.Size(147, 20);
            this.tbNumeroRegistro.TabIndex = 3;
            // 
            // tbNombreVendedor
            // 
            this.tbNombreVendedor.Location = new System.Drawing.Point(98, 258);
            this.tbNombreVendedor.Name = "tbNombreVendedor";
            this.tbNombreVendedor.Size = new System.Drawing.Size(147, 20);
            this.tbNombreVendedor.TabIndex = 4;
            // 
            // tbPlaca
            // 
            this.tbPlaca.Location = new System.Drawing.Point(98, 351);
            this.tbPlaca.Name = "tbPlaca";
            this.tbPlaca.Size = new System.Drawing.Size(148, 20);
            this.tbPlaca.TabIndex = 6;
            // 
            // tbNombreCliente
            // 
            this.tbNombreCliente.Location = new System.Drawing.Point(98, 325);
            this.tbNombreCliente.Name = "tbNombreCliente";
            this.tbNombreCliente.Size = new System.Drawing.Size(147, 20);
            this.tbNombreCliente.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(95, 211);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "Empresa";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Cursor = System.Windows.Forms.Cursors.Default;
            this.label2.Location = new System.Drawing.Point(9, 191);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "DATOS DE LA FACTURA";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(96, 309);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(39, 13);
            this.label3.TabIndex = 9;
            this.label3.Text = "Cliente";
            // 
            // tbNIT
            // 
            this.tbNIT.Location = new System.Drawing.Point(98, 377);
            this.tbNIT.Name = "tbNIT";
            this.tbNIT.Size = new System.Drawing.Size(148, 20);
            this.tbNIT.TabIndex = 10;
            // 
            // tbCondPago
            // 
            this.tbCondPago.Location = new System.Drawing.Point(98, 403);
            this.tbCondPago.Name = "tbCondPago";
            this.tbCondPago.Size = new System.Drawing.Size(148, 20);
            this.tbCondPago.TabIndex = 11;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(340, 215);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 13);
            this.label4.TabIndex = 14;
            this.label4.Text = "Servicio";
            // 
            // tbPrecioServ
            // 
            this.tbPrecioServ.Location = new System.Drawing.Point(342, 257);
            this.tbPrecioServ.Name = "tbPrecioServ";
            this.tbPrecioServ.Size = new System.Drawing.Size(148, 20);
            this.tbPrecioServ.TabIndex = 13;
            // 
            // tbNombreServ
            // 
            this.tbNombreServ.Location = new System.Drawing.Point(342, 231);
            this.tbNombreServ.Name = "tbNombreServ";
            this.tbNombreServ.Size = new System.Drawing.Size(147, 20);
            this.tbNombreServ.TabIndex = 12;
            // 
            // tbCantidadProd
            // 
            this.tbCantidadProd.Location = new System.Drawing.Point(341, 378);
            this.tbCantidadProd.Name = "tbCantidadProd";
            this.tbCantidadProd.Size = new System.Drawing.Size(148, 20);
            this.tbCantidadProd.TabIndex = 19;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(339, 310);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(50, 13);
            this.label5.TabIndex = 18;
            this.label5.Text = "Producto";
            // 
            // tbPrecioProd
            // 
            this.tbPrecioProd.Location = new System.Drawing.Point(341, 352);
            this.tbPrecioProd.Name = "tbPrecioProd";
            this.tbPrecioProd.Size = new System.Drawing.Size(148, 20);
            this.tbPrecioProd.TabIndex = 17;
            // 
            // tbNombreProd
            // 
            this.tbNombreProd.Location = new System.Drawing.Point(342, 326);
            this.tbNombreProd.Name = "tbNombreProd";
            this.tbNombreProd.Size = new System.Drawing.Size(147, 20);
            this.tbNombreProd.TabIndex = 16;
            // 
            // tbCantidadRep
            // 
            this.tbCantidadRep.Location = new System.Drawing.Point(607, 283);
            this.tbCantidadRep.Name = "tbCantidadRep";
            this.tbCantidadRep.Size = new System.Drawing.Size(148, 20);
            this.tbCantidadRep.TabIndex = 23;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(606, 215);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 13);
            this.label6.TabIndex = 22;
            this.label6.Text = "Repuesto";
            // 
            // tbPrecioRep
            // 
            this.tbPrecioRep.Location = new System.Drawing.Point(607, 257);
            this.tbPrecioRep.Name = "tbPrecioRep";
            this.tbPrecioRep.Size = new System.Drawing.Size(148, 20);
            this.tbPrecioRep.TabIndex = 21;
            // 
            // tbNombreRep
            // 
            this.tbNombreRep.Location = new System.Drawing.Point(607, 231);
            this.tbNombreRep.Name = "tbNombreRep";
            this.tbNombreRep.Size = new System.Drawing.Size(147, 20);
            this.tbNombreRep.TabIndex = 20;
            // 
            // tbTotalPagar
            // 
            this.tbTotalPagar.Location = new System.Drawing.Point(608, 379);
            this.tbTotalPagar.Name = "tbTotalPagar";
            this.tbTotalPagar.Size = new System.Drawing.Size(148, 20);
            this.tbTotalPagar.TabIndex = 27;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(608, 311);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(31, 13);
            this.label7.TabIndex = 26;
            this.label7.Text = "Total";
            // 
            // tbImpuesto
            // 
            this.tbImpuesto.Location = new System.Drawing.Point(608, 353);
            this.tbImpuesto.Name = "tbImpuesto";
            this.tbImpuesto.Size = new System.Drawing.Size(148, 20);
            this.tbImpuesto.TabIndex = 25;
            // 
            // tbTotal
            // 
            this.tbTotal.Location = new System.Drawing.Point(609, 327);
            this.tbTotal.Name = "tbTotal";
            this.tbTotal.Size = new System.Drawing.Size(147, 20);
            this.tbTotal.TabIndex = 24;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(9, 233);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(72, 13);
            this.label8.TabIndex = 28;
            this.label8.Text = "N° FACTURA";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(9, 260);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(66, 13);
            this.label9.TabIndex = 29;
            this.label9.Text = "EMPLEADO";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(9, 351);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(41, 13);
            this.label10.TabIndex = 31;
            this.label10.Text = "PLACA";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(9, 324);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(52, 13);
            this.label11.TabIndex = 30;
            this.label11.Text = "CLIENTE";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(9, 403);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(83, 13);
            this.label12.TabIndex = 33;
            this.label12.Text = "TIPO DE PAGO";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(9, 376);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(25, 13);
            this.label13.TabIndex = 32;
            this.label13.Text = "NIT";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(269, 258);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(47, 13);
            this.label14.TabIndex = 35;
            this.label14.Text = "PRECIO";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(269, 231);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(57, 13);
            this.label15.TabIndex = 34;
            this.label15.Text = "SERVICIO";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(269, 353);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(47, 13);
            this.label16.TabIndex = 37;
            this.label16.Text = "PRECIO";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(269, 326);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(68, 13);
            this.label17.TabIndex = 36;
            this.label17.Text = "PRODUCTO";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(269, 379);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(62, 13);
            this.label18.TabIndex = 38;
            this.label18.Text = "CANTIDAD";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(510, 285);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(62, 13);
            this.label19.TabIndex = 41;
            this.label19.Text = "CANTIDAD";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(510, 259);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(47, 13);
            this.label20.TabIndex = 40;
            this.label20.Text = "PRECIO";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(510, 232);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(66, 13);
            this.label21.TabIndex = 39;
            this.label21.Text = "REPUESTO";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(510, 378);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(92, 13);
            this.label22.TabIndex = 44;
            this.label22.Text = "TOTAL A PAGAR";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(510, 352);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(47, 13);
            this.label23.TabIndex = 43;
            this.label23.Text = "IVA 13%";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(510, 325);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(42, 13);
            this.label24.TabIndex = 42;
            this.label24.Text = "TOTAL";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(9, 429);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(42, 13);
            this.label25.TabIndex = 46;
            this.label25.Text = "FECHA";
            // 
            // tbFecha
            // 
            this.tbFecha.Location = new System.Drawing.Point(98, 429);
            this.tbFecha.Name = "tbFecha";
            this.tbFecha.Size = new System.Drawing.Size(148, 20);
            this.tbFecha.TabIndex = 45;
            // 
            // GenerarFacturas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(801, 490);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.tbFecha);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.label23);
            this.Controls.Add(this.label24);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.tbTotalPagar);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.tbImpuesto);
            this.Controls.Add(this.tbTotal);
            this.Controls.Add(this.tbCantidadRep);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.tbPrecioRep);
            this.Controls.Add(this.tbNombreRep);
            this.Controls.Add(this.tbCantidadProd);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbPrecioProd);
            this.Controls.Add(this.tbNombreProd);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tbPrecioServ);
            this.Controls.Add(this.tbNombreServ);
            this.Controls.Add(this.tbCondPago);
            this.Controls.Add(this.tbNIT);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbPlaca);
            this.Controls.Add(this.tbNombreCliente);
            this.Controls.Add(this.tbNombreVendedor);
            this.Controls.Add(this.tbNumeroRegistro);
            this.Controls.Add(this.btnGenerarFactura);
            this.Controls.Add(this.btnRegresar);
            this.Controls.Add(this.dgvFacturaCompleta);
            this.Name = "GenerarFacturas";
            this.Text = "GenerarFacturas";
            ((System.ComponentModel.ISupportInitialize)(this.dgvFacturaCompleta)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvFacturaCompleta;
        private System.Windows.Forms.Button btnRegresar;
        private System.Windows.Forms.Button btnGenerarFactura;
        private System.Drawing.Printing.PrintDocument printDocument;
        private System.Windows.Forms.TextBox tbNumeroRegistro;
        private System.Windows.Forms.TextBox tbNombreVendedor;
        private System.Windows.Forms.TextBox tbPlaca;
        private System.Windows.Forms.TextBox tbNombreCliente;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbNIT;
        private System.Windows.Forms.TextBox tbCondPago;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbPrecioServ;
        private System.Windows.Forms.TextBox tbNombreServ;
        private System.Windows.Forms.TextBox tbCantidadProd;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbPrecioProd;
        private System.Windows.Forms.TextBox tbNombreProd;
        private System.Windows.Forms.TextBox tbCantidadRep;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox tbPrecioRep;
        private System.Windows.Forms.TextBox tbNombreRep;
        private System.Windows.Forms.TextBox tbTotalPagar;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tbImpuesto;
        private System.Windows.Forms.TextBox tbTotal;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox tbFecha;
    }
}