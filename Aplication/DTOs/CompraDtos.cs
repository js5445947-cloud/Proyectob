using System;
using System.Collections.Generic;

namespace Aplication.DTOs
{
    public class CompraCreateDto
    {
        public int ProveedorId { get; set; }
        public List<CompraItemDto> Items { get; set; } = new();
        public DateTime? Fecha { get; set; } // opcional
    }

    public class CompraItemDto
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; } // requerido para registrar costo
    }
}
