using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidad;
using Logica;
namespace Presentacion
{
    public class MenuPedido : IMenu
    {
        LogicaEstudiante LogicaEstudiante = new LogicaEstudiante();
        LogicaLibro logicaLibro = new LogicaLibro();
        LogicaPedido LogicaPedido = new LogicaPedido();
        public void MenuPrincipal()
        {
            int opc;
            do
            {
                Console.Clear();
                Console.WriteLine("Menu Pedido");
                Console.WriteLine("1. Crear PEdido");
                Console.WriteLine("2. Mostrar pedidos");
                Console.WriteLine("0. Volver");
                Console.WriteLine("digite una opcion");

                opc = int.Parse(Console.ReadLine());

                switch (opc)
                {
                    case 1:Registrar(); break;
                    case 2:Mostrar(); break;
                    

                }
            } while (opc != 0);
        }

        public void Mostrar()
        {
            Console.Clear();
            foreach (var item in LogicaPedido.Consultar())
            {
                Console.WriteLine($"{item.Id} , {item.Estudiante.Nombre} , {item.Libro.Nombre} , {item.Fecha}");
            }
        }

        public void Registrar()
        {
            Pedido pedido = new Pedido();
            Console.Clear();
            Console.WriteLine("Crear Pedido");
            Console.WriteLine("digite el id del pedido");
            pedido.Id = int.Parse(Console.ReadLine());
            Console.WriteLine("digite el id del estudiante");
            pedido.Estudiante = LogicaEstudiante.BuscarPorId(int.Parse(Console.ReadLine()));
            Console.WriteLine("digite el codigo del libro");
            pedido.Libro = logicaLibro.BuscarPorId(int.Parse(Console.ReadLine()));
            Console.WriteLine("digite la fecha del pedido");
            pedido.Fecha = Console.ReadLine();
            Console.WriteLine(LogicaPedido.Registrar(pedido));
            Console.ReadKey();
        }
    }
}
