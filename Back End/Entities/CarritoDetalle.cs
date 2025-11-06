using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class CarritoDetalle
    {
        public int IdDetalle { get; set; }                  
        public int IdCarrito { get; set; }
        public int IdCliente { get; set; }
        public int IdArticulo { get; set; }
        public string ArticuloNombre { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }  
        public decimal Subtotal { get; set; }
        public DateTime? FechaMod { get; set; }     
    }
}
