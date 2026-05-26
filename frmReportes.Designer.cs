namespace BibliotecaMDI
{
    partial class frmReportes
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
            this.dgvReportes = new System.Windows.Forms.DataGridView();
            this.lblMensaje = new System.Windows.Forms.Label();
            this.btnLibrosMasPrestados = new System.Windows.Forms.Button();
            this.btnSociosActivos = new System.Windows.Forms.Button();
            this.btnPrestamosActivos = new System.Windows.Forms.Button();
            this.btnPrestamosVencidos = new System.Windows.Forms.Button();
            this.btnLibrosDisponibles = new System.Windows.Forms.Button();
            this.btnSociosSinPrestamos = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportes)).BeginInit();
            this.SuspendLayout();
            // 
            // lblMensaje
            // 
            this.lblMensaje.BackColor = System.Drawing.Color.LightYellow;
            this.lblMensaje.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMensaje.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblMensaje.Location = new System.Drawing.Point(0, 0);
            this.lblMensaje.Name = "lblMensaje";
            this.lblMensaje.Padding = new System.Windows.Forms.Padding(8, 3, 0, 0);
            this.lblMensaje.Size = new System.Drawing.Size(800, 24);
            this.lblMensaje.TabIndex = 7;
            this.lblMensaje.Text = "";
            this.lblMensaje.Visible = false;
            this.lblMensaje.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvReportes
            // 
            this.dgvReportes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReportes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReportes.Location = new System.Drawing.Point(13, 39);
            this.dgvReportes.Name = "dgvReportes";
            this.dgvReportes.ReadOnly = true;
            this.dgvReportes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReportes.Size = new System.Drawing.Size(618, 355);
            this.dgvReportes.TabIndex = 0;
            // 
            // btnLibrosMasPrestados
            // 
            this.btnLibrosMasPrestados.Location = new System.Drawing.Point(43, 216);
            this.btnLibrosMasPrestados.Name = "btnLibrosMasPrestados";
            this.btnLibrosMasPrestados.Size = new System.Drawing.Size(139, 51);
            this.btnLibrosMasPrestados.TabIndex = 1;
            this.btnLibrosMasPrestados.Text = "Libros más prestados";
            this.btnLibrosMasPrestados.UseVisualStyleBackColor = true;
            this.btnLibrosMasPrestados.Click += new System.EventHandler(this.btnLibrosMasPrestados_Click);
            // 
            // btnSociosActivos
            // 
            this.btnSociosActivos.Location = new System.Drawing.Point(200, 216);
            this.btnSociosActivos.Name = "btnSociosActivos";
            this.btnSociosActivos.Size = new System.Drawing.Size(139, 51);
            this.btnSociosActivos.TabIndex = 2;
            this.btnSociosActivos.Text = "Socios más activos";
            this.btnSociosActivos.UseVisualStyleBackColor = true;
            this.btnSociosActivos.Click += new System.EventHandler(this.btnSociosActivos_Click);
            // 
            // btnPrestamosActivos
            // 
            this.btnPrestamosActivos.Location = new System.Drawing.Point(345, 216);
            this.btnPrestamosActivos.Name = "btnPrestamosActivos";
            this.btnPrestamosActivos.Size = new System.Drawing.Size(139, 51);
            this.btnPrestamosActivos.TabIndex = 3;
            this.btnPrestamosActivos.Text = "Préstamos Activos";
            this.btnPrestamosActivos.UseVisualStyleBackColor = true;
            this.btnPrestamosActivos.Click += new System.EventHandler(this.btnPrestamosActivos_Click);
            // 
            // btnPrestamosVencidos
            // 
            this.btnPrestamosVencidos.Location = new System.Drawing.Point(43, 273);
            this.btnPrestamosVencidos.Name = "btnPrestamosVencidos";
            this.btnPrestamosVencidos.Size = new System.Drawing.Size(139, 51);
            this.btnPrestamosVencidos.TabIndex = 4;
            this.btnPrestamosVencidos.Text = "Prestamos Vencidos";
            this.btnPrestamosVencidos.UseVisualStyleBackColor = true;
            this.btnPrestamosVencidos.Click += new System.EventHandler(this.btnPrestamosVencidos_Click);
            // 
            // btnLibrosDisponibles
            // 
            this.btnLibrosDisponibles.Location = new System.Drawing.Point(200, 273);
            this.btnLibrosDisponibles.Name = "btnLibrosDisponibles";
            this.btnLibrosDisponibles.Size = new System.Drawing.Size(139, 51);
            this.btnLibrosDisponibles.TabIndex = 5;
            this.btnLibrosDisponibles.Text = "Libros Disponibles";
            this.btnLibrosDisponibles.UseVisualStyleBackColor = true;
            this.btnLibrosDisponibles.Click += new System.EventHandler(this.btnLibrosDisponibles_Click);
            // 
            // btnSociosSinPrestamos
            // 
            this.btnSociosSinPrestamos.Location = new System.Drawing.Point(345, 273);
            this.btnSociosSinPrestamos.Name = "btnSociosSinPrestamos";
            this.btnSociosSinPrestamos.Size = new System.Drawing.Size(139, 51);
            this.btnSociosSinPrestamos.TabIndex = 6;
            this.btnSociosSinPrestamos.Text = "Socios sin Prestamos";
            this.btnSociosSinPrestamos.UseVisualStyleBackColor = true;
            this.btnSociosSinPrestamos.Click += new System.EventHandler(this.btnSociosSinPrestamos_Click);
            // 
            // frmReportes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblMensaje);
            this.Controls.Add(this.btnSociosSinPrestamos);
            this.Controls.Add(this.btnLibrosDisponibles);
            this.Controls.Add(this.btnPrestamosVencidos);
            this.Controls.Add(this.btnPrestamosActivos);
            this.Controls.Add(this.btnSociosActivos);
            this.Controls.Add(this.btnLibrosMasPrestados);
            this.Controls.Add(this.dgvReportes);
            this.Name = "frmReportes";
            this.Text = "Reportes";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmReportes_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportes)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvReportes;
        private System.Windows.Forms.Button btnLibrosMasPrestados;
        private System.Windows.Forms.Button btnSociosActivos;
        private System.Windows.Forms.Button btnPrestamosActivos;
        private System.Windows.Forms.Button btnPrestamosVencidos;
        private System.Windows.Forms.Button btnLibrosDisponibles;
        private System.Windows.Forms.Button btnSociosSinPrestamos;
        private System.Windows.Forms.Label lblMensaje;
    }
}