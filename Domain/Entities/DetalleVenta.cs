using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class DetalleVenta
    {
        public int Id { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }

        // FK Venta
        public int VentaId { get; set; }
        public Venta Venta { get; set; } = null!;

        // FK Producto
        public int ProductoId { get; set; }
        public Producto Producto { get; set; } = null!;
    }
}

