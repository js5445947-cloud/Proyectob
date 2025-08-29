namespace Aplication.DTOs
{
    public class PromocionCreateDto
    {
        public string Nombre { get; set; } = null!;
        public decimal Descuento { get; set; }   // 0.15 = 15%
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public int? ProductoId { get; set; }     // null = promo general
    }

    public class PromocionReadDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public decimal Descuento { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public int? ProductoId { get; set; }
        public string? ProductoNombre { get; set; }
    }
}
