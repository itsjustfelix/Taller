using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    internal interface IService <T>
    {
        string Registrar(T entity);
        List<T> Consultar();
    }
}
