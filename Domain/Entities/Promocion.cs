using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Promocion
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public decimal Descuento { get; set; } // Ej: 0.15 = 15% de descuento
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }

        // FK Producto (si la promo es por producto)
        public int? ProductoId { get; set; }
        public Producto? Producto { get; set; }
    }
}

