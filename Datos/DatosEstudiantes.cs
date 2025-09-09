using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidad;

namespace Datos
{
    public class DatosEstudiantes : IDatos<Estudiante>
    {
        private string path = "Estudiantes.txt";
        public List<Estudiante> Consultar()
        {
            try
            {
                List<Estudiante> lista = new List<Estudiante>();
                StreamReader sr = new StreamReader(path);
                while (sr.EndOfStream)
                {
                    lista.Add(Mapeo(sr.ReadLine()));
                }
                sr.Close();
                return lista;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public Estudiante Mapeo(string linea)
        {
            Estudiante estudiante = new Estudiante();
            estudiante.Cedula = int.Parse(linea.Split(';')[0]);
            estudiante.Nombre = linea.Split(';')[1];
            return estudiante;
        }

        public string Registrar(Estudiante entity)
        {
            try
            {
                StreamWriter sw = new StreamWriter(path, true);
                sw.WriteLine($"{entity.Cedula};{entity.Nombre}");
                sw.Close();
                return $"El Estudiante {entity.Nombre} se registro correctamente.";

            }
            catch (Exception ex)
            {

                return $"Hubo un error -> {ex.Message}";

            }
        }
        public Estudiante buscarPorId(int id)
        {
            return Consultar().FirstOrDefault(e =>e.Cedula == id);
        }
    }
}
