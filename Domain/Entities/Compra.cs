using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Compra
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }

        // FK Proveedor
        public int ProveedorId { get; set; }
        public Proveedor Proveedor { get; set; } = null!;

        // Relaciones
        public ICollection<DetalleCompra> Detalles { get; set; } = new List<DetalleCompra>();
    }
}

