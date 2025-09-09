using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidad;
using Datos;
namespace Logica
{
    public class LogicaEstudiante : IService<Estudiante>
    {
        DatosEstudiantes datosEstudiantes = new DatosEstudiantes();
        public List<Estudiante> Consultar()
        {
            return datosEstudiantes.Consultar();
        }

        public string Registrar(Estudiante entity)
        {
            if (entity == null) throw new ArgumentNullException("El estudiante no puede estar nulo");
            return datosEstudiantes.Registrar(entity);
        }
        public Estudiante BuscarPorId(int id)
        {
            return Consultar().FirstOrDefault(e => e.Cedula.Equals(id));
        }
    }
}
