using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;
using Entidad;
namespace Logica
{
    public class LogicaPedido : IService<Pedido>
    {
        DatosPedido DatosPedido = new DatosPedido();
        public List<Pedido> Consultar()
        {
            return DatosPedido.Consultar();
        }

        public string Registrar(Pedido entity)
        {
            if (entity == null) throw new ArgumentNullException("el pedido no puede ser nulo");
            if (entity.Estudiante == null) throw new ArgumentNullException("El estudiante no puede ser nulo");
            if (entity.Libro == null) throw new ArgumentNullException("El libro no puede ser nulo");
            return DatosPedido.Registrar(entity);
        }
    }
}
