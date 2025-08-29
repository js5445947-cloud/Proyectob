using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Venta
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }

        // FK Cliente
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } = null!;

        // Relaciones
        public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
    }
}

