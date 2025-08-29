namespace Aplication.DTOs
{
    public class CompraDetalleDto
    {
        public int ProductoId { get; set; }
        public string ProductoNombre { get; set; } = null!;
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
    }

    public class CompraReadDto
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public int ProveedorId { get; set; }
        public string ProveedorNombre { get; set; } = null!;
        public List<CompraDetalleDto> Detalles { get; set; } = new();
    }
}
