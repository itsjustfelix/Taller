using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidad;
using System.IO;

namespace Datos
{
   
    public class DatosLibros : IDatos<Libro>
    {
        private string path = "Libros.txt";
        public List<Libro> Consultar()
        {
            try
            {
                List<Libro> lista = new List<Libro>();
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

        public Libro Mapeo(string linea)
        {
            Libro libro = new Libro();
            libro.Codigo = int.Parse(linea.Split(';')[0]);
            libro.Nombre = linea.Split(';')[1];
            libro.autor = linea.Split(';')[2];
            return libro;
        }

        public string Registrar(Libro entity)
        {
            try
            {
                StreamWriter sw = new StreamWriter(path, true);
                sw.WriteLine($"{entity.Codigo};{entity.Nombre};{entity.autor}");
                sw.Close();
                return $"El libro {entity.Nombre} se registro correctamente.";

            }
            catch (Exception ex)
            {

                return $"Hubo un error -> {ex.Message}";
                
            }
        }

        public Libro BuscarPorId(int id)
        {
            return Consultar().FirstOrDefault(l => l.Codigo == id);
        }
    }
}
