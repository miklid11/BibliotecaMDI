using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BibliotecaMDI
/// <summary>
/// Natalia Alizee Hernandez Ramos 
/// 113450
/// 26-05-2026
/// Programa de gestion de biblioteca con MDI, permite gestionar libros, socios y préstamos, así como generar reportes.
/// <summary>
/// 
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }
        private void AbrirFormulario(Form formulario)

        {

            foreach (Form hijo in this.MdiChildren)

            {

                if (hijo.GetType() == formulario.GetType())

                {

                    hijo.Activate();

                    return;

                }

            }

            formulario.MdiParent = this;

            formulario.Show();

        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void librosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmLibros());
        }

        private void sociosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmSocios());
        }

        private void prestamosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmPrestamos());
        }

        private void librosMasPrestadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmReportes ());
        }

        private void sociosActivosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmReportes());
        }

        private void prestamosActivosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmReportes());
        }
    }
}
