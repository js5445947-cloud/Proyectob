using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Documento { get; set; } = null!;
        public string? Correo { get; set; }
        public string? Telefono { get; set; }

        // Relaciones
        public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
    }
}

