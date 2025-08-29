namespace Domain.Entities
{
    public class Devolucion
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Motivo { get; set; } = null!;

        // FK Venta
        public int VentaId { get; set; }
        public Venta Venta { get; set; } = null!;

        // FK Producto
        public int ProductoId { get; set; }
        public Producto Producto { get; set; } = null!;

        // NUEVO: soporta devoluciones parciales
        public int Cantidad { get; set; }
    }
}
