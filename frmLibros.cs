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
    /// Formulario para gestionar una colección de libros: carga y guarda datos en un archivo de texto, muestra los
    /// registros en un DataGridView y permite agregar, modificar, eliminar y buscar libros.
    /// </summary>
    
    public partial class frmLibros : Form
    {
        private List<Libro> listaLibros = new List<Libro>();
        private string rutaArchivo = "Datos/libros.txt";
        private int idSeleccionado = 0;
        public frmLibros()
        {
            InitializeComponent();

            CargarLibros();
            MostrarLibros();
        }
        /// <summary>
        /// Carga la colección listaLibros desde el archivo indicado por rutaArchivo, creando instancias de Libro a
        /// partir de líneas separadas por '|'
        /// </summary>
       
        
        private void CargarLibros()
        {
            listaLibros.Clear();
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

                    Libro libro = new Libro()
                    {
                        Id = int.Parse(partes[0]),
                        Titulo = partes[1],
                        Autor = partes[2],
                        ISBN = partes[3],
                        Anio = int.Parse(partes[4]),
                        Disponible = bool.Parse(partes[5])
                    };

                    listaLibros.Add(libro);

                }

            }

        }
        private void MostrarLibros()
        {
            dgvLibros.DataSource = null;
            dgvLibros.DataSource = listaLibros;
        }
        /// <summary>
        /// Borra los textos de los campos de entrada (título, autor, ISBN y año), desmarca la casilla de disponibilidad
        /// y restablece el identificador seleccionado a cero.
        /// </summary>
        
        private void LimpiarCampos()
        {
            txtTitulo.Text = "";
            txtAutor.Text = "";
            txtISBN.Text = "";
            txtAnio.Text = "";
            chkDisponible.Checked = false;
            idSeleccionado = 0;
        }

        /// <summary>
        /// Guarda la colección de libros en el archivo indicado por rutaArchivo, escribiendo una cabecera y cada libro
        /// como una línea con campos separados por '|'
        /// </summary>
        
        private void GuardarLibros()
        {
            List<string> lineas = new List<string>();
            lineas.Add("Id|Titulo|Autor|ISBN|Anio|Disponible");
            foreach (Libro libro in listaLibros)
            {
                lineas.Add(
                    libro.Id + "|" +
                    libro.Titulo + "|" +
                    libro.Autor + "|" +
                    libro.ISBN + "|" +
                    libro.Anio + "|" +
                    libro.Disponible
                );

            }

            File.WriteAllLines(rutaArchivo, lineas);

        }

        /// <summary>
        /// Valida los campos del formulario, crea un objeto Libro y lo añade a la colección, guarda los datos y
        /// actualiza la vista.
        /// </summary>
       

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtTitulo.Text.Trim() == "")
            {
                MessageBox.Show("No se te olvide el Titulo");
                return;
            }

            if (txtAutor.Text.Trim() == "")
            {
                MessageBox.Show("No se te olvide el Autor");
                return;
            }

            if (txtISBN.Text.Trim() == "")
            {
                MessageBox.Show("No se te olvide el ISBN");
                return;
            }

            if (!int.TryParse(txtAnio.Text, out int anio))
            {
                MessageBox.Show("No se te olvide el Año en numero");
                return;
            }

            if (anio < 1900 || anio > DateTime.Now.Year)
            {
                MessageBox.Show("Ingrese un año entre 1990-2026");
                return;
            }

            bool existeISBN = listaLibros.Any(x => x.ISBN == txtISBN.Text);

            if (existeISBN)
            {
                MessageBox.Show("Ingrese un ISBN valido");
                return;
            }

            int nuevoId = 1;
            if (listaLibros.Count > 0)
            {
                nuevoId = listaLibros.Max(x => x.Id) + 1;
            }

            Libro libro = new Libro()
            {
                Id = nuevoId,
                Titulo = txtTitulo.Text,
                Autor = txtAutor.Text,
                ISBN = txtISBN.Text,
                Anio = anio,
                Disponible = chkDisponible.Checked
            };

            listaLibros.Add(libro);
            GuardarLibros();
            MostrarLibros();
            MessageBox.Show("Libro agregado :)");
        }

        /// <summary>
        /// Carga en los controles del formulario los valores de la fila seleccionada del DataGridView y asigna el
        /// identificador seleccionado.
        /// </summary>
       

        private void dgvLibros_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvLibros.Rows[e.RowIndex];
                idSeleccionado = Convert.ToInt32(fila.Cells["Id"].Value);
                txtTitulo.Text = fila.Cells["Titulo"].Value.ToString();
                txtAutor.Text = fila.Cells["Autor"].Value.ToString();
                txtISBN.Text = fila.Cells["ISBN"].Value.ToString();
                txtAnio.Text = fila.Cells["Anio"].Value.ToString();
                chkDisponible.Checked =
                    Convert.ToBoolean(fila.Cells["Disponible"].Value);
            }
        }

        /// <summary>
        /// Modifica el libro seleccionado con los valores introducidos en los controles de la interfaz, guarda los
        /// cambios y actualiza la lista.
        /// </summary>
        

        private void btnModificar_Click(object sender, EventArgs e)
        {
            Libro libro = listaLibros.FirstOrDefault(x => x.Id == idSeleccionado);

            if (libro != null)

            {
                libro.Titulo = txtTitulo.Text;
                libro.Autor = txtAutor.Text;
                libro.ISBN = txtISBN.Text;
                libro.Anio = int.Parse(txtAnio.Text);
                libro.Disponible = chkDisponible.Checked;

                GuardarLibros();
                MostrarLibros();

                MessageBox.Show("Libro cambiado :)");

            }
        }

        /// <summary>
        /// Elimina el libro seleccionado de la colección tras la confirmación del usuario.
        /// </summary>
       

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Libro libro = listaLibros.FirstOrDefault(x => x.Id == idSeleccionado);
            
            if (libro != null)
            {
                DialogResult respuesta = MessageBox.Show(
                    "¿Desea borrar este libro?",

                    "Confirmar",

                    MessageBoxButtons.YesNo,

                    MessageBoxIcon.Question

                );

                if (respuesta == DialogResult.Yes)
                {
                    listaLibros.Remove(libro);
                    GuardarLibros();
                    MostrarLibros();
                    MessageBox.Show("Libro eliminado :)");

                }

            }
        }

        /// <summary>
        /// Restablece los campos del formulario a sus valores predeterminados.
        /// </summary>
        /// <remarks>Llama a LimpiarCampos() para realizar el restablecimiento. Diseñada para manejar el
        /// evento Click del control asociado.</remarks>
        /// <param name="sender">Objeto origen del evento.</param>
        /// <param name="e">Argumentos del evento.</param>

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string texto = txtBuscar.Text.ToLower();
            var resultado = listaLibros.Where(x =>
                x.Titulo.ToLower().Contains(texto) ||
                x.Autor.ToLower().Contains(texto)
            ).ToList();
            dgvLibros.DataSource = null;
            dgvLibros.DataSource = resultado;
        }
    }
}
