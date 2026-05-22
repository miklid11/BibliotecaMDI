using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaMDI.Clases

{

    public class Prestamo

    {
        public int Id { get; set; }
        public int IdLibro { get; set; }
        public int IdSocio { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public string Estado { get; set; }

    }

}