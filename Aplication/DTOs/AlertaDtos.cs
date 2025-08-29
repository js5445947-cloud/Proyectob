namespace Aplication.DTOs
{
    public class AlertaReadDto
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public int ProductoId { get; set; }
        public string ProductoNombre { get; set; } = null!;
        public string Mensaje { get; set; } = null!;
    }
}
