namespace Aplication.DTOs
{
    public class ProductoCreateDto
    {
        public string Nombre { get; set; } = null!;
        public string Categoria { get; set; } = null!;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public int StockMinimo { get; set; }
        public string? Descripcion { get; set; }
    }

    public class ProductoUpdateDto : ProductoCreateDto
    {
        public int Id { get; set; }
    }

    public class ProductoReadDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Categoria { get; set; } = null!;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public int StockMinimo { get; set; }
        public string? Descripcion { get; set; }
        public bool Activo { get; set; }
    }
}
