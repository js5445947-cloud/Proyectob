using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Categoria { get; set; } = null!; // Ej: "Libro", "Útil escolar"
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public int StockMinimo { get; set; } // para alertas
        public string? Descripcion { get; set; }

        // Relaciones
        public ICollection<DetalleVenta> DetallesVenta { get; set; } = new List<DetalleVenta>();
        public ICollection<DetalleCompra> DetallesCompra { get; set; } = new List<DetalleCompra>();
        public bool Activo { get; set; }
    }
}

