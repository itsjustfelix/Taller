using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentacion
{
    public abstract class Principal
    {
        public static void Menu()
        {
            int opc;
            do
            {
                Console.WriteLine("Menu Principal");
                Console.WriteLine("1. Gestionar Pedidos");
                Console.WriteLine("2. Gestionar Estudiantes");
                Console.WriteLine("3. Gestionar Libros");
                Console.WriteLine("0. Volver");
                Console.WriteLine("digite una opcion");

                opc = int.Parse(Console.ReadLine());

                switch (opc)
                {
                    case 1: ; break;
                    case 2: ; break;
                    case 3: ; break;
                    
                }
            } while (opc != 0);
        }

    }
}
