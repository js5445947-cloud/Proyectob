using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class AlertaStock
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Mensaje { get; set; } = null!;

        // FK Producto
        public int ProductoId { get; set; }
        public Producto Producto { get; set; } = null!;
    }
}

