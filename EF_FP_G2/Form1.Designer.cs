namespace EF_FP_G2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            toolStrip1 = new ToolStrip();
            tsbListadoCliente = new ToolStripButton();
            toolStripButton1 = new ToolStripButton();
            groupBox1 = new GroupBox();
            btnRegistrar = new Button();
            txtTelefono = new TextBox();
            txtDni = new TextBox();
            txtApellidos = new TextBox();
            txtNombre = new TextBox();
            label3 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            btnRegistrarProductos = new Button();
            txtStock = new TextBox();
            label11 = new Label();
            txtPrecio = new TextBox();
            txtNombreP = new TextBox();
            txtCodigo = new TextBox();
            comboBox1 = new ComboBox();
            label9 = new Label();
            label10 = new Label();
            label8 = new Label();
            label7 = new Label();
            label2 = new Label();
            groupBox3 = new GroupBox();
            textBox6 = new TextBox();
            btnAsignarProducto = new Button();
            textBox5 = new TextBox();
            textBox4 = new TextBox();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            toolStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { tsbListadoCliente, toolStripButton1 });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(778, 27);
            toolStrip1.TabIndex = 2;
            toolStrip1.Text = "toolStrip1";
            // 
            // tsbListadoCliente
            // 
            tsbListadoCliente.BackColor = SystemColors.GradientActiveCaption;
            tsbListadoCliente.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tsbListadoCliente.Image = (Image)resources.GetObject("tsbListadoCliente.Image");
            tsbListadoCliente.ImageTransparentColor = Color.Magenta;
            tsbListadoCliente.Name = "tsbListadoCliente";
            tsbListadoCliente.Size = new Size(160, 24);
            tsbListadoCliente.Text = "Listado de Clientes";
            tsbListadoCliente.Click += tsbListadoCliente_Click;
            // 
            // toolStripButton1
            // 
            toolStripButton1.BackColor = SystemColors.GradientActiveCaption;
            toolStripButton1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            toolStripButton1.Image = (Image)resources.GetObject("toolStripButton1.Image");
            toolStripButton1.ImageTransparentColor = Color.Magenta;
            toolStripButton1.Name = "toolStripButton1";
            toolStripButton1.Size = new Size(176, 24);
            toolStripButton1.Text = "Listado de Productos";
            toolStripButton1.Click += toolStripButton1_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnRegistrar);
            groupBox1.Controls.Add(txtTelefono);
            groupBox1.Controls.Add(txtDni);
            groupBox1.Controls.Add(txtApellidos);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 48);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(357, 297);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = SystemColors.GradientInactiveCaption;
            btnRegistrar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.Location = new Point(95, 234);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(186, 34);
            btnRegistrar.TabIndex = 11;
            btnRegistrar.Text = "REGISTRAR";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(95, 178);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(100, 23);
            txtTelefono.TabIndex = 10;
            // 
            // txtDni
            // 
            txtDni.Location = new Point(95, 139);
            txtDni.Name = "txtDni";
            txtDni.Size = new Size(139, 23);
            txtDni.TabIndex = 9;
            // 
            // txtApellidos
            // 
            txtApellidos.Location = new Point(95, 101);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(206, 23);
            txtApellidos.TabIndex = 8;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(95, 58);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(206, 23);
            txtNombre.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 61);
            label3.Name = "label3";
            label3.Size = new Size(51, 15);
            label3.TabIndex = 6;
            label3.Text = "Nombre";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 181);
            label6.Name = "label6";
            label6.Size = new Size(53, 15);
            label6.TabIndex = 5;
            label6.Text = "Teléfono";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 142);
            label5.Name = "label5";
            label5.Size = new Size(27, 15);
            label5.TabIndex = 4;
            label5.Text = "DNI";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 104);
            label4.Name = "label4";
            label4.Size = new Size(56, 15);
            label4.TabIndex = 2;
            label4.Text = "Apellidos";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(6, 19);
            label1.Name = "label1";
            label1.Size = new Size(157, 21);
            label1.TabIndex = 0;
            label1.Text = "Registro de Clientes";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnRegistrarProductos);
            groupBox2.Controls.Add(txtStock);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(txtPrecio);
            groupBox2.Controls.Add(txtNombreP);
            groupBox2.Controls.Add(txtCodigo);
            groupBox2.Controls.Add(comboBox1);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(396, 48);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(357, 313);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            // 
            // btnRegistrarProductos
            // 
            btnRegistrarProductos.BackColor = SystemColors.GradientActiveCaption;
            btnRegistrarProductos.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrarProductos.Location = new Point(96, 264);
            btnRegistrarProductos.Name = "btnRegistrarProductos";
            btnRegistrarProductos.Size = new Size(166, 33);
            btnRegistrarProductos.TabIndex = 7;
            btnRegistrarProductos.Text = "REGISTRAR";
            btnRegistrarProductos.UseVisualStyleBackColor = false;
            btnRegistrarProductos.Click += btnRegistrarProductos_Click;
            // 
            // txtStock
            // 
            txtStock.Location = new Point(86, 217);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(107, 23);
            txtStock.TabIndex = 7;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(6, 220);
            label11.Name = "label11";
            label11.Size = new Size(36, 15);
            label11.TabIndex = 18;
            label11.Text = "Stock";
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(86, 178);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(107, 23);
            txtPrecio.TabIndex = 7;
            // 
            // txtNombreP
            // 
            txtNombreP.Location = new Point(86, 101);
            txtNombreP.Name = "txtNombreP";
            txtNombreP.Size = new Size(166, 23);
            txtNombreP.TabIndex = 7;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(86, 58);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(146, 23);
            txtCodigo.TabIndex = 7;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(86, 139);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(166, 23);
            comboBox1.TabIndex = 17;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(6, 142);
            label9.Name = "label9";
            label9.Size = new Size(58, 15);
            label9.TabIndex = 16;
            label9.Text = "Categoría";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(6, 181);
            label10.Name = "label10";
            label10.Size = new Size(40, 15);
            label10.TabIndex = 15;
            label10.Text = "Precio";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 104);
            label8.Name = "label8";
            label8.Size = new Size(51, 15);
            label8.TabIndex = 13;
            label8.Text = "Nombre";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 61);
            label7.Name = "label7";
            label7.Size = new Size(46, 15);
            label7.TabIndex = 7;
            label7.Text = "Código";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(6, 19);
            label2.Name = "label2";
            label2.Size = new Size(174, 21);
            label2.TabIndex = 12;
            label2.Text = "Registro de Productos";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(textBox6);
            groupBox3.Controls.Add(btnAsignarProducto);
            groupBox3.Controls.Add(textBox5);
            groupBox3.Controls.Add(textBox4);
            groupBox3.Controls.Add(label14);
            groupBox3.Controls.Add(label13);
            groupBox3.Controls.Add(label12);
            groupBox3.Location = new Point(60, 378);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(661, 202);
            groupBox3.TabIndex = 7;
            groupBox3.TabStop = false;
            // 
            // textBox6
            // 
            textBox6.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox6.Location = new Point(498, 157);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(157, 27);
            textBox6.TabIndex = 6;
            // 
            // btnAsignarProducto
            // 
            btnAsignarProducto.BackColor = SystemColors.InactiveCaption;
            btnAsignarProducto.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAsignarProducto.Location = new Point(229, 154);
            btnAsignarProducto.Name = "btnAsignarProducto";
            btnAsignarProducto.Size = new Size(164, 32);
            btnAsignarProducto.TabIndex = 5;
            btnAsignarProducto.Text = "Asignar Producto";
            btnAsignarProducto.UseVisualStyleBackColor = false;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(208, 104);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(240, 23);
            textBox5.TabIndex = 4;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(208, 62);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(240, 23);
            textBox4.TabIndex = 3;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(85, 107);
            label14.Name = "label14";
            label14.Size = new Size(87, 20);
            label14.TabIndex = 2;
            label14.Text = "PRODUCTO";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(85, 65);
            label13.Name = "label13";
            label13.Size = new Size(65, 20);
            label13.TabIndex = 1;
            label13.Text = "CLIENTE";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(245, 19);
            label12.Name = "label12";
            label12.Size = new Size(179, 21);
            label12.TabIndex = 0;
            label12.Text = "ASIGNAR PRODUCTOS";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(778, 601);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(toolStrip1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de Supermercado";
            Load += Form1_Load;
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ToolStrip toolStrip1;
        private ToolStripButton tsbListadoCliente;
        private GroupBox groupBox1;
        private Label label1;
        private Label label4;
        private Label label6;
        private Label label5;
        private TextBox txtDni;
        private TextBox txtApellidos;
        private TextBox txtNombre;
        private Label label3;
        private Button btnRegistrar;
        private TextBox txtTelefono;
        private GroupBox groupBox2;
        private Label label10;
        private Label label8;
        private Label label7;
        private Label label2;
        private ComboBox comboBox1;
        private Label label9;
        private TextBox txtPrecio;
        private TextBox txtNombreP;
        private TextBox txtCodigo;
        private Button btnRegistrarProductos;
        private TextBox txtStock;
        private Label label11;
        private GroupBox groupBox3;
        private Label label13;
        private Label label12;
        private TextBox textBox6;
        private Button btnAsignarProducto;
        private TextBox textBox5;
        private TextBox textBox4;
        private Label label14;
        private ToolStripButton toolStripButton1;
    }
}
