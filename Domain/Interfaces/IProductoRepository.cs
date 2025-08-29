using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IProductoRepository : IGenericRepository<Producto>
    {
        Task<IReadOnlyList<Producto>> GetLowStockAsync(CancellationToken ct = default);        // Stock <= StockMinimo
        Task<IReadOnlyList<Producto>> SearchAsync(string texto, CancellationToken ct = default); // nombre/categoría
    }
}
