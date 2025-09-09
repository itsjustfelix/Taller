using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidad;

namespace Datos
{
    public class DatosPedido : IDatos<Pedido>
    {
        private string path = "Pedidos.txt";
        DatosEstudiantes DatosEstudiantes= new DatosEstudiantes();
        DatosLibros DatosLibros = new DatosLibros();

        public List<Pedido> Consultar()
        {
            try
            {
                List<Pedido> lista = new List<Pedido>();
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

        public Pedido Mapeo(string linea)
        {
            Pedido pedido = new Pedido();
            pedido.Id = int.Parse(linea.Split(';')[0]);
            pedido.Estudiante = DatosEstudiantes.buscarPorId(int.Parse(linea.Split(';')[1]));
            pedido.Libro = DatosLibros.BuscarPorId(int.Parse(linea.Split(';')[2]));
            pedido.Fecha = linea.Split(';')[3];
            return pedido;
        }

        public string Registrar(Pedido entity)
        {
            try
            {
                StreamWriter sw = new StreamWriter(path, true);
                sw.WriteLine($"{entity.Id};{entity.Estudiante};{entity.Libro};{entity.Fecha}");
                sw.Close();
                return $"El pedido {entity.Id} se registro correctamente.";

            }
            catch (Exception ex)
            {

                return $"Hubo un error -> {ex.Message}";

            }
        }
    }
}
