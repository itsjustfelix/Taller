using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public interface IDatos<T>
    {
        string Registrar(T entity);
        List<T> Consultar();
        T Mapeo(string linea);
    }
}
