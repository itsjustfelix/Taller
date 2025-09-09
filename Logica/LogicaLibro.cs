using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;
using Entidad;

namespace Logica
{
    public class LogicaLibro : IService<Libro>
    {
        DatosLibros DatosLibros = new DatosLibros();
        public List<Libro> Consultar()
        {
            return DatosLibros.Consultar();
        }

        public string Registrar(Libro entity)
        {
            if (entity == null) throw new ArgumentNullException("el libro no puede ser nulo");
            return DatosLibros.Registrar(entity);
        }
        public Libro BuscarPorId(int id)
        {
            return Consultar().FirstOrDefault(e => e.Codigo.Equals(id));
        }
    }
}
