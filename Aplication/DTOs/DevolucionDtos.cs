namespace Aplication.DTOs
{
    public class DevolucionCreateDto
    {
        public int VentaId { get; set; }
        public int ProductoId { get; set; }
        public int Cantidad { get; set; } = 1;      // si no agregas la columna, lo tomaremos como 1
        public string Motivo { get; set; } = null!;
        public DateTime? Fecha { get; set; }        // opcional
    }

    public class DevolucionReadDto
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Motivo { get; set; } = null!;
        public int VentaId { get; set; }
        public int ProductoId { get; set; }
        public string ProductoNombre { get; set; } = null!;
        public int Cantidad { get; set; }
    }
}
