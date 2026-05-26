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
    /// Formulario de WinForms que gestiona préstamos de libros: carga y guarda libros, socios y préstamos desde
    /// archivos de texto, registra préstamos y devoluciones, y actualiza los controles de la interfaz.
    /// </summary>
    
    public partial class frmPrestamos : Form
    {
        private List<Libro> listaLibros = new List<Libro>();
        private List<Prestamo> listaPrestamos = new List<Prestamo>();
        private List<Socio> listaSocios = new List<Socio>();
        private string rutaLibros = "Datos/libros.txt";
        private string rutaPrestamos = "Datos/prestamos.txt";
        private int idPrestamosSeleccionado = 0;
        private string rutaSocios = "Datos/socios.txt";
        public frmPrestamos()
        {
            InitializeComponent();
            CargarLibros();
            CargarPrestamos();
            CargarSocios();
            CargarComboSocios();
            CargarComboLibros();
            MostrarPrestamos();
        }
        private void CargarLibros()
        {
            listaLibros.Clear();
            if (File.Exists(rutaLibros))
            {
                string[] lineas = File.ReadAllLines(rutaLibros);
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
        private void CargarSocios()
        {
            listaSocios.Clear();
            if (File.Exists(rutaSocios))
            {
                string[] lineas = File.ReadAllLines(rutaSocios);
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

                    };
                    listaSocios.Add(socio);
                }
            }


        }
        private void CargarPrestamos()
        {
            listaPrestamos.Clear();
            if (File.Exists(rutaPrestamos))
            {
                string[] lineas = File.ReadAllLines(rutaPrestamos);
                foreach (string linea in lineas.Skip(1))
                {
                    if (string.IsNullOrWhiteSpace(linea))
                    {
                        continue;
                    }
                    string[] partes = linea.Split('|');
                    Prestamo prestamo = new Prestamo()
                    {
                        Id = int.Parse(partes[0]),
                        IdLibro = int.Parse(partes[1]),
                        IdSocio = int.Parse(partes[2]),
                        FechaPrestamo = DateTime.Parse(partes[3]),
                        FechaDevolucion = partes[4] == ""
                            ? (DateTime?)null
                            : DateTime.Parse(partes[4]),
                        Estado = partes[5]
                    };
                    listaPrestamos.Add(prestamo);
                }
            }
        }
        private void CargarComboSocios()
        {
            cbSocios.DataSource = null;
            cbSocios.DataSource = listaSocios;
            cbSocios.DisplayMember = "Nombre";
            cbSocios.ValueMember = "Id";


        }
        private void CargarComboLibros()
        {
            var disponibles = listaLibros.
                Where(l => l.Disponible).
                ToList();
            cbLibros.DataSource = null;
            cbLibros.DataSource = disponibles;
            cbLibros.DisplayMember = "Titulo";
            cbLibros.ValueMember = "Id";
        }
        private void MostrarPrestamos()
        {
            var datos = from p in listaPrestamos
                        join s in listaSocios on p.IdSocio equals s.Id
                        join l in listaLibros on p.IdLibro equals l.Id
                        select new
                        {
                            p.Id,
                            Socio = s.Nombre,
                            Libro = l.Titulo,
                            p.FechaPrestamo,
                            FechaDevolucion =
                            p.FechaDevolucion == null
                            ? "No devuelto"
                            : p.FechaDevolucion.Value.ToString(),
                            p.Estado
                        };
            dgvPrestamos.DataSource = null;
            dgvPrestamos.DataSource = datos.ToList();
        }
        private void GuardarPrestamos()
        {
            List<string> lineas = new List<string>();
            lineas.Add("Id|IdLibro|IdSocio|FechaPrestamo|FechaDevolucion|Estado");
            foreach (Prestamo prestamo in listaPrestamos)
            {
                lineas.Add(
                    prestamo.Id + "|" +
                    prestamo.IdLibro + "|" +
                    prestamo.IdSocio + "|" +
                    prestamo.FechaPrestamo + "|" +
                    (prestamo.FechaDevolucion == null
                    ? ""
                    : prestamo.FechaDevolucion.ToString()) + "|" +
                    prestamo.Estado
                );
            }
            File.WriteAllLines(rutaPrestamos, lineas);


        }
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

            File.WriteAllLines(rutaLibros, lineas);

        }

        private void btnRegistrarPrestamo_Click(object sender, EventArgs e)
        {
            int idLibro =

        Convert.ToInt32(cbLibros.SelectedValue);

            int idSocio =

                Convert.ToInt32(cbSocios.SelectedValue);

            int prestamosActivos = listaPrestamos.Count(x =>
                x.IdSocio == idSocio &&
                x.Estado == "Activo");

            if (prestamosActivos >= 3)
            {
                MessageBox.Show(
                    "El socio ya tiene 3 préstamos activos"
                );
                return;
            }
            Libro libro = listaLibros
                .FirstOrDefault(x => x.Id == idLibro);
            if (libro == null || libro.Disponible == false)
            {
                MessageBox.Show("Libro no disponible :(");
                return;
            }
            int nuevoId = 1;
            if (listaPrestamos.Count > 0)
            {
                nuevoId = listaPrestamos.Max(x => x.Id) + 1;
            }
            Prestamo prestamo = new Prestamo()
            {
                Id = nuevoId,
                IdLibro = idLibro,
                IdSocio = idSocio,
                FechaPrestamo = dtpFechaPrestamos.Value,
                FechaDevolucion = null,
                Estado = "Activo"
            };

            listaPrestamos.Add(prestamo);
            libro.Disponible = false;
            GuardarPrestamos();
            GuardarLibros();
            MostrarPrestamos();
            CargarComboLibros();
            MessageBox.Show(
                "Préstamo registrado correctamente :)"

            );

        }

        private void dgvPrestamos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvPrestamos.Rows[e.RowIndex];
                idPrestamosSeleccionado = Convert.ToInt32(fila.Cells["Id"].Value);
            }
        }

        private void btnRegristrarDevolucion_Click(object sender, EventArgs e)
        {
            Prestamo prestamo = listaPrestamos
                .FirstOrDefault(x => x.Id == idPrestamosSeleccionado);
            if (prestamo == null)
            {
                MessageBox.Show("Seleccione un préstamo para registrar la devolución");
                return;
            }
            prestamo.FechaDevolucion = DateTime.Now;
            prestamo.Estado = "Devuelto";
            Libro libro = listaLibros
                .FirstOrDefault(x => x.Id == prestamo.IdLibro);
            if (libro != null)
            {
                libro.Disponible = true;
            }
            GuardarPrestamos();
            GuardarLibros();
            MostrarPrestamos();
            CargarComboLibros();
            MessageBox.Show(
                "Devolución registrada correctamente :)"
            );
        }
    }
    }














    
