namespace BibliotecaMDI
{
    partial class frmPrestamos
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
            this.dgvPrestamos = new System.Windows.Forms.DataGridView();
            this.cbSocios = new System.Windows.Forms.ComboBox();
            this.cbLibros = new System.Windows.Forms.ComboBox();
            this.dtpFechaPrestamos = new System.Windows.Forms.DateTimePicker();
            this.btnRegistrarPrestamo = new System.Windows.Forms.Button();
            this.btnRegristrarDevolucion = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamos)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvPrestamos
            // 
            this.dgvPrestamos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPrestamos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrestamos.Location = new System.Drawing.Point(14, 16);
            this.dgvPrestamos.MultiSelect = false;
            this.dgvPrestamos.Name = "dgvPrestamos";
            this.dgvPrestamos.ReadOnly = true;
            this.dgvPrestamos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrestamos.Size = new System.Drawing.Size(578, 319);
            this.dgvPrestamos.TabIndex = 0;
            this.dgvPrestamos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPrestamos_CellContentClick);
            // 
            // cbSocios
            // 
            this.cbSocios.FormattingEnabled = true;
            this.cbSocios.Location = new System.Drawing.Point(154, 190);
            this.cbSocios.Name = "cbSocios";
            this.cbSocios.Size = new System.Drawing.Size(96, 21);
            this.cbSocios.TabIndex = 1;
            // 
            // cbLibros
            // 
            this.cbLibros.FormattingEnabled = true;
            this.cbLibros.Location = new System.Drawing.Point(152, 223);
            this.cbLibros.Name = "cbLibros";
            this.cbLibros.Size = new System.Drawing.Size(97, 21);
            this.cbLibros.TabIndex = 2;
            // 
            // dtpFechaPrestamos
            // 
            this.dtpFechaPrestamos.Location = new System.Drawing.Point(153, 255);
            this.dtpFechaPrestamos.Name = "dtpFechaPrestamos";
            this.dtpFechaPrestamos.Size = new System.Drawing.Size(95, 20);
            this.dtpFechaPrestamos.TabIndex = 3;
            // 
            // btnRegistrarPrestamo
            // 
            this.btnRegistrarPrestamo.Location = new System.Drawing.Point(301, 205);
            this.btnRegistrarPrestamo.Name = "btnRegistrarPrestamo";
            this.btnRegistrarPrestamo.Size = new System.Drawing.Size(123, 28);
            this.btnRegistrarPrestamo.TabIndex = 4;
            this.btnRegistrarPrestamo.Text = "Registrar Prestamos";
            this.btnRegistrarPrestamo.UseVisualStyleBackColor = true;
            this.btnRegistrarPrestamo.Click += new System.EventHandler(this.btnRegistrarPrestamo_Click);
            // 
            // btnRegristrarDevolucion
            // 
            this.btnRegristrarDevolucion.Location = new System.Drawing.Point(301, 239);
            this.btnRegristrarDevolucion.Name = "btnRegristrarDevolucion";
            this.btnRegristrarDevolucion.Size = new System.Drawing.Size(123, 28);
            this.btnRegristrarDevolucion.TabIndex = 5;
            this.btnRegristrarDevolucion.Text = "Registrar Devolucion";
            this.btnRegristrarDevolucion.UseVisualStyleBackColor = true;
            this.btnRegristrarDevolucion.Click += new System.EventHandler(this.btnRegristrarDevolucion_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(99, 193);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(37, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Socio:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(99, 226);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(33, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Libro:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(99, 261);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Fecha:";
            // 
            // frmPrestamos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnRegristrarDevolucion);
            this.Controls.Add(this.btnRegistrarPrestamo);
            this.Controls.Add(this.dtpFechaPrestamos);
            this.Controls.Add(this.cbLibros);
            this.Controls.Add(this.cbSocios);
            this.Controls.Add(this.dgvPrestamos);
            this.Name = "frmPrestamos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestión de Prestamos";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPrestamos;
        private System.Windows.Forms.ComboBox cbSocios;
        private System.Windows.Forms.ComboBox cbLibros;
        private System.Windows.Forms.DateTimePicker dtpFechaPrestamos;
        private System.Windows.Forms.Button btnRegistrarPrestamo;
        private System.Windows.Forms.Button btnRegristrarDevolucion;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}