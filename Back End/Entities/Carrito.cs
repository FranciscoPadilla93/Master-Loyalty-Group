using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Carrito
    {
        public int IdCarrito { get; set; }
        public int IdCliente { get; set; }
        public decimal Total { get; set; }
        public DateTime FechaAdd { get; set; }
        public DateTime? FechaMod { get; set; }
        public bool Estatus { get; set; }

        public List<CarritoDetalle> Detalles { get; set; } = new();
    }
}
