using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidad
{
    public class Pedido
    {
        public int Id { get; set; }
        public Estudiante Estudiante { get; set; }
        public Libro Libro { get; set; }
        public string Fecha { get; set; }
    }
}
