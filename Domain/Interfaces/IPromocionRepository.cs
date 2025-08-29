using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IPromocionRepository : IGenericRepository<Promocion>
    {
        Task<IReadOnlyList<Promocion>> GetVigentesAsync(DateTime fecha, CancellationToken ct = default);
        Task<IReadOnlyList<Promocion>> GetByProductoAsync(int productoId, CancellationToken ct = default);
    }
}
