using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BibliotecaMDI.Clases;
using System.IO;

namespace BibliotecaMDI
{
    /// <summary>
    /// Formulario para gestionar socios: carga y persiste datos, muestra la lista en un DataGridView y permite crear,
    /// modificar, eliminar y buscar registros.
    /// </summary>
    
    public partial class frmSocios : Form
    {
        private List<Socio> listaSocios = new List<Socio>();

        private string rutaArchivo = "Datos/socios.txt";

        private int idSeleccionado = 0;
        public frmSocios()
        {
            InitializeComponent();
            CargarSocios();
            MostrarSocios();
        }

        private void CargarSocios()
        {
            listaSocios.Clear();
            if (File.Exists(rutaArchivo))
            {

                string[] lineas = File.ReadAllLines(rutaArchivo);
                foreach (string linea in lineas.Skip(1))
                {
                    if (string.IsNullOrWhiteSpace(linea))
                    {
                        continue;
                    }
                    string[] partes = linea.Split('|');

                    Socio socio = new Socio()
                    {
                        Id = int.Parse(partes[0]),
                        Nombre = partes[1],
                        Direccion = partes[2],
                        Telefono = partes[3],
                        Email = partes[4],
                        FechaRegistro = DateTime.Parse(partes[5])

                    };

                    listaSocios.Add(socio);


                }

            }

        }

        private void MostrarSocios()
        {
            dgvSocios.DataSource = null;
            dgvSocios.DataSource = listaSocios;
        }
        private void LimpiarCampos()
        {
            txtNombre.Text = "";
            txtDireccion.Text = "";
            txtTelefono.Text = "";
            txtEmail.Text = "";
            dtpFechadeRegistro.Value = DateTime.Now;
            idSeleccionado = 0;
        }
        private void GuardarSocios()
        {
            List<string> lineas = new List<string>();
            lineas.Add("Id|Nombre|Direccion|Telefono|Email|FechaRegistro");
            foreach (Socio socio in listaSocios)
            {
                lineas.Add(
                    socio.Id + "|" +
                    socio.Nombre + "|" +
                    socio.Direccion + "|" +
                    socio.Telefono + "|" +
                    socio.Email + "|" +
                    socio.FechaRegistro
                );

            }
            File.WriteAllLines(rutaArchivo, lineas);
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("No se te olvide el nombre");
                return;
            }

            if (txtDireccion.Text.Trim() == "")
            {
                MessageBox.Show("No se te olvide la direccion");
                return;
            }

            if (txtTelefono.Text.Trim() == "")
            {
                MessageBox.Show("No se te olvide el telefono");
                return;
            }

            if (txtEmail.Text.Trim() == "")
            {
                MessageBox.Show("No se te olvide el Email");
                return;
            }

            if (!txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Email inválido");
                return;
            }

            if (txtTelefono.Text.Length < 10)
            {
                MessageBox.Show("El teléfono debe tener al menos 10 dígitos");
                return;
            }

            bool existeEmail = listaSocios.Any(x => x.Email == txtEmail.Text);

            if (existeEmail)
            {
                MessageBox.Show("El email ya existe");
                return;
            }

            int nuevoId = 1;

            if (listaSocios.Count > 0)
            {
                nuevoId = listaSocios.Max(x => x.Id) + 1;
            }

            Socio socio = new Socio()
            {
                Id = nuevoId,
                Nombre = txtNombre.Text,
                Direccion = txtDireccion.Text,
                Telefono = txtTelefono.Text,
                Email = txtEmail.Text,
                FechaRegistro = dtpFechadeRegistro.Value
            };

            listaSocios.Add(socio);
            GuardarSocios();
            MostrarSocios();
            MessageBox.Show("Socio agregado :)");
        }

        private void dgvSocios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)            {
                DataGridViewRow fila = dgvSocios.Rows[e.RowIndex];
                idSeleccionado = Convert.ToInt32(fila.Cells["Id"].Value);
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtDireccion.Text = fila.Cells["Direccion"].Value.ToString();
                txtTelefono.Text = fila.Cells["Telefono"].Value.ToString();
                txtEmail.Text = fila.Cells["Email"].Value.ToString();
                dtpFechadeRegistro.Value =
                    Convert.ToDateTime(fila.Cells["FechaRegistro"].Value);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            Socio socio = listaSocios.FirstOrDefault(x => x.Id == idSeleccionado);
            if (socio != null)
            {
                socio.Nombre = txtNombre.Text;
                socio.Direccion = txtDireccion.Text;
                socio.Telefono = txtTelefono.Text;
                socio.Email = txtEmail.Text;
                socio.FechaRegistro = dtpFechadeRegistro.Value;
                GuardarSocios();
                MostrarSocios();

                MessageBox.Show("Socio modificado correctamente :)");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Socio socio = listaSocios.FirstOrDefault(x => x.Id == idSeleccionado);
            if (socio != null)
            {
                DialogResult respuesta = MessageBox.Show(
                    "¿Deseas eliminar este socio?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (respuesta == DialogResult.Yes)
                {
                    listaSocios.Remove(socio);
                    GuardarSocios();
                    MostrarSocios();
                    MessageBox.Show("Socio eliminado correctamente :)");
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string texto = txtBuscar.Text.ToLower();
            var resultado = listaSocios.Where(x =>
                x.Nombre.ToLower().Contains(texto) ||                
                x.Email.ToLower().Contains(texto)
            ).ToList();
            dgvSocios.DataSource = null;
            dgvSocios.DataSource = resultado;
        }
    }

}
                
