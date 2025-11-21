namespace EF_FP_G2
{
    partial class Form3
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
            groupBox1 = new GroupBox();
            label1 = new Label();
            dgvListadeProductos = new DataGridView();
            CÓDIGO = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            CATEGORÍA = new DataGridViewTextBoxColumn();
            PRECIO = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvListadeProductos).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvListadeProductos);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(576, 342);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(182, 19);
            label1.Name = "label1";
            label1.Size = new Size(225, 32);
            label1.TabIndex = 2;
            label1.Text = "Lista de Productos";
            // 
            // dgvListadeProductos
            // 
            dgvListadeProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListadeProductos.Columns.AddRange(new DataGridViewColumn[] { CÓDIGO, Nombre, CATEGORÍA, PRECIO });
            dgvListadeProductos.Location = new Point(6, 54);
            dgvListadeProductos.Name = "dgvListadeProductos";
            dgvListadeProductos.Size = new Size(563, 267);
            dgvListadeProductos.TabIndex = 3;
            // 
            // CÓDIGO
            // 
            CÓDIGO.FillWeight = 120F;
            CÓDIGO.HeaderText = "CÓDIGO";
            CÓDIGO.Name = "CÓDIGO";
            CÓDIGO.ReadOnly = true;
            CÓDIGO.Width = 120;
            // 
            // Nombre
            // 
            Nombre.FillWeight = 150F;
            Nombre.HeaderText = "NOMBRE";
            Nombre.Name = "Nombre";
            Nombre.ReadOnly = true;
            Nombre.Width = 150;
            // 
            // CATEGORÍA
            // 
            CATEGORÍA.FillWeight = 130F;
            CATEGORÍA.HeaderText = "CATEGORÍA";
            CATEGORÍA.Name = "CATEGORÍA";
            CATEGORÍA.ReadOnly = true;
            CATEGORÍA.Width = 130;
            // 
            // PRECIO
            // 
            PRECIO.FillWeight = 120F;
            PRECIO.HeaderText = "PRECIO";
            PRECIO.Name = "PRECIO";
            PRECIO.ReadOnly = true;
            PRECIO.Width = 120;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(597, 366);
            Controls.Add(groupBox1);
            Name = "Form3";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form3";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvListadeProductos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private DataGridView dgvListadeProductos;
        private Label label1;
        private DataGridViewTextBoxColumn CÓDIGO;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn CATEGORÍA;
        private DataGridViewTextBoxColumn PRECIO;
    }
}