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
    public partial class frmReportes : Form
    {
        private List<Libro> listaLibros = new List<Libro>();
        private List<Socio> listaSocios = new List<Socio>();
        private List<Prestamo> listaPrestamos = new List<Prestamo>();
        private string rutaLibros = "Datos/libros.txt";
        private string rutaSocios = "Datos/socios.txt";
        private string rutaPrestamos = "Datos/prestamos.txt";
        public frmReportes()
        {
            InitializeComponent();
            CargarLibros();
            CargarSocios();
            CargarPrestamos();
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
                        Email = partes[4],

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
                        ? (DateTime?)null : DateTime.Parse(partes[4]),
                        Estado = partes[5]
                    };
                    listaPrestamos.Add(prestamo);
                }
            }
        }

        private void btnLibrosMasPrestados_Click(object sender, EventArgs e)
        {
            var reporte = listaPrestamos 
                .GroupBy(x => x.IdLibro)
                .Select(g => new
                {
                    Libro = listaLibros.FirstOrDefault(l => l.Id == g.Key)?.Titulo,
                    CantidadPrestamos = g.Count()
                })
                .OrderByDescending(x => x.CantidadPrestamos)
                .Take(5)
                .ToList();
            dgvReportes.DataSource = null;
            dgvReportes.DataSource = reporte;
        }

        private void btnSociosActivos_Click(object sender, EventArgs e)
        {
            var reporte = listaPrestamos
                .GroupBy (x => x.IdSocio)
                .Select(g => new
                {
                    Socio = listaSocios.FirstOrDefault(s => s.Id == g.Key)?.Nombre,
                    CantidadPrestamos = g.Count()
                })
                .OrderByDescending(x => x.CantidadPrestamos)
                .Take(5)
                .ToList();
            dgvReportes.DataSource = null;
            dgvReportes.DataSource = reporte;
        }

        private void btnPrestamosActivos_Click(object sender, EventArgs e)
        {
            var reporte = from p in listaPrestamos
                          join l in listaLibros on p.IdLibro equals l.Id
                          join s in listaSocios on p.IdSocio equals s.Id
                          where p.Estado == "Activo"
                          select new
                          {
                              Libro = l.Titulo,
                              Socio = s.Nombre,
                              p.FechaPrestamo,
                              p.Estado

                          };
            dgvReportes.DataSource = null;
            dgvReportes.DataSource = reporte;
        }

        private void btnPrestamosVencidos_Click(object sender, EventArgs e)
        {
            var reporte = from p in listaPrestamos
                          join l in listaLibros on p.IdLibro equals l.Id
                          join s in listaSocios on p.IdSocio equals s.Id
                          where p.Estado == "Activo" && (DateTime.Now - p.FechaPrestamo) .Days > 15
                          select new
                          {
                              Libro = l.Titulo,
                              Socio = s.Nombre,
                              p.FechaPrestamo,
                              DiasPrestado= (DateTime.Now - p.FechaPrestamo).Days,
                              
                          };
            dgvReportes.DataSource = null;
            dgvReportes.DataSource = reporte;
        }

        private void btnLibrosDisponibles_Click(object sender, EventArgs e)
        {
            var reporte = listaLibros
                .Where( x => x.Disponible == true)
                .Select(x => new
                {
                    x.Titulo,
                    x.Autor,
                    x.Anio,
                    x.ISBN
                }) .ToList();
            dgvReportes.DataSource = null;
            dgvReportes.DataSource = reporte;
        }

        private void btnSociosSinPrestamos_Click(object sender, EventArgs e)
        {
            var reporte = listaSocios.Where(s => !listaPrestamos.Any(p => p.IdSocio == s.Id))
                .Select(s => new
                {
                    s.Nombre,
                    s.Email
                }).ToList();
            dgvReportes.DataSource = null;
            dgvReportes.DataSource = reporte;
        }
    }
}
